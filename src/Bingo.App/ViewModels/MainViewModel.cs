using System.Collections.ObjectModel;
using System.Globalization;
using Bingo.App.Services;
using Bingo.Core;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Bingo.App.ViewModels;

/// <summary>
/// ViewModel de la ventana principal: traduce el estado de <see cref="BingoGame"/>
/// a propiedades enlazables y comandos. Toda la lógica de presentación vive aquí,
/// no en el code-behind de la ventana.
/// </summary>
public sealed partial class MainViewModel : ObservableObject
{
    /// <summary>Cantidad de últimos números que se muestran en grande.</summary>
    public const int HighlightedNumberCount = 2;

    private readonly IDialogService _dialogService;
    private BingoGame _game;

    /// <summary>Crea el ViewModel con el servicio de diálogos indicado.</summary>
    public MainViewModel(IDialogService dialogService)
    {
        ArgumentNullException.ThrowIfNull(dialogService);

        _dialogService = dialogService;
        _game = new BingoGame(FigureCatalog.Default);
        Cells = BuildBoardCells();
        StatusMessage = "Haz clic en la bola del número que va saliendo.";
        RefreshBoard();
    }

    /// <summary>Casillas del tablero (8 filas x 10 columnas).</summary>
    public ObservableCollection<NumberCellViewModel> Cells { get; }

    /// <summary>Mensaje informativo de la barra de estado.</summary>
    [ObservableProperty]
    private string _statusMessage = string.Empty;

    /// <summary>Último número cantado.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(LastNumberText))]
    private int? _lastNumber;

    /// <summary>Número cantado justo antes del último.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PreviousNumberText))]
    private int? _previousNumber;

    /// <summary>Último número listo para mostrar (dos dígitos o guion).</summary>
    public string LastNumberText => FormatNumber(LastNumber);

    /// <summary>Penúltimo número listo para mostrar.</summary>
    public string PreviousNumberText => FormatNumber(PreviousNumber);

    /// <summary>Figura que se está jugando.</summary>
    public BingoFigure CurrentFigure => _game.Figure;

    /// <summary>Nombre de la figura en juego.</summary>
    public string FigureName => _game.Figure.Name;

    /// <summary>Descripción de la figura en juego.</summary>
    public string FigureDescription => _game.Figure.Description;

    /// <summary>
    /// Aclaración de cuántas formas válidas tiene la figura. Queda vacía cuando solo
    /// hay una, para no repetir información.
    /// </summary>
    public string FigureFormsCaption => _game.Figure.IsSinglePattern
        ? string.Empty
        : $"· cualquiera de las {_game.Figure.Patterns.Count} formas";

    /// <summary>Progreso de la partida, por ejemplo <c>12 / 75</c>.</summary>
    public string CounterText => $"{_game.DrawnCount} / {BingoGame.NumberCount}";

    /// <summary>Indica si hay números que se puedan deshacer.</summary>
    public bool HasDrawnNumbers => _game.DrawnCount > 0;

    /// <summary>
    /// Pregunta la figura al arrancar y deja la partida lista. Se invoca una sola
    /// vez desde el arranque de la aplicación.
    /// </summary>
    public void StartFirstGame() =>
        StartNewGame(_dialogService.RequestFigure(FigureCatalog.Default) ?? FigureCatalog.Default);

    /// <summary>Registra el número de la casilla en la que se hizo clic.</summary>
    [RelayCommand]
    private void MarkCell(NumberCellViewModel? cell)
    {
        if (cell is null || cell.IsPlaceholder)
        {
            return;
        }

        if (cell.IsDrawn)
        {
            StatusMessage = $"El número {cell.Value} ya está cantado.";
            return;
        }

        DrawNumber(cell.Value);
    }

    /// <summary>Deshace el último número cantado.</summary>
    [RelayCommand(CanExecute = nameof(HasDrawnNumbers))]
    private void Undo()
    {
        if (!_game.TryUndo(out var number))
        {
            return;
        }

        RefreshBoard();
        StatusMessage = $"Se deshizo el número {number}.";
    }

    /// <summary>Crea una partida nueva (confirma el borrado y pregunta la figura).</summary>
    [RelayCommand]
    private void NewGame()
    {
        if (_game.DrawnCount > 0 &&
            !_dialogService.Confirm(
                "¿Nueva partida?",
                _game.DrawnCount == 1
                    ? "Se va a borrar 1 número cantado. Después podrás elegir la figura."
                    : $"Se van a borrar {_game.DrawnCount} números cantados. Después podrás elegir la figura.",
                "Sí, borrar"))
        {
            StatusMessage = "Se canceló la nueva partida: el tablero no se modificó.";
            return;
        }

        var figure = _dialogService.RequestFigure(_game.Figure);
        if (figure is null)
        {
            StatusMessage = "Se canceló la nueva partida: el tablero no se modificó.";
            return;
        }

        StartNewGame(figure);
    }

    private void StartNewGame(BingoFigure figure)
    {
        _game.Reset(figure);
        RefreshBoard();

        OnPropertyChanged(nameof(CurrentFigure));
        OnPropertyChanged(nameof(FigureName));
        OnPropertyChanged(nameof(FigureDescription));
        OnPropertyChanged(nameof(FigureFormsCaption));

        StatusMessage = $"Nueva partida creada. Figura en juego: {figure.Name}.";
    }

    private void DrawNumber(int number)
    {
        switch (_game.TryDraw(number))
        {
            case DrawResult.Ok:
                RefreshBoard();
                StatusMessage = $"Número {number} registrado.";
                break;

            case DrawResult.AlreadyDrawn:
                StatusMessage = $"El número {number} ya había salido.";
                break;

            case DrawResult.OutOfRange:
            default:
                StatusMessage = $"El número debe estar entre {BingoGame.MinNumber} y {BingoGame.MaxNumber}.";
                break;
        }
    }

    /// <summary>Sincroniza las casillas y los paneles con el estado del dominio.</summary>
    private void RefreshBoard()
    {
        var orderByNumber = new Dictionary<int, int>(_game.DrawnCount);
        for (var index = 0; index < _game.DrawOrder.Count; index++)
        {
            orderByNumber[_game.DrawOrder[index]] = index + 1;
        }

        var recent = _game.GetLastDrawn(HighlightedNumberCount);
        var last = recent.Count > 0 ? recent[0] : (int?)null;

        foreach (var cell in Cells)
        {
            if (cell.IsPlaceholder)
            {
                continue;
            }

            if (orderByNumber.TryGetValue(cell.Value, out var order))
            {
                cell.DrawOrder = order;
                cell.IsDrawn = true;
            }
            else
            {
                cell.DrawOrder = null;
                cell.IsDrawn = false;
            }

            cell.IsLast = last == cell.Value;
        }

        LastNumber = last;
        PreviousNumber = recent.Count > 1 ? recent[1] : null;

        OnPropertyChanged(nameof(CounterText));
        OnPropertyChanged(nameof(HasDrawnNumbers));
        UndoCommand.NotifyCanExecuteChanged();
    }

    private static ObservableCollection<NumberCellViewModel> BuildBoardCells()
    {
        var cells = new ObservableCollection<NumberCellViewModel>();
        for (var number = BingoGame.MinNumber; number <= BingoGame.BoardCellCount; number++)
        {
            cells.Add(new NumberCellViewModel(number, isPlaceholder: number > BingoGame.MaxNumber));
        }

        return cells;
    }

    private static string FormatNumber(int? number) =>
        number?.ToString("00", CultureInfo.CurrentCulture) ?? "—";
}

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
    public const int HighlightedNumberCount = 1;

    private readonly IDialogService _dialogService;
    private BingoGame _game;

    /// <summary>Crea el ViewModel con el servicio de diálogos indicado.</summary>
    public MainViewModel(IDialogService dialogService)
    {
        ArgumentNullException.ThrowIfNull(dialogService);

        _dialogService = dialogService;
        _game = new BingoGame();
        Cells = BuildBoardCells();
        StatusMessage = "Haz clic en el número que va saliendo.";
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

    /// <summary>Último número listo para mostrar (dos dígitos o guion).</summary>
    public string LastNumberText => FormatNumber(LastNumber);

    /// <summary>Progreso de la partida, por ejemplo <c>12 / 75</c>.</summary>
    public string CounterText => $"{_game.DrawnCount} / {BingoGame.NumberCount}";

    /// <summary>Indica si hay números que se puedan deshacer.</summary>
    public bool HasDrawnNumbers => _game.DrawnCount > 0;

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

    /// <summary>Crea una partida nueva (confirma el borrado si ya hay números cantados).</summary>
    [RelayCommand]
    private void NewGame()
    {
        if (_game.DrawnCount > 0 &&
            !_dialogService.Confirm(
                "¿Nueva partida?",
                _game.DrawnCount == 1
                    ? "Se va a borrar 1 número cantado."
                    : $"Se van a borrar {_game.DrawnCount} números cantados.",
                "Sí, borrar"))
        {
            StatusMessage = "Se canceló la nueva partida: el tablero no se modificó.";
            return;
        }

        _game.Reset();
        RefreshBoard();
        StatusMessage = "Nueva partida creada.";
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

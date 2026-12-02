# Bingo 75 · Tablero de control

> **Descargar:** [última versión](https://github.com/richardrm15/bingo-app/releases/latest) →
> `Bingo.App.exe` (Windows x64, un único archivo, no necesita instalar .NET).

Aplicación de escritorio **WPF (.NET 10)** para registrar a mano los números que van
saliendo en una partida de bingo de 75 números (sin tómbola).

## Qué hace

- **Tablero 8 × 10** con los 75 números dibujados como **bolas de bingo**: apagadas mientras el
  número no sale y verdes con el número oscuro cuando se cantan. Las 5 casillas sobrantes
  quedan vacías.
- **El número más reciente** lleva un aro blanco sobre la bola; el orden en que salió cada bola
  aparece en su tooltip («Número 47 · salió en la posición 5»).
- Panel derecho con los **dos últimos números en grande** y la **figura en juego**: siempre un
  **patrón de ejemplo** 5 × 5 (para «5 en línea», la diagonal), el nombre y una descripción.
- Botón **«Nueva partida»**: pregunta **sí/no** antes de borrar el tablero y después
  pregunta **qué figura** se va a jugar. Si se cancela cualquiera de los dos pasos,
  el tablero **no se modifica**.
- Botón **«Deshacer»** para quitar el último número cantado.
- **Arranca maximizada** y el botón **«Pantalla completa»** (o `F11`) oculta la barra de título y
  la barra de tareas; `Esc` o el mismo botón vuelven al estado anterior.
- Contador de progreso (`12 / 75`) y barra de estado con mensajes de validación.

### Cómo registrar un número

Haz **clic en la bola** del número que va saliendo. La bola se enciende en verde, el número
aparece en los recuadros de «último / anterior» y el contador avanza.

Si el número ya había salido, la barra de estado lo avisa y el tablero no cambia.

### Atajos de teclado

| Atajo | Acción |
|---|---|
| `Ctrl + Z` | Deshacer el último número |
| `Ctrl + N` | Nueva partida |
| `F11` | Entrar o salir de pantalla completa |
| `Esc` | Salir de pantalla completa |

## Figuras disponibles

| Figura | Formas de ganar |
|---|---|
| **Línea · 5 en línea** (por defecto) | **12**: 5 filas + 5 columnas + 2 diagonales |
| Equis (X) | 1 |
| Cruz (+) | 1 |
| Cuatro esquinas | 1 |
| Marco | 1 |
| Letra T · Letra H · Letra L | 1 cada una |
| Cartón lleno | 1 |

Cuando la figura admite varias formas (el caso de «5 en línea»), el panel derecho muestra su
**patrón de ejemplo —una diagonal—** con el rótulo «cualquiera de las 12 formas»: gana la
primera línea que se complete, sea fila, columna o diagonal. La caja de la figura tiene tamaño
y altura fijos, así que **cambiar de figura no mueve nada** del diseño.

Las figuras se definen en `src/Bingo.Core/FigureCatalog.cs`:

- Un patrón se dibuja con texto (`#` = casilla marcada, `.` = casilla libre) y 5 filas de 5:
  `BingoFigure.Create("cruz", "Cruz (+)", "descripción", "..#..", "..#..", "#####", "..#..", "..#..")`.
- Para figuras con varias formas se usa `BingoFigure.CreateFromPatterns(...)` con una lista de
  `BingoPattern`; las 12 líneas se generan en bucle, no a mano. El último argumento opcional
  indica el patrón de ejemplo que se muestra como miniatura.

La vista es igual para todas las figuras: se dibuja `ExamplePattern` en una caja fija de
188 px de alto, y el nombre y la descripción ocupan una altura reservada (dos líneas), de modo
que la posición del resto de elementos se mantiene constante.

## Generar el ejecutable

```powershell
powershell -ExecutionPolicy Bypass -File .\publish.ps1
```

Deja **`publish\win-x64\Bingo.App.exe`** (~62 MB) como **un único archivo autónomo**: lleva
dentro el runtime de .NET y WPF, así que funciona en cualquier Windows x64 **sin instalar
nada** y sin depender de la carpeta del proyecto (se puede copiar a un pendrive o a otro PC).

El mismo resultado a mano:

```powershell
dotnet publish src\Bingo.App\Bingo.App.csproj -p:PublishProfile=win-x64 -p:DebugType=None -p:DebugSymbols=false
```

El perfil `src\Bingo.App\Properties\PublishProfiles\win-x64.pubxml` fija `SelfContained`,
`PublishSingleFile`, `IncludeNativeLibrariesForSelfExtract` y `EnableCompressionInSingleFile`.

Notas:

- La **primera** ejecución tarda unos segundos: el bundle se descomprime en `%TEMP%`.
- Si prefieres un ejecutable ligero (~1 MB) que use el runtime instalado en el equipo, publica
  con `-p:SelfContained=false`.
- El icono del `.exe` es el de `Assets\app.ico` (la marca de `Resources\Logo.xaml`).

## Logo e icono

La marca está dibujada **en vector** en `src/Bingo.App/Resources/Logo.xaml`
(`AppLogoMarkStyle`, lienzo de 100 × 100): cuadrado azul redondeado con borde cian, tres
estrellas, **banda de marquesina con «PREMIO»** (bombillas incluidas), bombo dorado, bola roja
con el número, confeti y el rótulo «BINGO» en oro con perfil rojo. Al ser vectorial se ve
nítida a 16 px y a 256 px.

- **Cabecera**: `<ContentControl Style="{StaticResource AppLogoMarkStyle}" Width="46" />`.
- **Icono de la ventana y del ejecutable**: `src/Bingo.App/Assets/app.ico`, un ICO
  multi-tamaño (16, 24, 32, 48, 64, 128 y 256) generado a partir de esa misma marca y
  declarado en el `.csproj` como `ApplicationIcon` + `Resource`.

Si cambias el dibujo de `Logo.xaml`, el icono `.ico` hay que regenerarlo con la misma marca
(renderizar el `ContentControl` con `RenderTargetBitmap` a cada tamaño y empaquetar los PNG
en el contenedor ICO).

## Bolas de bingo (gráficos)

Las bolas son **vectoriales** (`BallBrush` y `BallIdleBrush` en `src/Bingo.App/Resources/Styles.xaml`).
Se pintan con `DrawingBrush`, así que **no tienen fondo** (solo se dibuja el círculo), se
superponen a cualquier color y escalan sin pixelarse. La misma bola se usa en el tablero y en
los dos recuadros grandes de la derecha.

¿Prefieres usar tu propia imagen? Guarda el PNG **con transparencia** en
`src/Bingo.App/Assets/ball.png` y cambia los dos `DrawingBrush` por:

```xml
<ImageBrush x:Key="BallBrush" ImageSource="Assets/ball.png" Stretch="Uniform" />
<ImageBrush x:Key="BallIdleBrush" ImageSource="Assets/ball.png" Stretch="Uniform" Opacity="0.35" />
```

El resto de la interfaz no se toca. Eso sí: el PNG debe ser **la bola sin número**, porque la
aplicación pinta el número encima (la imagen de referencia traía el «90» incrustado).

## Requisitos

- SDK de .NET 10 (`dotnet --version` ≥ 10).
- Windows (WPF).

## Ejecutar

```powershell
dotnet run --project src\Bingo.App
```

## Compilar y probar

```powershell
dotnet build Bingo.slnx -c Release
dotnet test  Bingo.slnx -c Release
```

Las pruebas incluyen el dominio, los ViewModels (con un `IDialogService` falso) y una
prueba de humo que carga el XAML real y comprueba que el tablero genera sus 80 casillas.

## Estructura

```
Bingo.slnx
Directory.Build.props              Convenciones compartidas (Nullable, ImplicitUsings, ...)
src/
  Bingo.Core/                      Dominio sin dependencias de UI (testeable al 100 %)
    BingoGame.cs                   Estado de la partida: números, orden, figura, deshacer
    BingoFigure.cs                 Figura: nombre, descripción y patrones válidos (1 o varios)
    BingoPattern.cs                Patrón 5 × 5 de un cartón (# / .) con su etiqueta
    FigureCatalog.cs               Catálogo de figuras (incluye el generador de las 12 líneas)
    DrawResult.cs                  Ok / AlreadyDrawn / OutOfRange
  Bingo.App/                       WPF + MVVM
    App.xaml(.cs)                  Raíz de composición + recursos de la aplicación
    MainWindow.xaml(.cs)           Vista del tablero
    ViewModels/MainViewModel.cs    Estado enlazable + comandos
    ViewModels/NumberCellViewModel.cs
    Services/IDialogService.cs     Abstracción de diálogos (testeable)
    Services/DialogService.cs      Implementación con MessageBox/ventana modal
    Views/NewGameDialog.xaml(.cs)  Selección de figura
    Resources/Styles.xaml          Paleta, estilos y plantillas (tema claro, acento verde)
tests/
  Bingo.Core.Tests/                xUnit: dominio, ViewModel y humo de la ventana
```

## Decisiones de diseño

- **Separación en capas**: `Bingo.Core` no conoce WPF; toda la lógica vive ahí y se
  prueba sin interfaz. El `MainViewModel` solo traduce estado a propiedades enlazables.
- **MVVM con CommunityToolkit.Mvvm**: `[ObservableProperty]` y `[RelayCommand]` evitan
  código repetitivo; los comandos exponen `CanExecute` (por ejemplo «Deshacer» se
  deshabilita solo).
- **Cero lógica en el code-behind**: la ventana solo compone la vista; los estados
  visuales (bola cantada, última cantada, casilla no usada) se resuelven con `DataTrigger`
  en `Styles.xaml`.
- **Diálogos detrás de `IDialogService`**: el ViewModel se prueba con un doble, sin abrir
  ventanas. Los diálogos son ventanas WPF propias (`NewGameDialog`, `ConfirmDialog`) con la
  misma estética que el resto de la app: no se usa el `MessageBox` del sistema.
- **Estilos centralizados** en `Resources/Styles.xaml`: cambiar el tema es editar la
  paleta del inicio del archivo.

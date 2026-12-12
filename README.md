# Bingo 75 · Tablero de control

> **Descargar:** [última versión](https://github.com/richardrm15/bingo-app/releases/latest) →
> `Bingo.App.exe` (Windows x64, un único archivo, no necesita instalar .NET).

Aplicación de escritorio **WPF (.NET 10)** para registrar a mano los números que van
saliendo en una partida de bingo de 75 números (sin tómbola).

## Qué hace

- **Tablero 8 × 10** con los 75 números a tamaño máximo en casillas limpias (sin adornos
  circulares): claras mientras el número no sale y verdes con el número blanco cuando se cantan.
  Las 5 casillas sobrantes quedan vacías.
- **El número más reciente** se resalta en verde oscuro con borde brillante; el orden en que salió
  cada número aparece en su tooltip («Número 47 · salió en la posición 5»).
- Panel derecho amplio dedicado al **último número cantado** a tamaño máximo.
- Botón **«Nueva partida»**: pregunta **sí/no** antes de borrar el tablero cuando ya hay
  números cantados. Si se cancela, el tablero **no se modifica**.
- Botón **«Deshacer»** para quitar el último número cantado.
- **Arranca maximizada** y el botón **«Pantalla completa»** (o `F11`) oculta la barra de título y
  la barra de tareas; `Esc` o el mismo botón vuelven al estado anterior.
- Contador de progreso (`12 / 75`) y barra de estado con mensajes de validación.

### Cómo registrar un número

Haz **clic en la casilla** del número que va saliendo. La casilla se marca en verde, el número
aparece a tamaño máximo en el panel de «último número cantado» y el contador avanza.

Si el número ya había salido, la barra de estado lo avisa y el tablero no cambia.

### Atajos de teclado

| Atajo | Acción |
|---|---|
| `Ctrl + Z` | Deshacer el último número |
| `Ctrl + N` | Nueva partida |
| `F11` | Entrar o salir de pantalla completa |
| `Esc` | Salir de pantalla completa |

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
publish.ps1                        Script para generar el ejecutable único win-x64
src/
  Bingo.Core/                      Dominio sin dependencias de UI (testeable al 100 %)
    BingoGame.cs                   Estado de la partida: números, orden, deshacer
    DrawResult.cs                  Ok / AlreadyDrawn / OutOfRange
  Bingo.App/                       WPF + MVVM
    App.xaml(.cs)                  Raíz de composición + recursos de la aplicación
    MainWindow.xaml(.cs)           Vista del tablero y del último número cantado
    Assets/app.ico                 Icono multi-tamaño de la ventana y del ejecutable
    Properties/PublishProfiles/
      win-x64.pubxml               Perfil de publicación autónomo (un único archivo)
    ViewModels/MainViewModel.cs    Estado enlazable + comandos
    ViewModels/NumberCellViewModel.cs
    Services/IDialogService.cs     Abstracción de diálogos (testeable)
    Services/DialogService.cs      Implementación con ventana modal
    Views/ConfirmDialog.xaml(.cs)  Confirmación de borrado
    Resources/Logo.xaml            Marca vectorial de la aplicación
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
- **Cero lógica de negocio en el code-behind**: la ventana solo compone la vista y gestiona
  el estado de pantalla completa; los estados visuales (casilla cantada, última cantada,
  casilla no usada) se resuelven con `DataTrigger` en `Styles.xaml`.
- **Diálogos detrás de `IDialogService`**: el ViewModel se prueba con un doble, sin abrir
  ventanas. La confirmación usa una ventana WPF propia (`ConfirmDialog`) con la
  misma estética que el resto de la app: no se usa el `MessageBox` del sistema.
- **Estilos centralizados** en `Resources/Styles.xaml`: cambiar el tema es editar la
  paleta del inicio del archivo.

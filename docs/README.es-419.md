<p align="center"><img src="../.github/icon.png" width="128" height="128" alt="Icono de la app"></p>

<h1 align="center">Configurador de teclados de macros para Windows</h1>

<p align="center">
  <img alt="Windows 10 (2004)+ · 11" src="https://img.shields.io/badge/Windows-10%20(2004)%2B%20·%2011-0078D4?logo=windows&logoColor=white">
  <img alt="x64 · ARM64" src="https://img.shields.io/badge/x64%20·%20ARM64-5E5CE6">
  <img alt=".NET 10 · WinUI 3" src="https://img.shields.io/badge/.NET%2010-WinUI%203-512BD4?logo=dotnet&logoColor=white">
  <a href="../LICENSE"><img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"></a>
</p>

<p align="center"><a href="https://mini-kb.hobbyworker.me/es-419/">Sitio web</a> · <a href="https://hobbyworker.me/es-419/projects/minikeyboard/">Blog</a> · <a href="mailto:support@hobbyworker.me">Contacto</a></p>

<p align="center"><a href="../README.md">English</a> · <a href="README.ko.md">한국어</a> · <a href="README.ar.md">العربية</a> · <a href="README.de.md">Deutsch</a> · <a href="README.es.md">Español</a> · <b>Español (Latinoamérica)</b> · <a href="README.fr.md">Français</a> · <a href="README.hi.md">हिन्दी</a> · <a href="README.id.md">Bahasa Indonesia</a> · <a href="README.it.md">Italiano</a> · <a href="README.ja.md">日本語</a> · <a href="README.nl.md">Nederlands</a> · <a href="README.pl.md">Polski</a> · <a href="README.pt-BR.md">Português (Brasil)</a> · <a href="README.pt-PT.md">Português (Portugal)</a> · <a href="README.ru.md">Русский</a> · <a href="README.sv.md">Svenska</a> · <a href="README.th.md">ไทย</a> · <a href="README.tr.md">Türkçe</a> · <a href="README.vi.md">Tiếng Việt</a> · <a href="README.zh-Hans.md">简体中文</a> · <a href="README.zh-Hant.md">繁體中文</a></p>

Una app para Windows que escribe la configuración de las teclas en pequeños teclados de macros USB. Se venden en
muchos tamaños: desde los que solo tienen un botón giratorio hasta los de 21 teclas, con hasta cuatro botones
giratorios. Para cada tecla y cada acción de un botón giratorio (girar a la izquierda, presionar, girar a la derecha),
define en las capas 1–3 pulsaciones de teclas, una tecla multimedia o una acción del mouse, y también la
iluminación del teclado. Es la versión para Windows de una app para macOS creada con las mismas reglas, y usa los
mismos comandos.

<p align="center"><img src="../.github/devices.png" width="560" alt="Dos pequeños teclados de macros USB: seis teclas y un botón giratorio, doce teclas y dos botones giratorios"></p>

| Teclado | Disposición | Lectura | Demora | Iluminación | Probado |
|---|---|---|---|---|---|
| `1189:8890` | la defines tú — teclas (hasta 12), teclas por fila, botones giratorios (hasta 2) | no | no | tres modos | sí — 6 teclas y un botón giratorio |
| fabricante `1189` o `514C`, producto `8840` · `8842` · `8830`–`8833` · `8850` · `8851`, firmware nuevo | según lo que indica el teclado — 26 disposiciones | al conectarlo | antes de cada pulsación | un modo y un color para cada una de las teclas 1–16 | sí — `514C:8850`, 12 teclas y 2 botones giratorios |
| los mismos, firmware antiguo | según lo que indica el teclado | al conectarlo | una por tecla | un color y un modo | no |
| los mismos, sin indicar su tipo | la eliges tú — 26 disposiciones | no | no | un color y un modo | no |

El `1189:8890` es el teclado con el que trabaja la herramienta de configuración para Windows del fabricante,
“MINI KeyBoard”; los demás son los que busca la app multiplataforma del fabricante, “MINI_KEYBOARD”. La app usa los
comandos de ambas herramientas. La mayoría de los teclados del segundo tipo indican cuántas teclas y botones
giratorios tienen y qué firmware usan, así que la app dibuja la misma disposición que dibujaría la app del
fabricante; si un teclado no lo indica, usa la que elijas entre esas disposiciones. La app del fabricante no conoce
el `1189:8890` y su propia herramienta no dibuja ninguna forma, así que no se sabe cuál es su forma real. Por eso,
tú indicas cuántas teclas y botones giratorios tiene y cuántas teclas hay en cada fila, y la app los dibuja tal
cual, bien ordenados.

La app está disponible en 22 idiomas: inglés, coreano, japonés, chino (simplificado y tradicional), alemán, español
(España y Latinoamérica), francés, italiano, neerlandés, portugués (Brasil y Portugal), polaco, ruso, sueco, turco,
indonesio, vietnamita, tailandés, hindi y árabe. Sigue el idioma de Windows (o el que elijas en Configuración); en
cualquier otro idioma, aparece en inglés.

El código fuente de este repositorio tiene licencia MIT. Algunas partes de la app que se distribuye —su nombre, su
icono y sus enlaces— no están incluidas en este código. El icono de arriba se muestra solo como referencia: no está
cubierto por la licencia MIT, sino por CC BY-SA 4.0 ([`LICENSES/CC-BY-SA-4.0.txt`](../LICENSES/CC-BY-SA-4.0.txt)), y
las compilaciones de este repositorio no lo incluyen.

## macOS, Windows, Linux y la web

MINIKeyboard tiene cuatro ediciones hechas con las mismas reglas: los mismos comandos y los mismos 22 idiomas. Las tres apps admiten los mismos teclados, y la edición web, que funciona en el navegador, todos menos el `1189:8890`.

| Repositorio | GitHub |
|---|---|
| **MINIKeyboardApple**<br><img alt="macOS 14+" src="https://img.shields.io/badge/macOS-14%2B-0A84FF?logo=apple&logoColor=white"> <img alt="Universal: Apple Silicon + Intel" src="https://img.shields.io/badge/Universal-Apple%20Silicon%20%2B%20Intel-5E5CE6"> <img alt="Swift 6" src="https://img.shields.io/badge/Swift-6-F05138?logo=swift&logoColor=white"> <img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"> | [github.com/hobbyworker/MINIKeyboardApple](https://github.com/hobbyworker/MINIKeyboardApple) |
| **MINIKeyboardWin**<br><img alt="Windows 10 (2004)+ · 11" src="https://img.shields.io/badge/Windows-10%20(2004)%2B%20·%2011-0078D4?logo=windows&logoColor=white"> <img alt="x64 · ARM64" src="https://img.shields.io/badge/x64%20·%20ARM64-5E5CE6"> <img alt=".NET 10 · WinUI 3" src="https://img.shields.io/badge/.NET%2010-WinUI%203-512BD4?logo=dotnet&logoColor=white"> <img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"> | [github.com/hobbyworker/MINIKeyboardWin](https://github.com/hobbyworker/MINIKeyboardWin) |
| **MINIKeyboardLinux**<br><img alt="Linux" src="https://img.shields.io/badge/Linux-GTK%204%20·%20libadwaita-4A86CF?logo=linux&logoColor=white"> <img alt="Flatpak: x86_64 · aarch64" src="https://img.shields.io/badge/Flatpak-x86__64%20·%20aarch64-4A90D9?logo=flatpak&logoColor=white"> <img alt="Rust" src="https://img.shields.io/badge/Rust-2024-B7410E?logo=rust&logoColor=white"> <img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"> | [github.com/hobbyworker/MINIKeyboardLinux](https://github.com/hobbyworker/MINIKeyboardLinux) |
| **MINIKeyboardWeb**<br><img alt="Chrome · Edge" src="https://img.shields.io/badge/Chrome%20·%20Edge-WebHID-4285F4?logo=googlechrome&logoColor=white"> <img alt="Windows · macOS · Linux" src="https://img.shields.io/badge/Windows%20·%20macOS%20·%20Linux-5E5CE6"> <img alt="TypeScript · Svelte 5" src="https://img.shields.io/badge/TypeScript-Svelte%205-3178C6?logo=typescript&logoColor=white"> <img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"> | [github.com/hobbyworker/MINIKeyboardWeb](https://github.com/hobbyworker/MINIKeyboardWeb) |

## Descarga

Descarga el instalador para tu PC desde la página [Releases](https://github.com/hobbyworker/MINIKeyboardWin/releases) y
ejecútalo: `MINIKeyboard-<versión>-x64-Setup.exe` para Intel y AMD, y `-arm64-Setup.exe` para ARM. Se instala en tu
carpeta de usuario sin permisos de administrador y crea accesos directos en el escritorio y en el menú Inicio. El
instalador no está firmado, así que la primera vez Windows muestra “Windows protegió su PC”: elige **Más información**
y después **Ejecutar de todas formas**.

La app se actualiza sola. Busca una versión nueva al iniciarse y una vez al día (**Configuración ▸ App ▸ Buscar
actualizaciones automáticamente**), y también cuando eliges ⋯ ▸ **Buscar actualizaciones…**. Si hay una, elige
**Actualizar y reiniciar** en la barra de la parte superior de la ventana. Tu configuración se conserva. Los archivos
`.nupkg` y `releases.*.json` de la página Releases son los que descarga la app para actualizarse; no los necesitas.
Para desinstalar la app, ve a Configuración ▸ Aplicaciones ▸ Aplicaciones instaladas de Windows.

## Requisitos

- Windows 10 versión 2004 o posterior, o Windows 11, en x64 o ARM64
- No hace falta ningún controlador ni ningún permiso: los dos tipos se abren como dispositivos HID.
  - El `1189:8890` se escribe a través de su interfaz de configuración (interfaz USB 1), como hace la herramienta del
    fabricante. La app nunca lee lo que tecleas. La única excepción es **Escribir con el teclado**, mientras esté
    activado.
  - Los demás teclados se escriben a través de su primera interfaz USB, como hace la app del fabricante. Mientras
    tanto, puedes seguir escribiendo con el teclado como siempre.

## Compilación

Necesita el SDK de .NET 10 (10.0.402 o posterior); no hace falta Visual Studio. La app solo se compila en Windows;
las tres bibliotecas y las pruebas se compilan en cualquier sistema.

```powershell
copy Brand.props.example Brand.props                                 # una vez — después, rellena BrandName
dotnet build src/MINIKeyboard/MINIKeyboard.csproj -p:Platform=x64    # en un PC ARM, -p:Platform=ARM64
dotnet test --project tests/MINIKeyboard.Domain.Tests                # y Data.Tests, Presentation.Tests — no se toca ningún teclado
```

La app queda en `src/MINIKeyboard/bin/<x64 o ARM64>/Debug/net10.0-windows10.0.26100.0/MINIKeyboard.exe`.

El nombre, el icono y los enlaces de la app no están en el repositorio: pon los tuyos en `Brand.props`. Sin un nombre
(`BrandName`), solo la app se detiene y pide uno; las bibliotecas y las pruebas se compilan tal cual. El icono, la
línea de copyright y los enlaces son opcionales: sin icono, la app usa el icono genérico de Windows.

Cada compilación es de uno de tres tipos (`-p:Distribution=…`). `Source`, el predeterminado, no tiene actualizaciones
propias. `Direct` se instala y se actualiza con [Velopack](https://velopack.io): `BrandUpdateUrl` indica dónde están
las versiones nuevas —un repositorio de GitHub (sus Releases) o cualquier otra dirección o carpeta que contenga el feed
de Velopack—. `Store` es el lugar reservado para una compilación para Microsoft Store, que todavía no está lista.

⋯ ▸ **Simulador** permite probar la app sin el teclado en cuestión: elige un `1189:8890`, una disposición del
firmware nuevo o un teclado que no indique su tipo, y la app actúa como si estuviera conectado, con los mismos
comandos y sin enviar nada por USB. Mientras se usa, una barra naranja en la parte superior de la ventana lo indica, y
**Volver al teclado por USB** vuelve atrás. Las compilaciones Debug ofrecen todos los tipos (los otros ID de informe del
`1189:8890` y el firmware antiguo), y con `MINIKEYBOARD_SIMULATED_KEYBOARD` (por ejemplo, `8890-3`), la app arranca con
ese teclado. ⋯ ▸ **Registro del dispositivo** (Ctrl+Alt+L) muestra todos los informes escritos y todas las respuestas.

## Uso

1. Conecta el teclado por USB. La app lo encuentra y, si es del segundo tipo, le pregunta qué teclado es; si
   responde, lo lee enseguida.
2. Si un teclado no indica su forma, la primera vez eliges su disposición —una de las de la app del fabricante o,
   para el `1189:8890`, el número de teclas, de teclas por fila y de botones giratorios— y cómo está colocado delante
   de ti. La app recuerda ambas cosas para ese ID USB. Más adelante puedes cambiarlas con **Forma…** y **Girar**
   (Ctrl+T). Un teclado que indica su forma solo se puede girar.
3. Elige una capa y, en el dibujo del teclado, una tecla o una acción de un botón giratorio. Arrastra una tecla o una
   acción de un botón giratorio sobre otra para intercambiarlas. Arrastra desde un espacio vacío para seleccionar varias
   y, después, arrastra una de ellas para moverlas todas.
4. Asígnale una acción:
   - **Teclas** — mantén presionadas las teclas de modificación (Ctrl, Alt, Shift, Win y las de la derecha) y haz
     clic en las teclas; cada clic agrega una pulsación. **Solo modificadores** convierte la tecla en una tecla de
     modificación. **QWERTY** coloca las teclas como en un teclado completo y **ABC**, por grupos. Solo puedes hacer
     clic en las teclas que admite el teclado.
   - **Escribir con el teclado**, junto a **QWERTY** y **ABC** — presiona las teclas en tu propio teclado en lugar de
     hacer clic en ellas. Se incluyen los modificadores que mantengas presionados y, si presionas solo modificadores, la
     tecla se convierte en una tecla de modificación. Mientras esté activado, los atajos van a la tecla, no a la app.
     También van a la tecla Win, Alt+Tab y las demás que Windows se reserva, salvo Ctrl+Alt+Del y Win+L. Mientras haya un
     lector de pantalla en uso, se las queda Windows.
   - **Multimedia**, **Mouse** — sustituyen lo que hacía la tecla.
   - **LED** — la iluminación de la capa. En el firmware nuevo, elige una de las teclas 1–16 para darle un color.
   - **Demora** — en el firmware que guarda las demoras.
5. **Guardar** (Ctrl+S) escribe lo que ha cambiado. **Leer** (Ctrl+R) trae la configuración actual de los teclados
   que permiten leerla.

En ⋯ ▸ **Configuración** (Ctrl+,) eliges el idioma de la interfaz (uno de los 22 o el de Windows) y el modo claro u
oscuro. La app de la página Releases también tiene ahí **App ▸ Buscar actualizaciones automáticamente**. En
**Acerca de**, al final, ves la versión, los enlaces y **Software incluido**: las licencias del software que trae la app.

**Configuración ▸ Teclados** tiene opciones para cada teclado que hayas conectado. Los teclados que indican lo mismo las
comparten.

En **Configuración ▸ Teclados ▸ Soluciones para fallos del firmware**, **Evitar la repetición de teclas tras cambiar la
iluminación** está activado de forma predeterminada. El firmware del `1189:8890` repite sin parar el primer carácter de
una tecla después de guardar la iluminación (el software del fabricante hace lo mismo), así que la app envía una orden de
guardado más, sin ninguna tecla, después de la iluminación. Si lo desactivas, la app envía solo lo mismo que el software
del fabricante. Además, este teclado olvida su iluminación al desconectarlo.

En el `1189:8890`, **F13–F24** y **Más teclas multimedia** agregan teclas que el software del fabricante no ofrece. Se han
probado en un teclado con el ID de informe 3, donde están activadas desde el principio. Con el ID de informe 0 o 2,
F13–F24 no se han probado y empiezan desactivadas, y las demás teclas multimedia no se pueden agregar.

En un teclado que indica su tipo, **Comunicación** define cómo habla la app con él. **Automático** sigue el tipo indicado
y pregunta de las dos maneras a un tipo que aún no se ha probado; **Antiguo** y **Estándar** fijan una de ellas. Si las
teclas no se leen o no se guardan bien, prueba otra opción. También está en **Información del teclado** (ⓘ).

## Estructura

Las reglas están en tres bibliotecas cuyas dependencias apuntan solo hacia dentro: una capa que intente alcanzar algo
de fuera no compila.

```
src/
├── MINIKeyboard.Domain/        teclados, acciones, los controles de cada disposición y lo que admite cada teclado; puertos; casos de uso (solo la biblioteca de clases base)
├── MINIKeyboard.Data/          los comandos de cada teclado y la numeración de sus controles; búsqueda del teclado y escritura por HID (SetupAPI, hid.dll); teclados simulados
├── MINIKeyboard.Presentation/  modelos de vista y los valores que dibujan las pantallas — la geometría de las disposiciones, tablas de teclas y colores (sin framework de UI)
├── MINIKeyboard.Views/         WinUI 3 — solo ve Presentation; una tabla de traducción por idioma (Translations/)
└── MINIKeyboard/               la raíz de composición (composition root), el único proyecto que los ve todos. Direct/ solo entra en la descarga directa (Velopack)
tests/                          xUnit — los bytes de cada comando, las disposiciones, las ediciones, el editor
Brand.props.example             el nombre, el icono, los enlaces y los valores de cada tipo de compilación — cópialo como Brand.props y rellénalo
LICENSES/                       la licencia del icono de arriba (CC BY-SA 4.0)
```

El objetivo es cero advertencias. Las advertencias se corrigen, no se desactivan.

## Limitaciones

- Hasta ahora, la escritura se ha probado en dos teclados, en Windows 11: un `1189:8890` con seis teclas y un botón
  giratorio, tanto en PC ARM64 como x64, y un `514C:8850` con doce teclas y dos botones giratorios, con firmware
  nuevo, en ARM64. Todavía no se ha probado en Windows 10. Los demás teclados se escriben tal como lo hace la app de
  su fabricante —los comandos son los de la app para macOS, byte a byte, y las pruebas los fijan—, pero todavía no se
  ha comprobado ninguno con un teclado real.
- El `1189:8890` y los teclados que no indican su tipo no pueden informar de su configuración, así que la app solo
  muestra lo que se ha definido en ella.
- Un teclado abierto cada vez. Si hay varios conectados, el botón junto al estado de conexión elige cuál; la app abre
  el que se eligió la última vez o, si no, el primero que encuentra, empezando por un `1189:8890`.
- Una tecla no puede mover el mouse ni arrastrar.

## Licencia

MIT — consulta [LICENSE](../LICENSE). El icono de arriba: CC BY-SA 4.0 — consulta
[LICENSES/CC-BY-SA-4.0.txt](../LICENSES/CC-BY-SA-4.0.txt).

La app también incluye componentes de Microsoft —el Windows App SDK y el Windows SDK for .NET— que no están bajo
MIT, sino bajo los términos propios de Microsoft. Esos términos están en la app, en Configuración ▸ Acerca de ▸
**Software incluido**, y usar la app supone aceptarlos para esos componentes.

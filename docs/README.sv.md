<p align="center"><img src="../.github/icon.png" width="128" height="128" alt="Appikon"></p>

<h1 align="center">Konfigurationsverktyg för makrotangentbord i Windows</h1>

<p align="center">
  <img alt="Windows 10 (2004)+ · 11" src="https://img.shields.io/badge/Windows-10%20(2004)%2B%20·%2011-0078D4?logo=windows&logoColor=white">
  <img alt="x64 · ARM64" src="https://img.shields.io/badge/x64%20·%20ARM64-5E5CE6">
  <img alt=".NET 10 · WinUI 3" src="https://img.shields.io/badge/.NET%2010-WinUI%203-512BD4?logo=dotnet&logoColor=white">
  <a href="../LICENSE"><img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"></a>
</p>

<p align="center"><a href="https://mini-kb.hobbyworker.me/sv/">Webbplats</a> · <a href="https://hobbyworker.me/sv/projects/minikeyboard/">Blogg</a> · <a href="mailto:support@hobbyworker.me">Kontakt</a></p>

<p align="center"><a href="../README.md">English</a> · <a href="README.ko.md">한국어</a> · <a href="README.ar.md">العربية</a> · <a href="README.de.md">Deutsch</a> · <a href="README.es.md">Español</a> · <a href="README.es-419.md">Español (Latinoamérica)</a> · <a href="README.fr.md">Français</a> · <a href="README.hi.md">हिन्दी</a> · <a href="README.id.md">Bahasa Indonesia</a> · <a href="README.it.md">Italiano</a> · <a href="README.ja.md">日本語</a> · <a href="README.nl.md">Nederlands</a> · <a href="README.pl.md">Polski</a> · <a href="README.pt-BR.md">Português (Brasil)</a> · <a href="README.pt-PT.md">Português (Portugal)</a> · <a href="README.ru.md">Русский</a> · <b>Svenska</b> · <a href="README.th.md">ไทย</a> · <a href="README.tr.md">Türkçe</a> · <a href="README.vi.md">Tiếng Việt</a> · <a href="README.zh-Hans.md">简体中文</a> · <a href="README.zh-Hant.md">繁體中文</a></p>

En Windows-app som skriver tangentinställningar till små USB-makrotangentbord – sådana som säljs med allt från ett
enda vred till 21 tangenter och upp till fyra vred. För varje åtgärd på en tangent eller ett vred (vrid åt vänster,
tryck, vrid åt höger) ställer den in tangenttryckningar, en medietangent eller en musåtgärd på lager 1–3, och
dessutom tangentbordets belysning. Den är Windows-motsvarigheten till en macOS-app som bygger på samma regler, och
använder samma kommandon.

<p align="center"><img src="../.github/devices.png" width="560" alt="Två små USB-makrotangentbord: sex tangenter och ett vred, tolv tangenter och två vred"></p>

| Tangentbord | Layout | Läses tillbaka | Fördröjning | Belysning | Testat |
|---|---|---|---|---|---|
| `1189:8890` | du bestämmer – tangenter (upp till 12), tangenter per rad, vred (upp till 2) | nej | nej | tre lägen | ja – 6 tangenter och ett vred |
| tillverkare `1189` eller `514C`, produkt `8840` · `8842` · `8830`–`8833` · `8850` · `8851`, nyare fast programvara | som tangentbordet anger – 26 layouter | vid anslutning | före varje tangenttryckning | ett läge och en färg för var och en av tangenterna 1–16 | ja – `514C:8850`, 12 tangenter och 2 vred |
| samma, äldre fast programvara | som tangentbordet anger | vid anslutning | en per tangent | en färg och ett läge | nej |
| samma, utan att ange vilken typ det är | du väljer – 26 layouter | nej | nej | en färg och ett läge | nej |

`1189:8890` är det tangentbord som tillverkarens Windows-verktyg ”MINI KeyBoard” hanterar; de övriga är de
tangentbord som tillverkarens plattformsoberoende app ”MINI_KEYBOARD” letar efter. Appen använder båda verktygens
kommandon. De flesta tangentborden av det andra slaget anger hur många tangenter och vred de har och vilken fast
programvara de kör, och då ritar appen samma layout som tillverkarens app skulle rita. Ett tangentbord som inte
anger det får den av layouterna som du väljer. Tillverkarens app känner inte till `1189:8890`, och dess eget verktyg
ritar ingen form, så den verkliga formen är okänd: du anger hur många tangenter och vred det har och hur många
tangenter det är per rad, och appen ritar en prydlig uppställning utifrån det.

Appen finns på 22 språk – engelska, koreanska, japanska, kinesiska (förenklad och traditionell), tyska, spanska
(Spanien och Latinamerika), franska, italienska, nederländska, portugisiska (Brasilien och Portugal), polska, ryska,
svenska, turkiska, indonesiska, vietnamesiska, thailändska, hindi och arabiska – och följer språket i Windows (eller
det du väljer i Inställningar). På andra språk visas den på engelska.

Källkoden i det här arkivet är MIT-licensierad. Några delar av den distribuerade appen ingår inte i den här
källkoden – dess namn, ikon och länkar. Ikonen högst upp visas som referens: den omfattas inte av MIT-licensen utan
av CC BY-SA 4.0 ([`LICENSES/CC-BY-SA-4.0.txt`](../LICENSES/CC-BY-SA-4.0.txt)), och byggen från det här arkivet
innehåller den inte.

## macOS, Windows, Linux och webben

MINIKeyboard finns i fyra utgåvor som bygger på samma regler – samma kommandon, samma 22 språk. De tre apparna hanterar samma tangentbord; webbutgåvan, som körs i webbläsaren, hanterar alla utom `1189:8890`.

| Arkiv | GitHub |
|---|---|
| **MINIKeyboardApple**<br><img alt="macOS 14+" src="https://img.shields.io/badge/macOS-14%2B-0A84FF?logo=apple&logoColor=white"> <img alt="Universal: Apple Silicon + Intel" src="https://img.shields.io/badge/Universal-Apple%20Silicon%20%2B%20Intel-5E5CE6"> <img alt="Swift 6" src="https://img.shields.io/badge/Swift-6-F05138?logo=swift&logoColor=white"> <img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"> | [github.com/hobbyworker/MINIKeyboardApple](https://github.com/hobbyworker/MINIKeyboardApple) |
| **MINIKeyboardWin**<br><img alt="Windows 10 (2004)+ · 11" src="https://img.shields.io/badge/Windows-10%20(2004)%2B%20·%2011-0078D4?logo=windows&logoColor=white"> <img alt="x64 · ARM64" src="https://img.shields.io/badge/x64%20·%20ARM64-5E5CE6"> <img alt=".NET 10 · WinUI 3" src="https://img.shields.io/badge/.NET%2010-WinUI%203-512BD4?logo=dotnet&logoColor=white"> <img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"> | [github.com/hobbyworker/MINIKeyboardWin](https://github.com/hobbyworker/MINIKeyboardWin) |
| **MINIKeyboardLinux**<br><img alt="Linux" src="https://img.shields.io/badge/Linux-GTK%204%20·%20libadwaita-4A86CF?logo=linux&logoColor=white"> <img alt="Flatpak: x86_64 · aarch64" src="https://img.shields.io/badge/Flatpak-x86__64%20·%20aarch64-4A90D9?logo=flatpak&logoColor=white"> <img alt="Rust" src="https://img.shields.io/badge/Rust-2024-B7410E?logo=rust&logoColor=white"> <img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"> | [github.com/hobbyworker/MINIKeyboardLinux](https://github.com/hobbyworker/MINIKeyboardLinux) |
| **MINIKeyboardWeb**<br><img alt="Chrome · Edge" src="https://img.shields.io/badge/Chrome%20·%20Edge-WebHID-4285F4?logo=googlechrome&logoColor=white"> <img alt="Windows · macOS · Linux" src="https://img.shields.io/badge/Windows%20·%20macOS%20·%20Linux-5E5CE6"> <img alt="TypeScript · Svelte 5" src="https://img.shields.io/badge/TypeScript-Svelte%205-3178C6?logo=typescript&logoColor=white"> <img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"> | [github.com/hobbyworker/MINIKeyboardWeb](https://github.com/hobbyworker/MINIKeyboardWeb) |

## Hämta

Hämta installationsprogrammet för din dator från sidan [Releases](https://github.com/hobbyworker/MINIKeyboardWin/releases)
och kör det – `MINIKeyboard-<version>-x64-Setup.exe` för Intel och AMD, `-arm64-Setup.exe` för ARM. Appen installeras
i din användarmapp utan administratörsbehörighet, med genvägar på skrivbordet och i Start-menyn. Installationsprogrammet
är inte signerat, så första gången visar Windows ”Windows skyddade datorn”: välj **Mer information** och sedan
**Kör ändå**.

Appen uppdaterar sig själv. Den letar efter en ny version när den startas och en gång om dagen
(**Inställningar ▸ App ▸ Leta efter uppdateringar automatiskt**), och när du väljer ⋯ ▸ **Leta efter uppdateringar…**.
När det finns en ny version väljer du **Uppdatera och starta om** i fältet högst upp i fönstret. Dina inställningar
finns kvar. Filerna `.nupkg` och `releases.*.json` på sidan Releases är det som appen laddar ned när den uppdateras;
du behöver dem inte. Om du vill ta bort appen använder du Inställningar ▸ Appar ▸ Installerade appar i Windows.

## Krav

- Windows 10 version 2004 eller senare, eller Windows 11, på x64 eller ARM64
- Ingen drivrutin och ingen behörighet: båda typerna öppnas som HID-enheter.
  - `1189:8890` skrivs till via sitt konfigurationsgränssnitt (USB-gränssnitt 1), precis som tillverkarens verktyg
    gör. Appen läser aldrig det du skriver. Det enda undantaget är **Skriv på tangentbordet**, medan det är på.
  - De övriga skrivs till via sitt första USB-gränssnitt, precis som tillverkarens app gör. Tangentbordet går att
    skriva med under tiden.

## Bygga

Det kräver .NET 10 SDK (10.0.402 eller senare) – Visual Studio behövs inte. Själva appen byggs bara i Windows; de
tre biblioteken och testerna kan byggas var som helst.

```powershell
copy Brand.props.example Brand.props                                 # en gång – fyll sedan i BrandName
dotnet build src/MINIKeyboard/MINIKeyboard.csproj -p:Platform=x64    # på en ARM-dator: -p:Platform=ARM64
dotnet test --project tests/MINIKeyboard.Domain.Tests                # och Data.Tests, Presentation.Tests – inget tangentbord berörs
```

Appen hamnar i `src/MINIKeyboard/bin/<x64 eller ARM64>/Debug/net10.0-windows10.0.26100.0/MINIKeyboard.exe`.

Appens namn, ikon och länkar finns inte i arkivet – lägg in dina egna i `Brand.props`. Utan ett namn (`BrandName`)
är det bara appen som stannar och ber om ett; biblioteken och testerna byggs som de är. Ikonen, upphovsrättsraden
och länkarna är valfria – utan ikon får appen Windows standardikon.

Ett bygge är ett av tre (`-p:Distribution=…`). `Source`, standardvalet, har inga egna uppdateringar. `Direct`
installeras och uppdateras av [Velopack](https://velopack.io): `BrandUpdateUrl` anger var de nya versionerna finns –
ett GitHub-arkiv (dess Releases) eller någon annan adress eller mapp som innehåller Velopacks flöde. `Store` är
platsen för ett Microsoft Store-bygge, som inte är klart än.

⋯ ▸ **Simulator** låter dig prova appen utan tangentbordet i fråga: välj ett `1189:8890`, en layout med nyare fast
programvara eller ett tangentbord som inte anger vilken typ det är, så beter sig appen som om det vore anslutet – med
samma kommandon, men utan att något skickas till USB. Så länge ett simulerat tangentbord används visas det med ett orange
fält högst upp i fönstret, och **Tillbaka till tangentbordet via USB** tar dig tillbaka. Debug-byggen erbjuder alla
typer (de andra rapport-ID:na för `1189:8890`, äldre fast programvara), och med `MINIKEYBOARD_SIMULATED_KEYBOARD`
(till exempel `8890-3`) startar appen med ett av dem. ⋯ ▸ **Enhetslogg** (Ctrl+Alt+L) visar varje rapport som skrivs
och varje svar.

## Använda appen

1. Anslut tangentbordet via USB. Appen hittar det och frågar ett tangentbord av det andra slaget vilken typ det är;
   ett tangentbord som svarar läses in direkt.
2. För ett tangentbord som inte anger sin form frågar appen första gången efter layouten – en av layouterna i
   tillverkarens app, eller för `1189:8890` antal tangenter, tangenter per rad och vred – och hur tangentbordet
   ligger framför dig. Appen kommer ihåg båda för det USB-ID:t. **Form…** och **Rotera** (Ctrl+T) ändrar dem
   senare; ett tangentbord som har angett sin form kan bara roteras.
3. Välj ett lager och sedan tangenten eller vredets åtgärd på tangentbordet. Dra en tangent eller en vredåtgärd till
   en annan för att byta plats på dem. Dra från en tom plats för att markera flera och dra sedan en av dem för att
   flytta alla.
4. Ge den en åtgärd:
   - **Tangenter** – håll ned specialtangenter (Ctrl, Alt, Shift, Win och de högra) och klicka sedan på tangenter;
     varje klick lägger till en tangenttryckning. **Endast specialtangenter** gör tangenten till en specialtangent.
     **QWERTY** visar tangenterna som på ett tangentbord i full storlek, **ABC** i grupper; bara de tangenter som
     tangentbordet tar emot går att klicka på.
   - **Skriv på tangentbordet**, bredvid **QWERTY** och **ABC** – tryck på tangenterna på ditt eget tangentbord i
     stället för att klicka på dem. Specialtangenter som du håller ned följer med, och enbart specialtangenter gör
     tangenten till en specialtangent. Medan det är på går kortkommandon till tangenten, inte till appen. Det gäller
     även Win, Alt+Tab och de andra som Windows behåller för egen del, utom Ctrl+Alt+Del och Win+L. Medan en
     skärmläsare körs stannar de hos Windows.
   - **Multimedia**, **Mus** – ersätter det som tangenten gjorde tidigare.
   - **LED** – lagrets belysning; med nyare fast programvara markerar du en av tangenterna 1–16 för att ge den en
     färg.
   - **Fördröjning** – med fast programvara som sparar fördröjningar.
5. **Spara** (Ctrl+S) skriver det som har ändrats. **Läs** (Ctrl+R) hämtar det som är lagrat i ett tangentbord som
   kan läsas tillbaka.

I ⋯ ▸ **Inställningar** (Ctrl+,) väljer du gränssnittets språk (ett av de 22 eller Windows språk) och ljust eller
mörkt utseende. Appen från sidan Releases har där också **App ▸ Leta efter uppdateringar automatiskt**. Under
**Om**, längst ned, finns versionen, länkarna och **Inkluderad programvara** – licenserna för det som följer med
appen.

**Inställningar ▸ Tangentbord** har alternativ för varje tangentbord som du har anslutit. Tangentbord som anger samma
sak delar dem.

Under **Inställningar ▸ Tangentbord ▸ Kringgå fel i fast programvara** finns **Förhindra tangentupprepning efter
ändrad belysning**, som är på som standard. När belysningen har sparats upprepar den fasta programvaran i `1189:8890`
en tangents första tecken i all oändlighet – tillverkarens program gör likadant – så appen skickar ytterligare en
sparning, utan någon tangent, efter belysningen. Om inställningen är av skickar appen exakt det som tillverkarens
program skickar. Det tangentbordet glömmer dessutom sin belysning när det kopplas ur.

För `1189:8890` lägger **F13–F24** och **Fler multimediatangenter** till tangenter som tillverkarens program inte
erbjuder. De har testats på ett tangentbord med rapport-ID 3, där de är på från början. Med rapport-ID 0 eller 2 har
F13–F24 inte testats och är av från början, och de andra multimediatangenterna kan inte läggas till.

För ett tangentbord som anger sin typ bestämmer **Kommunikation** hur appen talar med det. **Automatiskt** följer den
angivna typen och frågar en typ som inte har testats på båda sätten; **Äldre** och **Standard** låser ett av dem.
Prova ett annat alternativ om tangenter inte läses eller sparas rätt. Det finns också i **Tangentbordsinformation**
(ⓘ).

## Struktur

Reglerna finns i tre bibliotek vars beroenden pekar inåt – ett lager som sträcker sig utåt kompileras inte.

```
src/
├── MINIKeyboard.Domain/        tangentbord, åtgärder, kontrollerna i varje layout och vad varje tangentbord kan rymma; portarna; användningsfall (bara basklassbiblioteket)
├── MINIKeyboard.Data/          varje tangentbords kommandon och numren som dess kontroller har; att hitta tangentbordet och skriva via HID (SetupAPI, hid.dll); simulerade tangentbord
├── MINIKeyboard.Presentation/  vymodeller och värdena som skärmarna ritar – layouternas geometri, tangent- och färgtabeller (inget UI-ramverk)
├── MINIKeyboard.Views/         WinUI 3 – ser bara presentationslagret; en översättningstabell per språk (Translations/)
└── MINIKeyboard/               kompositionsroten: det enda projektet som ser dem alla. Direct/ ingår bara i direktnedladdningen (Velopack)
tests/                          xUnit – byten i varje kommando, layouterna, redigeringarna, redigeraren
Brand.props.example             namn, ikon, länkar och värdena för varje bygge – kopiera till Brand.props och fyll i
LICENSES/                       licensen för ikonen högst upp (CC BY-SA 4.0)
```

Noll varningar är ribban. Varningar åtgärdas, de stängs inte av.

## Begränsningar

- Skrivning har hittills testats på två tangentbord, i Windows 11: ett `1189:8890` med sex tangenter och ett vred, på
  både ARM64- och x64-datorer, och ett `514C:8850` med tolv tangenter och två vred, med nyare fast programvara, på
  ARM64. Det har ännu inte testats i Windows 10. De övriga tangentborden skrivs till på samma sätt som tillverkarens
  app gör – kommandona är macOS-appens, byte för byte, och tester låser dem – men inget av dem har testats ännu.
- `1189:8890` och tangentbord som inte anger vilken typ de är kan inte rapportera sina inställningar, så appen visar
  bara det som har ställts in i den.
- Ett tangentbord i taget är öppet. Om flera är anslutna väljer du vilket med knappen bredvid anslutningsstatusen;
  appen öppnar det som valdes senast, eller annars det första den hittar, med `1189:8890` först.
- En tangent kan varken flytta musen eller dra.

## Licens

MIT – se [LICENSE](../LICENSE). Ikonen högst upp: CC BY-SA 4.0 – se [LICENSES/CC-BY-SA-4.0.txt](../LICENSES/CC-BY-SA-4.0.txt).

Appen innehåller också komponenter från Microsoft – Windows App SDK och Windows SDK for .NET – som licensieras under
Microsofts egna villkor, inte MIT. Villkoren finns i appen under Inställningar ▸ Om ▸ **Inkluderad programvara**, och
genom att använda appen godkänner du dem för de komponenterna.

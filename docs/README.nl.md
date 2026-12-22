<p align="center"><img src="../.github/icon.png" width="128" height="128" alt="Pictogram van de app"></p>

<h1 align="center">Macrotoetsenbord instellen op Windows</h1>

<p align="center">
  <img alt="Windows 10 (2004)+ · 11" src="https://img.shields.io/badge/Windows-10%20(2004)%2B%20·%2011-0078D4?logo=windows&logoColor=white">
  <img alt="x64 · ARM64" src="https://img.shields.io/badge/x64%20·%20ARM64-5E5CE6">
  <img alt=".NET 10 · WinUI 3" src="https://img.shields.io/badge/.NET%2010-WinUI%203-512BD4?logo=dotnet&logoColor=white">
  <a href="../LICENSE"><img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"></a>
</p>

<p align="center"><a href="https://mini-kb.hobbyworker.me/nl/">Website</a> · <a href="https://hobbyworker.me/nl/projects/minikeyboard/">Blog</a> · <a href="mailto:support@hobbyworker.me">Contact</a></p>

<p align="center"><a href="../README.md">English</a> · <a href="README.ko.md">한국어</a> · <a href="README.ar.md">العربية</a> · <a href="README.de.md">Deutsch</a> · <a href="README.es.md">Español</a> · <a href="README.es-419.md">Español (Latinoamérica)</a> · <a href="README.fr.md">Français</a> · <a href="README.hi.md">हिन्दी</a> · <a href="README.id.md">Bahasa Indonesia</a> · <a href="README.it.md">Italiano</a> · <a href="README.ja.md">日本語</a> · <b>Nederlands</b> · <a href="README.pl.md">Polski</a> · <a href="README.pt-BR.md">Português (Brasil)</a> · <a href="README.pt-PT.md">Português (Portugal)</a> · <a href="README.ru.md">Русский</a> · <a href="README.sv.md">Svenska</a> · <a href="README.th.md">ไทย</a> · <a href="README.tr.md">Türkçe</a> · <a href="README.vi.md">Tiếng Việt</a> · <a href="README.zh-Hans.md">简体中文</a> · <a href="README.zh-Hant.md">繁體中文</a></p>

Een Windows-app die toetsinstellingen naar kleine USB-macrotoetsenborden schrijft – de toetsenborden die te koop zijn
met alles van één draaiknop tot 21 toetsen, en met maximaal vier draaiknoppen. Voor elke actie van een toets of
draaiknop (linksom draaien, indrukken, rechtsom draaien) stelt de app op de lagen 1–3 toetsaanslagen, een mediatoets
of een muisactie in, en daarnaast de verlichting van het toetsenbord. Het is de Windows-tegenhanger van een macOS-app
die op dezelfde regels is gebouwd, en gebruikt dezelfde commando's.

<p align="center"><img src="../.github/devices.png" width="560" alt="Twee kleine USB-macrotoetsenborden: zes toetsen en een draaiknop, twaalf toetsen en twee draaiknoppen"></p>

| Toetsenbord | Indeling | Uitlezen | Vertraging | Verlichting | Getest |
|---|---|---|---|---|---|
| `1189:8890` | stel je zelf in – toetsen (maximaal 12), toetsen per rij, draaiknoppen (maximaal 2) | nee | geen | drie modi | ja – 6 toetsen en een draaiknop |
| fabrikant `1189` of `514C`, product `8840` · `8842` · `8830`–`8833` · `8850` · `8851`, nieuwere firmware | zoals het toetsenbord meldt – 26 indelingen | bij het verbinden | vóór elke toetsaanslag | een modus, en een kleur voor elk van de toetsen 1–16 | ja – `514C:8850`, 12 toetsen en 2 draaiknoppen |
| dezelfde, oudere firmware | zoals het toetsenbord meldt | bij het verbinden | één per toets | een kleur en een modus | nee |
| dezelfde, die hun type niet doorgeven | kies je zelf – 26 indelingen | nee | geen | een kleur en een modus | nee |

De `1189:8890` is het toetsenbord waarmee de Windows-tool ‘MINI KeyBoard’ van de fabrikant werkt; de andere zijn de
toetsenborden waarnaar de platformonafhankelijke app ‘MINI_KEYBOARD’ van de fabrikant zoekt. De app gebruikt de
commando's van beide tools. De meeste toetsenborden van de tweede soort geven door hoeveel toetsen en draaiknoppen
ze hebben en welke firmware erop draait, en dan tekent de app de indeling zoals de app van de fabrikant dat zou doen;
een toetsenbord dat dat niet doorgeeft, krijgt de indeling die je daaruit kiest. De app van de fabrikant kent de
`1189:8890` niet en de eigen tool van dat toetsenbord tekent geen vorm, dus de echte vorm is onbekend: je geeft aan
hoeveel toetsen en draaiknoppen het heeft en hoeveel toetsen er op een rij staan, en de app tekent daar een nette
indeling van.

De app is beschikbaar in 22 talen – Engels, Koreaans, Japans, Chinees (vereenvoudigd en traditioneel), Duits, Spaans
(Spanje en Latijns-Amerika), Frans, Italiaans, Nederlands, Portugees (Brazilië en Portugal), Pools, Russisch, Zweeds,
Turks, Indonesisch, Vietnamees, Thai, Hindi en Arabisch – en volgt de taal van Windows (of de taal die je in
Instellingen kiest). In andere talen verschijnt de app in het Engels.

De broncode in deze repository valt onder de MIT-licentie. Een paar onderdelen van de uitgebrachte app maken geen
deel uit van deze broncode: de naam, het pictogram en de links. Het pictogram bovenaan staat er ter illustratie: het
valt niet onder de MIT-licentie maar onder CC BY-SA 4.0 ([`LICENSES/CC-BY-SA-4.0.txt`](../LICENSES/CC-BY-SA-4.0.txt)),
en het zit niet in builds uit deze repository.

## macOS, Windows, Linux en het web

MINIKeyboard bestaat in vier edities die op dezelfde regels zijn gebouwd – dezelfde commando's, dezelfde 22 talen. De drie apps ondersteunen dezelfde toetsenborden; de webeditie, die in de browser draait, ondersteunt ze allemaal behalve de `1189:8890`.

| Repository | GitHub |
|---|---|
| **MINIKeyboardApple**<br><img alt="macOS 14+" src="https://img.shields.io/badge/macOS-14%2B-0A84FF?logo=apple&logoColor=white"> <img alt="Universal: Apple Silicon + Intel" src="https://img.shields.io/badge/Universal-Apple%20Silicon%20%2B%20Intel-5E5CE6"> <img alt="Swift 6" src="https://img.shields.io/badge/Swift-6-F05138?logo=swift&logoColor=white"> <img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"> | [github.com/hobbyworker/MINIKeyboardApple](https://github.com/hobbyworker/MINIKeyboardApple) |
| **MINIKeyboardWin**<br><img alt="Windows 10 (2004)+ · 11" src="https://img.shields.io/badge/Windows-10%20(2004)%2B%20·%2011-0078D4?logo=windows&logoColor=white"> <img alt="x64 · ARM64" src="https://img.shields.io/badge/x64%20·%20ARM64-5E5CE6"> <img alt=".NET 10 · WinUI 3" src="https://img.shields.io/badge/.NET%2010-WinUI%203-512BD4?logo=dotnet&logoColor=white"> <img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"> | [github.com/hobbyworker/MINIKeyboardWin](https://github.com/hobbyworker/MINIKeyboardWin) |
| **MINIKeyboardLinux**<br><img alt="Linux" src="https://img.shields.io/badge/Linux-GTK%204%20·%20libadwaita-4A86CF?logo=linux&logoColor=white"> <img alt="Flatpak: x86_64 · aarch64" src="https://img.shields.io/badge/Flatpak-x86__64%20·%20aarch64-4A90D9?logo=flatpak&logoColor=white"> <img alt="Rust" src="https://img.shields.io/badge/Rust-2024-B7410E?logo=rust&logoColor=white"> <img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"> | [github.com/hobbyworker/MINIKeyboardLinux](https://github.com/hobbyworker/MINIKeyboardLinux) |
| **MINIKeyboardWeb**<br><img alt="Chrome · Edge" src="https://img.shields.io/badge/Chrome%20·%20Edge-WebHID-4285F4?logo=googlechrome&logoColor=white"> <img alt="Windows · macOS · Linux" src="https://img.shields.io/badge/Windows%20·%20macOS%20·%20Linux-5E5CE6"> <img alt="TypeScript · Svelte 5" src="https://img.shields.io/badge/TypeScript-Svelte%205-3178C6?logo=typescript&logoColor=white"> <img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"> | [github.com/hobbyworker/MINIKeyboardWeb](https://github.com/hobbyworker/MINIKeyboardWeb) |

## Downloaden

Download het installatieprogramma voor je pc van de pagina [Releases](https://github.com/hobbyworker/MINIKeyboardWin/releases)
en voer het uit – `MINIKeyboard-<versie>-x64-Setup.exe` voor Intel en AMD, `-arm64-Setup.exe` voor ARM. Het installeert
de app in je gebruikersmap, zonder beheerdersrechten, met snelkoppelingen op het bureaublad en in het Startmenu. Het
installatieprogramma is niet ondertekend, dus de eerste keer toont Windows ‘Windows heeft uw pc beschermd’: kies
**Meer informatie** en daarna **Toch uitvoeren**.

De app werkt zichzelf bij. Hij zoekt bij het starten en eens per dag naar een nieuwe versie (**Instellingen ▸ App ▸
Controleer automatisch op updates**), en ook wanneer je ⋯ ▸ **Controleer op updates…** kiest. Is er een nieuwe
versie, kies dan **Bijwerken en opnieuw starten** in de balk boven in het venster. Je instellingen blijven behouden.
De bestanden `.nupkg` en `releases.*.json` op de pagina Releases zijn wat de app downloadt om zichzelf bij te werken;
die heb je niet nodig. Je verwijdert de app via Instellingen ▸ Apps ▸ Geïnstalleerde apps in Windows.

## Vereisten

- Windows 10 versie 2004 of nieuwer, of Windows 11, op x64 of ARM64
- Geen stuurprogramma en geen toestemming nodig: beide soorten worden als HID-apparaat geopend.
  - Naar de `1189:8890` wordt geschreven via de configuratie-interface (USB-interface 1), zoals de tool van de
    fabrikant dat doet. De app leest nooit mee wat je typt. De enige uitzondering is **Typen op toetsenbord**, zolang
    dat aanstaat.
  - Naar de andere wordt geschreven via hun eerste USB-interface, zoals de app van de fabrikant dat doet. Het
    toetsenbord blijft intussen gewoon typen.

## Bouwen

Je hebt de .NET 10 SDK (10.0.402 of nieuwer) nodig – Visual Studio is niet vereist. De app bouwt alleen op Windows;
de drie bibliotheken en de tests bouwen overal.

```powershell
copy Brand.props.example Brand.props                                 # eenmalig – vul daarna BrandName in
dotnet build src/MINIKeyboard/MINIKeyboard.csproj -p:Platform=x64    # op een ARM-pc: -p:Platform=ARM64
dotnet test --project tests/MINIKeyboard.Domain.Tests                # en Data.Tests, Presentation.Tests – er wordt geen toetsenbord aangeraakt
```

De app komt terecht in `src/MINIKeyboard/bin/<x64 of ARM64>/Debug/net10.0-windows10.0.26100.0/MINIKeyboard.exe`.

De naam, het pictogram en de links van de app staan niet in de repository – zet je eigen in `Brand.props`. Zonder
naam (`BrandName`) stopt alleen de app en vraagt hij om een naam; de bibliotheken en de tests bouwen gewoon. Het
pictogram, de copyrightregel en de links zijn optioneel – zonder pictogram krijgt de app het algemene pictogram van
Windows.

Een build is een van drie soorten (`-p:Distribution=…`). `Source`, de standaard, heeft geen eigen updates. `Direct`
wordt geïnstalleerd en bijgewerkt door [Velopack](https://velopack.io): `BrandUpdateUrl` geeft aan waar de nieuwe
versies staan – een GitHub-repository (de Releases daarvan), of een ander adres of een andere map met de feed van
Velopack. `Store` is de plek voor een Microsoft Store-build, die nog niet klaar is.

Met ⋯ ▸ **Simulator** probeer je de app uit zonder het toetsenbord in kwestie: kies een `1189:8890`, een indeling op
nieuwere firmware of een toetsenbord dat zijn type niet doorgeeft, en de app gedraagt zich alsof het is aangesloten –
met dezelfde commando's, zonder dat er iets naar USB gaat. Zolang er een gesimuleerd toetsenbord in gebruik is, meldt een oranje balk boven in
het venster dat, en met **Terug naar toetsenbord via USB** keer je terug. Debug-builds bieden elke soort aan (de
andere report-ID's van de `1189:8890`, oudere firmware), en `MINIKEYBOARD_SIMULATED_KEYBOARD` (bijvoorbeeld `8890-3`)
laat de app met een daarvan starten. ⋯ ▸ **Apparaatlogboek** (Ctrl+Alt+L) toont elk geschreven report en elk antwoord.

## Gebruik

1. Sluit het toetsenbord aan via USB. De app vindt het en vraagt een toetsenbord van de tweede soort naar zijn type;
   een toetsenbord dat antwoordt, wordt meteen uitgelezen.
2. Bij een toetsenbord dat zijn vorm niet doorgeeft, kies je de eerste keer de indeling – een van de indelingen uit
   de app van de fabrikant, of voor de `1189:8890` het aantal toetsen, toetsen per rij en draaiknoppen – en hoe het
   voor je ligt. De app onthoudt beide voor die USB-ID. Met **Vorm…** en **Roteer** (Ctrl+T) wijzig je ze later; een
   toetsenbord dat zijn vorm heeft doorgegeven, kun je alleen roteren.
3. Kies een laag en daarna op het toetsenbord de toets of de actie van de draaiknop. Sleep een toets of een actie van
   een draaiknop naar een andere om ze om te wisselen. Sleep vanaf een lege plek om er meerdere te selecteren en sleep
   er daarna een van om ze allemaal te verplaatsen.
4. Geef er een actie aan:
   - **Toetsen** – houd speciale toetsen ingedrukt (Ctrl, Alt, Shift, Win en die aan de rechterkant) en klik dan op
     toetsen; elke klik voegt een toetsaanslag toe. **Alleen speciale toetsen** maakt van de toets een speciale
     toets. **QWERTY** legt de toetsen neer zoals op een volledig toetsenbord, **ABC** in groepen; alleen toetsen die
     het toetsenbord ondersteunt, zijn aan te klikken.
   - **Typen op toetsenbord**, naast **QWERTY** en **ABC** – druk op de toetsen van je eigen toetsenbord in plaats van
     erop te klikken. Ingedrukte speciale toetsen gaan mee, en alleen speciale toetsen indrukken maakt er een speciale
     toets van. Zolang dit aanstaat, gaan toetscombinaties naar de toets en niet naar de app. Dat geldt ook voor Win,
     Alt+Tab en de andere die Windows voor zichzelf houdt, behalve Ctrl+Alt+Del en Win+L. Zolang er een schermlezer
     actief is, blijven ze bij Windows.
   - **Multimedia**, **Muis** – vervangen wat de toets eerst deed.
   - **LED** – de verlichting van de laag; op nieuwere firmware selecteer je een van de toetsen 1–16 om die een kleur
     te geven.
   - **Vertraging** – op firmware die wachttijden onthoudt.
5. **Bewaar** (Ctrl+S) schrijft wat er gewijzigd is. **Lees uit** (Ctrl+R) haalt op wat er op een toetsenbord staat,
   als dat toetsenbord kan worden uitgelezen.

In ⋯ ▸ **Instellingen** (Ctrl+,) kies je de taal van de interface (een van de 22, of die van Windows) en licht of
donker. De app van de pagina Releases heeft daar ook **App ▸ Controleer automatisch op updates**. **Over**, helemaal
onderaan, bevat de versie, de links en **Meegeleverde software** – de licenties van wat er met de app wordt
meegeleverd.

**Instellingen ▸ Toetsenborden** heeft opties voor elk toetsenbord dat je hebt aangesloten. Toetsenborden die
hetzelfde doorgeven, delen ze.

Onder **Instellingen ▸ Toetsenborden ▸ Firmwarefouten omzeilen** staat **Voorkom toetsherhaling na het wijzigen van de
verlichting**, standaard ingeschakeld. Nadat de verlichting is bewaard, herhaalt de firmware van de `1189:8890`
eindeloos het eerste teken van een toets – de software van de fabrikant doet hetzelfde – en daarom stuurt de app na de
verlichting nog een bewaaropdracht, zonder toets erin. Als dit is uitgeschakeld, stuurt de app alleen wat de software
van de fabrikant ook stuurt. Dat toetsenbord vergeet bovendien zijn verlichting wanneer je het loskoppelt.

Voor de `1189:8890` voegen **F13–F24** en **Meer multimediatoetsen** toetsen toe die de software van de fabrikant niet
biedt. Ze zijn getest op een toetsenbord met report-ID 3; daar staan ze meteen aan. Met report-ID 0 of 2 is F13–F24
niet getest en staat het eerst uit, en kunnen de andere multimediatoetsen niet worden toegevoegd.

Voor een toetsenbord dat zijn type doorgeeft, bepaalt **Communicatie** hoe de app ermee praat. **Automatisch** volgt
het doorgegeven type en probeert bij een nog niet getest type beide manieren; **Ouder** en **Standaard** leggen er een
vast. Worden toetsen niet goed uitgelezen of bewaard, probeer dan een andere. Je vindt dit ook in
**Toetsenbordinformatie** (ⓘ).

## Structuur

De regels zitten in drie bibliotheken waarvan de afhankelijkheden naar binnen wijzen – een laag die naar buiten reikt,
compileert niet.

```
src/
├── MINIKeyboard.Domain/        toetsenborden, acties, de bedieningselementen van elke indeling en wat elk toetsenbord kan bevatten; de poorten; use cases (alleen de basisklassenbibliotheek)
├── MINIKeyboard.Data/          de commando's van elk toetsenbord en de nummers van zijn bedieningselementen; het toetsenbord vinden en schrijven via HID (SetupAPI, hid.dll); gesimuleerde toetsenborden
├── MINIKeyboard.Presentation/  viewmodels en de waarden die de schermen tekenen – de geometrie van de indelingen, toets- en kleurtabellen (geen UI-framework)
├── MINIKeyboard.Views/         WinUI 3 – ziet alleen de presentatielaag; een vertaaltabel per taal (Translations/)
└── MINIKeyboard/               de composition root: het enige project dat ze allemaal ziet. Direct/ gaat alleen mee in de directe download (Velopack)
tests/                          xUnit – de bytes van elk commando, de indelingen, de bewerkingen, de editor
Brand.props.example             de naam, het pictogram, de links en de waarden van elke build – kopieer naar Brand.props en vul in
LICENSES/                       de licentie van het pictogram bovenaan (CC BY-SA 4.0)
```

Nul waarschuwingen is de norm. Waarschuwingen worden opgelost, niet uitgeschakeld.

## Beperkingen

- Schrijven is tot nu toe op Windows 11 getest op twee toetsenborden: een `1189:8890` met zes toetsen en een
  draaiknop, op zowel ARM64- als x64-pc's, en een `514C:8850` met twaalf toetsen en twee draaiknoppen, op nieuwere
  firmware, op ARM64. Op Windows 10 is het nog niet getest. Naar de andere toetsenborden wordt geschreven zoals de app
  van hun fabrikant dat doet – de commando's zijn byte voor byte die van de macOS-app, en tests leggen ze vast – maar
  op een echt toetsenbord is er nog geen getest.
- De `1189:8890` en toetsenborden die hun type niet doorgeven, kunnen hun instellingen niet melden, dus de app toont
  alleen wat erin is ingesteld.
- Er is steeds één toetsenbord geopend. Zijn er meerdere aangesloten, dan kies je met de knop naast de
  verbindingsstatus welk toetsenbord; de app opent het toetsenbord dat de vorige keer is gekozen, en anders het eerste
  dat hij vindt, waarbij een `1189:8890` voorgaat.
- Een toets kan de muis niet bewegen en ook niet slepen.

## Licentie

MIT – zie [LICENSE](../LICENSE). Het pictogram bovenaan: CC BY-SA 4.0 – zie [LICENSES/CC-BY-SA-4.0.txt](../LICENSES/CC-BY-SA-4.0.txt).

De app bevat ook onderdelen van Microsoft – de Windows App SDK en de Windows SDK for .NET – die niet onder MIT vallen,
maar onder de eigen voorwaarden van Microsoft. Die voorwaarden staan in de app onder Instellingen ▸ Over ▸
**Meegeleverde software**, en door de app te gebruiken aanvaard je ze voor die onderdelen.

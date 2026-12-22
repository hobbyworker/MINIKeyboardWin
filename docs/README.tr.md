<p align="center"><img src="../.github/icon.png" width="128" height="128" alt="Uygulama simgesi"></p>

<h1 align="center">Windows için makro klavye yapılandırma aracı</h1>

<p align="center">
  <img alt="Windows 10 (2004)+ · 11" src="https://img.shields.io/badge/Windows-10%20(2004)%2B%20·%2011-0078D4?logo=windows&logoColor=white">
  <img alt="x64 · ARM64" src="https://img.shields.io/badge/x64%20·%20ARM64-5E5CE6">
  <img alt=".NET 10 · WinUI 3" src="https://img.shields.io/badge/.NET%2010-WinUI%203-512BD4?logo=dotnet&logoColor=white">
  <a href="../LICENSE"><img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"></a>
</p>

<p align="center"><a href="https://mini-kb.hobbyworker.me/tr/">Web sitesi</a> · <a href="https://hobbyworker.me/tr/projects/minikeyboard/">Blog</a> · <a href="mailto:support@hobbyworker.me">İletişim</a></p>

<p align="center"><a href="../README.md">English</a> · <a href="README.ko.md">한국어</a> · <a href="README.ar.md">العربية</a> · <a href="README.de.md">Deutsch</a> · <a href="README.es.md">Español</a> · <a href="README.es-419.md">Español (Latinoamérica)</a> · <a href="README.fr.md">Français</a> · <a href="README.hi.md">हिन्दी</a> · <a href="README.id.md">Bahasa Indonesia</a> · <a href="README.it.md">Italiano</a> · <a href="README.ja.md">日本語</a> · <a href="README.nl.md">Nederlands</a> · <a href="README.pl.md">Polski</a> · <a href="README.pt-BR.md">Português (Brasil)</a> · <a href="README.pt-PT.md">Português (Portugal)</a> · <a href="README.ru.md">Русский</a> · <a href="README.sv.md">Svenska</a> · <a href="README.th.md">ไทย</a> · <b>Türkçe</b> · <a href="README.vi.md">Tiếng Việt</a> · <a href="README.zh-Hans.md">简体中文</a> · <a href="README.zh-Hant.md">繁體中文</a></p>

Küçük USB makro klavyelere tuş ayarlarını yazan bir Windows uygulamasıdır. Bu klavyeler, yalnızca tek bir döner düğmesi
olandan 21 tuşlu olana kadar çeşitli biçimlerde ve en fazla dört döner düğmeyle satılır. Her tuş ve döner düğme eylemi
(sola döndürme, basma, sağa döndürme) için 1–3 numaralı katmanlarda tuş vuruşları, bir medya tuşu ya da bir fare eylemi
atar; klavyenin aydınlatmasını da ayarlar. Aynı kurallarla yapılmış bir macOS uygulamasının Windows karşılığıdır ve aynı
komutları kullanır.

<p align="center"><img src="../.github/devices.png" width="560" alt="İki küçük USB makro klavye: altı tuş ve bir döner düğme, on iki tuş ve iki döner düğme"></p>

| Klavye | Düzen | Geri okuma | Gecikme | Aydınlatma | Denendi |
|---|---|---|---|---|---|
| `1189:8890` | sizin belirlediğiniz — tuşlar (en fazla 12), satır başına tuş, döner düğmeler (en fazla 2) | hayır | yok | üç mod | evet — 6 tuş ve bir döner düğme |
| üretici `1189` veya `514C`, ürün `8840` · `8842` · `8830`–`8833` · `8850` · `8851`, yeni firmware | klavyenin bildirdiğine göre — 26 düzen | bağlanınca | her tuş vuruşundan önce | bir mod ve 1–16 numaralı tuşların her biri için bir renk | evet — `514C:8850`, 12 tuş ve 2 döner düğme |
| aynıları, eski firmware | klavyenin bildirdiğine göre | bağlanınca | tuş başına bir | bir renk ve bir mod | hayır |
| aynıları, türünü bildirmeyenler | sizin seçtiğiniz — 26 düzen | hayır | yok | bir renk ve bir mod | hayır |

`1189:8890`, üreticinin “MINI KeyBoard” adlı Windows aracının desteklediği klavyedir; diğerleri ise üreticinin
“MINI_KEYBOARD” adlı çok platformlu uygulamasının aradığı klavyelerdir. Uygulama her iki aracın komutlarını kullanır.
İkinci türdeki klavyelerin çoğu kaç tuşu ve döner düğmesi olduğunu ve hangi firmware’i çalıştırdığını bildirir; uygulama
da düzeni üreticinin uygulamasının çizeceği şekilde çizer. Bunu bildirmeyen bir klavye için o düzenlerden sizin seçtiğiniz
kullanılır. Üreticinin uygulaması `1189:8890` klavyesini tanımaz, kendi aracı da bir şekil çizmez; bu yüzden gerçek şekli
bilinmez. Kaç tuşu ve döner düğmesi olduğunu ve bir satırda kaç tuş bulunduğunu uygulamaya siz söylersiniz, uygulama da
bunları düzgün bir dizilişle çizer.

Uygulama 22 dilde kullanılabilir: İngilizce, Korece, Japonca, Çince (Basitleştirilmiş ve Geleneksel), Almanca, İspanyolca
(İspanya ve Latin Amerika), Fransızca, İtalyanca, Felemenkçe, Portekizce (Brezilya ve Portekiz), Lehçe, Rusça, İsveççe,
Türkçe, Endonezce, Vietnamca, Tayca, Hintçe ve Arapça. Windows’un dilini (ya da Ayarlar’da seçtiğiniz dili) izler; diğer
dillerde İngilizce görünür.

Bu depodaki kaynak kod MIT lisanslıdır. Dağıtılan uygulamanın bazı parçaları, yani adı, simgesi ve bağlantıları, bu kaynak
kodda yer almaz. En üstteki simge tanıtım amacıyla gösterilir: MIT lisansıyla değil CC BY-SA 4.0 ile lisanslanmıştır
([`LICENSES/CC-BY-SA-4.0.txt`](../LICENSES/CC-BY-SA-4.0.txt)) ve bu depodan yapılan derlemelerde bulunmaz.

## macOS, Windows, Linux ve web

MINIKeyboard’un aynı kurallarla yapılmış dört sürümü vardır: aynı komutlar, aynı 22 dil. Üç uygulama aynı klavyeleri destekler; tarayıcıda çalışan web sürümü ise `1189:8890` dışında hepsini destekler.

| Depo | GitHub |
|---|---|
| **MINIKeyboardApple**<br><img alt="macOS 14+" src="https://img.shields.io/badge/macOS-14%2B-0A84FF?logo=apple&logoColor=white"> <img alt="Universal: Apple Silicon + Intel" src="https://img.shields.io/badge/Universal-Apple%20Silicon%20%2B%20Intel-5E5CE6"> <img alt="Swift 6" src="https://img.shields.io/badge/Swift-6-F05138?logo=swift&logoColor=white"> <img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"> | [github.com/hobbyworker/MINIKeyboardApple](https://github.com/hobbyworker/MINIKeyboardApple) |
| **MINIKeyboardWin**<br><img alt="Windows 10 (2004)+ · 11" src="https://img.shields.io/badge/Windows-10%20(2004)%2B%20·%2011-0078D4?logo=windows&logoColor=white"> <img alt="x64 · ARM64" src="https://img.shields.io/badge/x64%20·%20ARM64-5E5CE6"> <img alt=".NET 10 · WinUI 3" src="https://img.shields.io/badge/.NET%2010-WinUI%203-512BD4?logo=dotnet&logoColor=white"> <img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"> | [github.com/hobbyworker/MINIKeyboardWin](https://github.com/hobbyworker/MINIKeyboardWin) |
| **MINIKeyboardLinux**<br><img alt="Linux" src="https://img.shields.io/badge/Linux-GTK%204%20·%20libadwaita-4A86CF?logo=linux&logoColor=white"> <img alt="Flatpak: x86_64 · aarch64" src="https://img.shields.io/badge/Flatpak-x86__64%20·%20aarch64-4A90D9?logo=flatpak&logoColor=white"> <img alt="Rust" src="https://img.shields.io/badge/Rust-2024-B7410E?logo=rust&logoColor=white"> <img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"> | [github.com/hobbyworker/MINIKeyboardLinux](https://github.com/hobbyworker/MINIKeyboardLinux) |
| **MINIKeyboardWeb**<br><img alt="Chrome · Edge" src="https://img.shields.io/badge/Chrome%20·%20Edge-WebHID-4285F4?logo=googlechrome&logoColor=white"> <img alt="Windows · macOS · Linux" src="https://img.shields.io/badge/Windows%20·%20macOS%20·%20Linux-5E5CE6"> <img alt="TypeScript · Svelte 5" src="https://img.shields.io/badge/TypeScript-Svelte%205-3178C6?logo=typescript&logoColor=white"> <img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"> | [github.com/hobbyworker/MINIKeyboardWeb](https://github.com/hobbyworker/MINIKeyboardWeb) |

## İndirme

Bilgisayarınıza uygun yükleyiciyi [Releases](https://github.com/hobbyworker/MINIKeyboardWin/releases) sayfasından indirip
çalıştırın: Intel ve AMD için `MINIKeyboard-<sürüm>-x64-Setup.exe`, ARM için `-arm64-Setup.exe`. Uygulama yönetici hakları
gerekmeden kullanıcı klasörünüze yüklenir; masaüstünde ve Başlat menüsünde kısayolları oluşturulur. Yükleyici imzalı
olmadığından Windows ilk seferde “Windows kişisel bilgisayarınızı korudu” uyarısını gösterir: önce **Ek bilgi**
bağlantısını, ardından **Yine de çalıştır** düğmesini seçin.

Uygulama kendini günceller. Açılışta ve günde bir kez yeni sürüm arar
(**Ayarlar ▸ Uygulama ▸ Güncellemeleri otomatik olarak denetle**); ⋯ ▸ **Güncellemeleri Denetle…** seçildiğinde de arar.
Yeni sürüm varsa pencerenin üstündeki çubukta **Güncelleştir ve Yeniden Başlat** düğmesini seçin. Ayarlarınız korunur.
Releases sayfasındaki `.nupkg` ve `releases.*.json` dosyaları, uygulamanın güncellenirken indirdiği dosyalardır; bunlara
ihtiyacınız yoktur. Uygulamayı kaldırmak için Windows’un Ayarlar ▸ Uygulamalar ▸ Yüklü uygulamalar bölümünü kullanın.

## Gereksinimler

- x64 veya ARM64 üzerinde Windows 10 sürüm 2004 veya sonrası ya da Windows 11
- Sürücü de izin de gerekmez: her iki tür de HID aygıtı olarak açılır.
  - `1189:8890` klavyesine, üreticinin aracında olduğu gibi yapılandırma arabirimi (USB arabirimi 1) üzerinden yazılır.
    Uygulama yazdıklarınızı asla okumaz. Tek istisna, açık olduğu sürece **Klavyeyle Yaz** özelliğidir.
  - Diğerlerine, üreticinin uygulamasında olduğu gibi ilk USB arabirimleri üzerinden yazılır. Bu sırada klavye normal
    şekilde yazmaya devam eder.

## Derleme

.NET 10 SDK (10.0.402 veya sonrası) gerekir; Visual Studio gerekmez. Uygulama yalnızca Windows’ta derlenir; üç kütüphane ve
testler her yerde derlenir.

```powershell
copy Brand.props.example Brand.props                                 # bir kez — ardından BrandName değerini girin
dotnet build src/MINIKeyboard/MINIKeyboard.csproj -p:Platform=x64    # ARM bilgisayarda -p:Platform=ARM64
dotnet test --project tests/MINIKeyboard.Domain.Tests                # Data.Tests ve Presentation.Tests de — hiçbir klavyeye dokunulmaz
```

Derlenen uygulama `src/MINIKeyboard/bin/<x64 veya ARM64>/Debug/net10.0-windows10.0.26100.0/MINIKeyboard.exe` konumuna
çıkar.

Uygulamanın adı, simgesi ve bağlantıları depoda yer almaz; kendinizinkileri `Brand.props` dosyasına girin. Bir ad
(`BrandName`) olmadan yalnızca uygulamanın derlemesi durur ve bir ad ister; kütüphaneler ve testler olduğu gibi derlenir.
Simge, telif hakkı satırı ve bağlantılar isteğe bağlıdır; simge olmadan uygulama Windows’un genel simgesini alır.

Bir derleme üç türden biridir (`-p:Distribution=…`). Varsayılan olan `Source` derlemesinin kendine ait güncellemesi yoktur.
`Direct` derlemesi [Velopack](https://velopack.io) ile yüklenir ve güncellenir: `BrandUpdateUrl`, yeni sürümlerin nerede
olduğunu belirtir; bu bir GitHub deposu (onun Releases sayfası) ya da Velopack beslemesini barındıran başka herhangi bir
adres veya klasör olabilir. `Store`, Microsoft Store derlemesinin yeridir; henüz hazır değildir.

⋯ ▸ **Simülatör**, ilgili klavye elinizde olmadan uygulamayı denemenizi sağlar: bir `1189:8890`, yeni firmware’deki
düzenlerden birini ya da türünü bildirmeyen bir klavyeyi seçin; uygulama, klavye takılıymış gibi aynı komutlarla çalışır,
ama USB’ye hiçbir şey gitmez. Simülatör kullanılırken pencerenin üstündeki turuncu bir çubuk bunu belirtir;
**USB’ye Takılı Klavyeye Dön** ile geri dönülür. Debug derlemeleri her türü sunar (`1189:8890` klavyesinin diğer rapor
kimlikleri, eski firmware) ve `MINIKEYBOARD_SIMULATED_KEYBOARD` (örneğin `8890-3`) ile uygulama bunlardan biriyle başlar.
⋯ ▸ **Aygıt Günlüğü** (Ctrl+Alt+L), yazılan her raporu ve gelen her yanıtı gösterir.

## Kullanım

1. Klavyeyi USB ile bağlayın. Uygulama klavyeyi bulur ve ikinci türdeki bir klavyeye türünü sorar; yanıt veren klavye
   hemen okunur.
2. Şeklini bildirmeyen bir klavye için ilk seferde düzeni (üreticinin uygulamasındaki düzenlerden biri ya da `1189:8890`
   için tuş sayısı, satır başına tuş ve döner düğme sayısı) ve klavyenin önünüzde nasıl durduğunu seçmeniz istenir.
   Uygulama ikisini de o USB kimliği için hatırlar. Bunları daha sonra **Şekil…** ve **Döndür** (Ctrl+T) ile
   değiştirebilirsiniz; şeklini bildiren bir klavye yalnızca döndürülebilir.
3. Bir katman seçin, ardından klavye üzerinde tuşu ya da döner düğme eylemini seçin. Bir tuşu ya da döner düğme eylemini
   başka birinin üzerine sürükleyerek ikisinin yerini değiştirin. Birden fazlasını seçmek için boş bir yerden sürükleyin,
   ardından birini sürükleyerek hepsini taşıyın.
4. Ona bir eylem atayın:
   - **Tuşlar** — niteleme tuşlarını (Ctrl, Alt, Shift, Win ve sağdakileri) basılı tutun, ardından tuşlara tıklayın; her
     tıklama bir tuş vuruşu ekler. **Yalnızca Niteleme Tuşları**, tuşu bir niteleme tuşuna dönüştürür. **QWERTY**,
     tuşları tam boyutlu bir klavyedeki gibi, **ABC** ise gruplar hâlinde dizer; yalnızca klavyenin kabul ettiği tuşlara
     tıklanabilir.
   - **Klavyeyle Yaz**, **QWERTY** ve **ABC** yanında — tuşlara tıklamak yerine kendi klavyenizde basın. Basılı tuttuğunuz
     niteleme tuşları da eklenir; yalnızca niteleme tuşlarına basmak, tuşu bir niteleme tuşuna dönüştürür. Açıkken
     kısayollar uygulamaya değil, tuşa gider. Win, Alt+Tab ve Windows’un kendine ayırdığı diğer tuşlar da tuşa gider;
     Ctrl+Alt+Del ve Win+L hariç. Ekran okuyucu çalışırken bunlar Windows’ta kalır.
   - **Çoklu Ortam**, **Fare** — tuşun önceki işlevinin yerini alır.
   - **LED** — katmanın ışıkları; yeni firmware’de bir renk vermek için 1–16 numaralı tuşlardan birini seçin.
   - **Gecikme** — beklemeleri saklayan firmware’de.
5. **Kaydet** (Ctrl+S) değişenleri yazar. **Oku** (Ctrl+R), geri okunabilen bir klavyeden üzerindeki ayarları alır.

⋯ ▸ **Ayarlar** (Ctrl+,) arayüz dilini (22 dilden biri ya da Windows’un dili) ve açık ya da koyu görünümü seçmenizi
sağlar. Releases sayfasından indirilen uygulamada burada **Uygulama ▸ Güncellemeleri otomatik olarak denetle** seçeneği de
bulunur. En alttaki **Hakkında** bölümünde sürüm, bağlantılar ve **Birlikte Gelen Yazılımlar** (uygulamayla birlikte gelen
yazılımların lisansları) yer alır.

**Ayarlar ▸ Klavyeler** altında, bağladığınız her klavye için seçenekler vardır. Aynı bilgiyi bildiren klavyeler bunları
paylaşır.

**Ayarlar ▸ Klavyeler ▸ Firmware Hatası Önlemleri** altındaki **Aydınlatma değiştirildikten sonra tuş tekrarını önle**
seçeneği varsayılan olarak açıktır. `1189:8890` klavyesinin firmware’i, aydınlatma kaydedildikten sonra bir tuşun ilk tuş
vuruşunu durmadan tekrarlar (üreticinin yazılımında da aynısı olur); bu yüzden uygulama, aydınlatmadan sonra içinde hiç tuş
olmayan bir kaydetme komutu daha gönderir. Seçenek kapalıyken uygulama yalnızca üreticinin yazılımının gönderdiklerini
gönderir. Bu klavye ayrıca çıkarıldığında aydınlatma ayarını da unutur.

`1189:8890` için **F13–F24** ve **Diğer çoklu ortam tuşları**, üreticinin yazılımında olmayan tuşları ekler. Rapor Kimliği
3 olan bir klavyede denenmişlerdir ve orada baştan açıktırlar. Rapor Kimliği 0 ya da 2 olduğunda F13–F24 denenmemiştir ve
başlangıçta kapalıdır; diğer çoklu ortam tuşları ise eklenemez.

Türünü bildiren bir klavyede **İletişim**, uygulamanın onunla nasıl iletişim kuracağını belirler. **Otomatik**, bildirilen
türe uyar ve henüz denenmemiş bir türe iki yolla da sorar; **Eski** ve **Standart** bunlardan birini sabitler. Tuşlar doğru
okunmuyor ya da kaydedilmiyorsa başka bir seçeneği deneyin. Bu ayar **Klavye Bilgileri** (ⓘ) içinde de vardır.

## Yapı

Kurallar, bağımlılıkları içe doğru yönelen üç kütüphanede yer alır; dışa uzanan bir katman derlenmez.

```
src/
├── MINIKeyboard.Domain/        klavyeler, eylemler, her düzenin denetimleri ve her klavyenin neleri tutabildiği; portlar; kullanım senaryoları (yalnızca .NET temel sınıf kütüphanesi)
├── MINIKeyboard.Data/          her klavyenin komutları ve denetimlerinin numaraları; klavyeyi bulma ve HID üzerinden yazma (SetupAPI, hid.dll); simülatör klavyeleri
├── MINIKeyboard.Presentation/  görünüm modelleri ve ekranların çizdiği değerler — düzenlerin geometrisi, tuş ve renk tabloları (UI çerçevesi yok)
├── MINIKeyboard.Views/         WinUI 3 — yalnızca sunum katmanını görür; her dil için bir çeviri tablosu (Translations/)
└── MINIKeyboard/               bileşim kökü (composition root): hepsini gören tek proje. Direct/ yalnızca doğrudan indirilen sürüme girer (Velopack)
tests/                          xUnit — her komutun baytları, düzenler, düzenlemeler, düzenleyici
Brand.props.example             ad, simge, bağlantılar ve her derlemenin değerleri — Brand.props olarak kopyalayıp doldurun
LICENSES/                       en üstteki simgenin lisansı (CC BY-SA 4.0)
```

Sıfır uyarı esastır. Uyarılar kapatılmaz, düzeltilir.

## Sınırlamalar

- Yazma şimdiye kadar Windows 11’de iki klavyede denendi: altı tuşlu ve bir döner düğmeli bir `1189:8890` hem ARM64 hem
  x64 bilgisayarlarda, yeni firmware’li, on iki tuşlu ve iki döner düğmeli bir `514C:8850` ise ARM64’te. Henüz
  Windows 10’da denenmedi. Diğer klavyelere, üreticilerinin uygulaması nasıl yazıyorsa öyle yazılır (komutlar bayt bayt
  macOS uygulamasınınkilerle aynıdır ve testler bunları sabitler), ama henüz hiçbiri denenmedi.
- `1189:8890` ve türünü bildirmeyen klavyeler ayarlarını bildiremez; bu yüzden uygulama yalnızca kendisinde ayarlananları
  gösterir.
- Aynı anda tek bir klavye açıktır. Birden fazla klavye takılıysa bağlantı durumunun yanındaki düğmeyle hangisinin
  açılacağı seçilir; uygulama son seferde seçileni, o yoksa bulduğu ilk klavyeyi (önce `1189:8890`) açar.
- Bir tuşa fareyi hareket ettirme ya da sürükleme atanamaz.

## Lisans

MIT — [LICENSE](../LICENSE) dosyasına bakın. En üstteki simge: CC BY-SA 4.0 — [LICENSES/CC-BY-SA-4.0.txt](../LICENSES/CC-BY-SA-4.0.txt) dosyasına bakın.

Uygulama ayrıca Microsoft bileşenlerini (Windows App SDK ve Windows SDK for .NET) içerir; bunlar MIT ile değil,
Microsoft’un kendi koşullarıyla lisanslanmıştır. Bu koşullar uygulamada Ayarlar ▸ Hakkında ▸ **Birlikte Gelen Yazılımlar**
altında bulunur; uygulamayı kullanmak, bu bileşenler için söz konusu koşulları kabul etmek anlamına gelir.

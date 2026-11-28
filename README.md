# YMH219-NotepadApp — Not Defteri Uygulaması

Notları bilgisayarda kalıcı olarak saklayan bir Windows Forms not defteri uygulaması.
Notlar `System.Text.Json` ile **JSON dosyasına serileştirilerek** kaydedilir ve uygulama
açıldığında otomatik olarak geri yüklenir. Uygulama kapatılıp açılsa bile notlar korunur.

> YMH 219 — Nesne Tabanlı Programlama · Ek Uygulama Ödevi (File I/O + Serialization)

**Öğrenci:** Beray Akar — **Öğrenci No:** 250541019

## Kullanılan Teknolojiler

| Teknoloji | Kullanım |
|---|---|
| C# / .NET 10 (`net10.0-windows`) | Uygulama dili ve çalışma ortamı |
| Windows Forms | Arayüz (TextBox, RichTextBox, ListBox, ComboBox, Button, MenuStrip, StatusStrip) |
| `System.IO` | `File`, `Directory`, `Path`, `StreamReader`, `StreamWriter` |
| `System.Text.Json` | `JsonSerializer.Serialize / Deserialize` ile `List<Not>` kaydetme/yükleme |

Harici **NuGet paketi kullanılmamıştır**; her şey .NET'in kendi kütüphaneleriyle yapılmıştır.

## Kurulum ve Çalıştırma

**Gereksinimler:** Windows 10/11, [.NET 10 SDK](https://dotnet.microsoft.com/download) ve
(isteğe bağlı) Visual Studio 2026 ile ".NET masaüstü geliştirme" iş yükü.

**Visual Studio ile:**
1. Depoyu klonlayın: `git clone https://github.com/<kullanici-adi>/YMH219-NotepadApp.git`
2. `NotepadApp.sln` dosyasını Visual Studio ile açın.
3. **F5** ile derleyip çalıştırın.

**Komut satırı ile:**
```powershell
cd YMH219-NotepadApp
dotnet run --project NotepadApp
```

Notlar varsayılan olarak şu dosyada tutulur:
`%AppData%\YMH219-NotepadApp\notlar.json`
İsteğe bağlı olarak farklı bir dosya ile başlatılabilir:
`NotepadApp.exe "C:\yol\notlarim.json"`

## Temel Özellikler

- **Not ekleme, listeleme, düzenleme ve silme** (başlık + içerik + kategori)
- Her not için **oluşturma ve son düzenleme tarihi** tutulur ve ekranda gösterilir
- Notlar **JSON dosyasına serileştirilir**, açılışta **otomatik yüklenir**
- **Her işlemden sonra otomatik kaydetme** (ekle / güncelle / sil)
- Seçili notu **düz metin (.txt) olarak dışa aktarma** (`StreamWriter`, UTF-8)
- Başka bir JSON not dosyasını **açma** ve not dosyasını **farklı kaydetme**
- **Arama / filtreleme**: başlık, içerik veya kategoride anlık arama + kategoriye göre süzme
- **Kategori desteği** (daha önce kullanılan kategoriler listeden seçilebilir)
- **Zengin metin biçimlendirme**: Kalın (Ctrl+B), İtalik (Ctrl+I), Altı çizili (Ctrl+U) — RTF olarak saklanır
- Kaydedilmemiş değişiklik varsa başka nota geçerken / kapatırken **uyarı** verir (pencere başlığında `*`)
- Durum çubuğunda işlem geri bildirimi ve not sayısı

**Klavye kısayolları:** Ctrl+N yeni not · Ctrl+S kaydet · Ctrl+D sil · Ctrl+E .txt dışa aktar ·
Ctrl+O JSON aç · Ctrl+Shift+S farklı kaydet

### Hata yönetimi

| Durum | Davranış |
|---|---|
| Not dosyası yok (ilk çalıştırma) | Boş listeyle başlar, ilk kayıtta dosya ve klasör oluşturulur |
| Açılmak istenen dosya bulunamadı | Hata mesajı gösterilir, mevcut notlar korunur |
| JSON dosyası bozuk | Dosyanın `.bozuk-<tarih>.json` yedeği alınır, kullanıcı uyarılır, uygulama çökmez |
| Disk yazma/okuma hatası (`IOException`, `UnauthorizedAccessException`) | Kullanıcıya mesaj gösterilir |
| Başlık boş | Kaydedilmez, kullanıcı uyarılır (`Not` sınıfı da `ArgumentException` fırlatır) |
| Kayıt sırasında hata | Önce `.tmp` dosyasına yazılıp sonra taşındığı için eski dosya bozulmaz |

## Ekran Görüntüleri

**Ana ekran — not listesi ve düzenleyici**

![Ana ekran](screenshots/ana-ekran.png)

**Arama ile filtrelenmiş liste**

![Arama](screenshots/arama.png)

## Proje Yapısı

```
YMH219-NotepadApp/
├── NotepadApp.sln
├── NotepadApp/
│   ├── Models/Not.cs            # Not sınıfı (veri + doğrulama + arama + .txt biçimi)
│   ├── Services/NotDeposu.cs    # List<Not> yönetimi, JSON kaydet/yükle, .txt dışa aktarma
│   ├── AnaForm.cs               # Form olayları ve arayüz mantığı
│   ├── AnaForm.Designer.cs      # Form kontrolleri (tasarımcı kodu)
│   └── Program.cs               # Giriş noktası
├── screenshots/
└── README.md
```

**Tasarım:** Sorumluluklar ayrılmıştır — `Not` yalnızca veriyi ve kendi kurallarını,
`NotDeposu` koleksiyonu ve dosya işlemlerini, `AnaForm` ise yalnızca kullanıcı etkileşimini yönetir.
Form hiçbir zaman doğrudan dosyaya yazmaz.

## Bilinen Sınırlamalar / Geliştirme Fikirlerim

- Uygulama her açılışta varsayılan dosyayı yükler; "Aç" ile açılan son dosya hatırlanmaz.
- Tüm notlar tek bir JSON dosyasında tutulur; çok büyük not sayılarında her kayıtta dosyanın
  tamamı yeniden yazılır.
- Aynı not dosyası iki ayrı pencereden aynı anda düzenlenirse son kaydeden kazanır.
- Biçimlendirme yalnızca kalın/italik/altı çizili ile sınırlıdır; .txt dışa aktarmada biçim kaybolur.
- Olası geliştirmeler: etiket (çoklu) desteği, notları sabitleme, karanlık tema, son açılan dosyayı hatırlama.

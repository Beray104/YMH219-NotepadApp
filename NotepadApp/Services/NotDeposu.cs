using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using NotepadApp.Models;

namespace NotepadApp.Services
{
    public enum YuklemeDurumu
    {
        Basarili,
        DosyaBulunamadi,
        DosyaBozuk
    }

    /// <summary>Yükleme işleminin sonucunu forma bildirmek için kullanılır.</summary>
    public record YuklemeSonucu(YuklemeDurumu Durum, string Mesaj);

    /// <summary>
    /// Not koleksiyonunu (List&lt;Not&gt;) yönetir; notları JSON dosyasına
    /// serileştirerek kaydeder ve geri yükler. Form, dosya işlemlerini bilmez.
    /// </summary>
    public class NotDeposu
    {
        private readonly List<Not> _notlar = new();

        private static readonly JsonSerializerOptions JsonAyarlari = new()
        {
            WriteIndented = true,
            // Türkçe karakterler JSON dosyasında ş gibi değil, okunur biçimde yazılsın
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        /// <summary>Varsayılan kayıt yeri: %AppData%\YMH219-NotepadApp\notlar.json</summary>
        public static string VarsayilanDosyaYolu => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "YMH219-NotepadApp",
            "notlar.json");

        public string DosyaYolu { get; private set; }

        public IReadOnlyList<Not> Notlar => _notlar;

        public NotDeposu(string? dosyaYolu = null)
        {
            DosyaYolu = dosyaYolu ?? VarsayilanDosyaYolu;
        }

        public void Ekle(Not not)
        {
            ArgumentNullException.ThrowIfNull(not);
            _notlar.Add(not);
        }

        public bool Sil(Not not) => _notlar.Remove(not);

        /// <summary>Aranan metne ve kategoriye göre süzülmüş notları, en son düzenlenen üstte olacak şekilde döndürür.</summary>
        public List<Not> Filtrele(string aranan, string? kategori)
        {
            return _notlar
                .Where(n => n.Eslesir(aranan))
                .Where(n => string.IsNullOrEmpty(kategori)
                            || string.Equals(n.Kategori, kategori, StringComparison.CurrentCultureIgnoreCase))
                .OrderByDescending(n => n.DuzenlemeTarihi)
                .ToList();
        }

        public List<string> Kategoriler()
        {
            return _notlar
                .Select(n => n.Kategori)
                .Where(k => !string.IsNullOrWhiteSpace(k))
                .Distinct(StringComparer.CurrentCultureIgnoreCase)
                .OrderBy(k => k)
                .ToList();
        }

        /// <summary>
        /// Notları JSON dosyasından okur. Dosya yoksa veya bozuksa uygulama çökmez;
        /// durum bir <see cref="YuklemeSonucu"/> ile bildirilir.
        /// Disk erişim hataları (IOException, UnauthorizedAccessException) çağırana iletilir.
        /// </summary>
        public YuklemeSonucu Yukle(string? dosyaYolu = null)
        {
            string yol = dosyaYolu ?? DosyaYolu;

            if (!File.Exists(yol))
            {
                // Varsayılan dosya yoksa (ilk çalıştırma) boş liste ile devam edilir.
                if (dosyaYolu == null)
                    _notlar.Clear();
                return new YuklemeSonucu(YuklemeDurumu.DosyaBulunamadi, $"Not dosyası bulunamadı: {yol}");
            }

            string json;
            using (var okuyucu = new StreamReader(yol, Encoding.UTF8))
            {
                json = okuyucu.ReadToEnd();
            }

            List<Not>? okunan;
            try
            {
                okunan = string.IsNullOrWhiteSpace(json)
                    ? new List<Not>()
                    : JsonSerializer.Deserialize<List<Not>>(json, JsonAyarlari);
            }
            catch (JsonException)
            {
                // Kullanıcının seçtiği başka bir dosya bozuksa mevcut notlara dokunulmaz.
                if (dosyaYolu != null)
                    return new YuklemeSonucu(YuklemeDurumu.DosyaBozuk,
                        $"Seçilen dosya geçerli bir not dosyası değil (bozuk JSON):\n{yol}");

                // Bozuk dosyanın üzerine yazılıp veri kaybolmasın diye yedeği alınır.
                string yedek = Path.ChangeExtension(yol, $".bozuk-{DateTime.Now:yyyyMMdd-HHmmss}.json");
                File.Copy(yol, yedek, overwrite: true);

                DosyaYolu = yol;
                _notlar.Clear();
                return new YuklemeSonucu(YuklemeDurumu.DosyaBozuk,
                    $"Not dosyası okunamadı (bozuk JSON).\nDosyanın yedeği alındı:\n{yedek}\n\nBoş bir not listesiyle devam ediliyor.");
            }

            DosyaYolu = yol;
            _notlar.Clear();
            // Başlığı boş gibi geçersiz kayıtlar atlanır.
            _notlar.AddRange((okunan ?? new List<Not>()).Where(n => n != null && !string.IsNullOrWhiteSpace(n.Baslik)));

            return new YuklemeSonucu(YuklemeDurumu.Basarili, $"{_notlar.Count} not yüklendi.");
        }

        /// <summary>
        /// Tüm notları JSON olarak kaydeder. Önce geçici dosyaya yazılır, sonra asıl dosyanın
        /// yerine taşınır; böylece yazma sırasında hata olursa eski dosya bozulmaz.
        /// </summary>
        public void Kaydet(string? dosyaYolu = null)
        {
            string yol = dosyaYolu ?? DosyaYolu;
            string? klasor = Path.GetDirectoryName(yol);
            if (!string.IsNullOrEmpty(klasor))
                Directory.CreateDirectory(klasor);

            string json = JsonSerializer.Serialize(_notlar, JsonAyarlari);
            string geciciYol = yol + ".tmp";

            using (var yazici = new StreamWriter(geciciYol, false, new UTF8Encoding(false)))
            {
                yazici.Write(json);
            }

            File.Move(geciciYol, yol, overwrite: true);
            DosyaYolu = yol;
        }

        /// <summary>Tek bir notu düz metin (.txt) dosyası olarak dışa aktarır.</summary>
        public static void DuzMetinOlarakDisaAktar(Not not, string dosyaYolu)
        {
            ArgumentNullException.ThrowIfNull(not);
            // BOM'lu UTF-8: Türkçe karakterler eski editörlerde de doğru görünür.
            using var yazici = new StreamWriter(dosyaYolu, false, new UTF8Encoding(true));
            yazici.Write(not.DuzMetneDonustur());
        }
    }
}

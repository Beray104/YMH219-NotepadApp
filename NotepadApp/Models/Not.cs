namespace NotepadApp.Models
{
    /// <summary>
    /// Tek bir notu temsil eder. JSON'a serileştirilen veri sınıfıdır.
    /// </summary>
    public class Not
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Baslik { get; set; } = string.Empty;

        /// <summary>Notun düz metin içeriği (arama ve .txt dışa aktarma için).</summary>
        public string Icerik { get; set; } = string.Empty;

        /// <summary>RichTextBox biçimlendirmesini (kalın, italik...) korumak için RTF içeriği.</summary>
        public string? IcerikRtf { get; set; }

        public string Kategori { get; set; } = string.Empty;
        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
        public DateTime DuzenlemeTarihi { get; set; } = DateTime.Now;

        /// <summary>JSON serileştirici için parametresiz yapıcı.</summary>
        public Not() { }

        public Not(string baslik, string icerik, string? icerikRtf = null, string kategori = "")
        {
            BaslikKontrol(baslik);
            Baslik = baslik.Trim();
            Icerik = icerik;
            IcerikRtf = icerikRtf;
            Kategori = kategori.Trim();
            OlusturmaTarihi = DateTime.Now;
            DuzenlemeTarihi = OlusturmaTarihi;
        }

        /// <summary>Notun alanlarını değiştirir ve düzenleme tarihini günceller.</summary>
        public void Guncelle(string baslik, string icerik, string? icerikRtf, string kategori)
        {
            BaslikKontrol(baslik);
            Baslik = baslik.Trim();
            Icerik = icerik;
            IcerikRtf = icerikRtf;
            Kategori = kategori.Trim();
            DuzenlemeTarihi = DateTime.Now;
        }

        /// <summary>Başlık, içerik veya kategoride (büyük/küçük harf duyarsız) arama yapar.</summary>
        public bool Eslesir(string aranan)
        {
            if (string.IsNullOrWhiteSpace(aranan))
                return true;

            aranan = aranan.Trim();
            return Baslik.Contains(aranan, StringComparison.CurrentCultureIgnoreCase)
                || Icerik.Contains(aranan, StringComparison.CurrentCultureIgnoreCase)
                || Kategori.Contains(aranan, StringComparison.CurrentCultureIgnoreCase);
        }

        /// <summary>Notu .txt dosyasına yazılacak düz metin biçimine çevirir.</summary>
        public string DuzMetneDonustur()
        {
            return $"Başlık    : {Baslik}{Environment.NewLine}"
                 + $"Kategori  : {(string.IsNullOrEmpty(Kategori) ? "-" : Kategori)}{Environment.NewLine}"
                 + $"Oluşturma : {OlusturmaTarihi:dd.MM.yyyy HH:mm}{Environment.NewLine}"
                 + $"Düzenleme : {DuzenlemeTarihi:dd.MM.yyyy HH:mm}{Environment.NewLine}"
                 + new string('-', 40) + Environment.NewLine
                 + Icerik;
        }

        /// <summary>ListBox bu metni gösterir.</summary>
        public override string ToString()
        {
            string onEk = string.IsNullOrEmpty(Kategori) ? string.Empty : $"[{Kategori}] ";
            return $"{onEk}{Baslik}  ({DuzenlemeTarihi:dd.MM.yyyy HH:mm})";
        }

        private static void BaslikKontrol(string baslik)
        {
            if (string.IsNullOrWhiteSpace(baslik))
                throw new ArgumentException("Not başlığı boş olamaz.", nameof(baslik));
        }
    }
}

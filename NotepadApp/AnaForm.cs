using NotepadApp.Models;
using NotepadApp.Services;

namespace NotepadApp
{
    public partial class AnaForm : Form
    {
        private const string TumKategoriler = "(Tüm kategoriler)";

        private readonly NotDeposu _depo;

        /// <summary>Düzenleyicide açık olan not. null ise henüz kaydedilmemiş yeni bir not yazılıyordur.</summary>
        private Not? _seciliNot;

        /// <summary>Düzenleyicide kaydedilmemiş değişiklik var mı?</summary>
        private bool _degisiklikVar;

        /// <summary>Kontroller koddan doldurulurken olayların tetiklenmesini engeller.</summary>
        private bool _arayuzGuncelleniyor;

        public AnaForm() : this(null) { }

        public AnaForm(string? dosyaYolu)
        {
            InitializeComponent();
            _depo = new NotDeposu(dosyaYolu);
        }

        // ------------------------------------------------------------------
        // Form olayları
        // ------------------------------------------------------------------

        private void AnaForm_Load(object? sender, EventArgs e)
        {
            DepoyuYukle(null);
        }

        private void AnaForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (!DegisiklikleriSor())
                e.Cancel = true;
        }

        // ------------------------------------------------------------------
        // Not işlemleri: Yeni / Kaydet / Sil / Dışa aktar
        // ------------------------------------------------------------------

        private void YeniNot_Click(object? sender, EventArgs e)
        {
            if (!DegisiklikleriSor())
                return;

            _seciliNot = null;
            ListeyiYenile(null);
            EditoruDoldur(null);
            baslikTextBox.Focus();
            DurumYaz("Yeni not oluşturuluyor.");
        }

        private void Kaydet_Click(object? sender, EventArgs e)
        {
            NotuKaydet();
        }

        private void Sil_Click(object? sender, EventArgs e)
        {
            if (_seciliNot == null)
            {
                MessageBox.Show("Silmek için listeden bir not seçin.", "Not Seçilmedi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var cevap = MessageBox.Show($"\"{_seciliNot.Baslik}\" notu kalıcı olarak silinsin mi?",
                "Notu Sil", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (cevap != DialogResult.Yes)
                return;

            string silinenBaslik = _seciliNot.Baslik;
            _depo.Sil(_seciliNot);
            _seciliNot = null;

            if (DepoyuDiskeYaz())
                DurumYaz($"\"{silinenBaslik}\" silindi.");

            KategorileriYenile();
            ListeyiYenile(null);
            EditoruDoldur(null);
        }

        private void DisaAktar_Click(object? sender, EventArgs e)
        {
            if (_seciliNot == null && !_degisiklikVar)
            {
                MessageBox.Show("Dışa aktarmak için bir not seçin veya yazın.", "Not Seçilmedi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Dışa aktarılan metin kayıtlı hâliyle aynı olsun diye önce kaydedilir.
            if (_degisiklikVar && !NotuKaydet())
                return;

            Not not = _seciliNot!;
            using var dialog = new SaveFileDialog
            {
                Title = "Notu düz metin olarak dışa aktar",
                Filter = "Metin dosyası (*.txt)|*.txt|Tüm dosyalar (*.*)|*.*",
                FileName = GecerliDosyaAdi(not.Baslik) + ".txt",
                DefaultExt = "txt",
                AddExtension = true
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                NotDeposu.DuzMetinOlarakDisaAktar(not, dialog.FileName);
                DurumYaz($"Not dışa aktarıldı: {dialog.FileName}");
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show($"Dosya yazılamadı:\n{ex.Message}", "Dışa Aktarma Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ------------------------------------------------------------------
        // JSON dosyası: Aç / Farklı kaydet
        // ------------------------------------------------------------------

        private void Yukle_Click(object? sender, EventArgs e)
        {
            if (!DegisiklikleriSor())
                return;

            using var dialog = new OpenFileDialog
            {
                Title = "Not dosyası aç",
                Filter = "JSON not dosyası (*.json)|*.json|Tüm dosyalar (*.*)|*.*",
                CheckFileExists = false // dosya yoksa kendi hata mesajımızı gösteriyoruz
            };

            if (dialog.ShowDialog(this) == DialogResult.OK)
                DepoyuYukle(dialog.FileName);
        }

        private void FarkliKaydet_Click(object? sender, EventArgs e)
        {
            if (_degisiklikVar && !NotuKaydet())
                return;

            using var dialog = new SaveFileDialog
            {
                Title = "Not dosyasını farklı kaydet",
                Filter = "JSON not dosyası (*.json)|*.json",
                FileName = Path.GetFileName(_depo.DosyaYolu),
                DefaultExt = "json",
                AddExtension = true
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                _depo.Kaydet(dialog.FileName);
                DurumYaz($"{_depo.Notlar.Count} not kaydedildi: {dialog.FileName}");
                BasligiGuncelle();
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show($"Dosya kaydedilemedi:\n{ex.Message}", "Kaydetme Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Cikis_Click(object? sender, EventArgs e) => Close();

        // ------------------------------------------------------------------
        // Biçimlendirme (RichTextBox)
        // ------------------------------------------------------------------

        private void Kalin_Click(object? sender, EventArgs e) => StilDegistir(FontStyle.Bold);
        private void Italik_Click(object? sender, EventArgs e) => StilDegistir(FontStyle.Italic);
        private void AltiCizili_Click(object? sender, EventArgs e) => StilDegistir(FontStyle.Underline);

        private void StilDegistir(FontStyle stil)
        {
            // Seçimde birden fazla yazı tipi varsa SelectionFont null döner.
            Font mevcut = icerikRichTextBox.SelectionFont ?? icerikRichTextBox.Font;
            icerikRichTextBox.SelectionFont = new Font(mevcut, mevcut.Style ^ stil);
            icerikRichTextBox.Focus();

            _degisiklikVar = true;
            BasligiGuncelle();
        }

        private void Hakkinda_Click(object? sender, EventArgs e)
        {
            MessageBox.Show(
                "Not Defteri — YMH 219 Nesne Tabanlı Programlama\n\n" +
                "Notlar JSON biçiminde şu dosyada saklanır:\n" + _depo.DosyaYolu,
                "Hakkında", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ------------------------------------------------------------------
        // Liste, arama ve düzenleyici olayları
        // ------------------------------------------------------------------

        private void NotlarListBox_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_arayuzGuncelleniyor)
                return;

            var yeniSecim = notlarListBox.SelectedItem as Not;
            if (yeniSecim == null || yeniSecim == _seciliNot)
                return;

            if (!DegisiklikleriSor())
            {
                // Kullanıcı vazgeçti: eski seçime geri dön.
                ListeyiYenile(_seciliNot);
                return;
            }

            _seciliNot = yeniSecim;
            // Kaydetme sırasında liste yenilenmiş olabilir; seçimi tekrar kullanıcının tıkladığı nota getir.
            if (notlarListBox.SelectedItem != yeniSecim)
                ListeyiYenile(yeniSecim);
            EditoruDoldur(yeniSecim);
        }

        private void Filtre_Degisti(object? sender, EventArgs e)
        {
            if (_arayuzGuncelleniyor)
                return;
            ListeyiYenile(_seciliNot);
        }

        private void Editor_Degisti(object? sender, EventArgs e)
        {
            if (_arayuzGuncelleniyor)
                return;
            _degisiklikVar = true;
            BasligiGuncelle();
        }

        // ------------------------------------------------------------------
        // Yardımcı metotlar
        // ------------------------------------------------------------------

        /// <summary>Düzenleyicideki notu kaydeder (yeni ise ekler) ve JSON dosyasına yazar.</summary>
        private bool NotuKaydet()
        {
            string baslik = baslikTextBox.Text.Trim();
            if (baslik.Length == 0)
            {
                MessageBox.Show("Lütfen not için bir başlık girin.", "Başlık Gerekli",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                baslikTextBox.Focus();
                return false;
            }

            string icerik = icerikRichTextBox.Text;
            string rtf = icerikRichTextBox.Rtf ?? string.Empty;
            string kategori = kategoriComboBox.Text.Trim();
            bool yeniNot = _seciliNot == null;

            if (yeniNot)
            {
                _seciliNot = new Not(baslik, icerik, rtf, kategori);
                _depo.Ekle(_seciliNot);
            }
            else
            {
                _seciliNot!.Guncelle(baslik, icerik, rtf, kategori);
            }

            // Her işlemden sonra otomatik kaydetme
            bool diskeYazildi = DepoyuDiskeYaz();

            _degisiklikVar = false;
            KategorileriYenile();
            ListeyiYenile(_seciliNot);
            EditoruDoldur(_seciliNot);

            if (diskeYazildi)
                DurumYaz(yeniNot ? $"\"{baslik}\" eklendi ve kaydedildi." : $"\"{baslik}\" güncellendi ve kaydedildi.");

            return true;
        }

        /// <summary>Kaydedilmemiş değişiklik varsa kullanıcıya sorar. İşleme devam edilebilecekse true döner.</summary>
        private bool DegisiklikleriSor()
        {
            if (!_degisiklikVar)
                return true;

            var cevap = MessageBox.Show("Bu notta kaydedilmemiş değişiklikler var. Kaydedilsin mi?",
                "Kaydedilmemiş Değişiklikler", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

            switch (cevap)
            {
                case DialogResult.Yes:
                    return NotuKaydet();
                case DialogResult.No:
                    _degisiklikVar = false;
                    return true;
                default:
                    return false;
            }
        }

        private void DepoyuYukle(string? dosyaYolu)
        {
            YuklemeSonucu sonuc;
            try
            {
                sonuc = _depo.Yukle(dosyaYolu);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show($"Not dosyası okunamadı:\n{ex.Message}", "Yükleme Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            switch (sonuc.Durum)
            {
                case YuklemeDurumu.Basarili:
                    DurumYaz(sonuc.Mesaj);
                    break;

                case YuklemeDurumu.DosyaBulunamadi when dosyaYolu == null:
                    // İlk çalıştırma: henüz not dosyası yok, bu bir hata değil.
                    DurumYaz("Kayıtlı not bulunamadı. İlk notunuz kaydedildiğinde dosya oluşturulacak.");
                    break;

                case YuklemeDurumu.DosyaBulunamadi:
                    MessageBox.Show(sonuc.Mesaj, "Dosya Bulunamadı", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;

                case YuklemeDurumu.DosyaBozuk:
                    MessageBox.Show(sonuc.Mesaj, "Bozuk Not Dosyası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    if (dosyaYolu != null)
                        return; // seçilen dosya bozuk, mevcut notlar değişmedi
                    DurumYaz("Bozuk dosya yedeklendi, boş liste ile başlandı.");
                    break;
            }

            _seciliNot = null;
            _degisiklikVar = false;
            KategorileriYenile();
            ListeyiYenile(null);
            EditoruDoldur(null);
        }

        private bool DepoyuDiskeYaz()
        {
            try
            {
                _depo.Kaydet();
                return true;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show($"Notlar dosyaya kaydedilemedi:\n{ex.Message}\n\nNotlarınız yalnızca bellekte duruyor.",
                    "Kaydetme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DurumYaz("UYARI: Son değişiklikler diske yazılamadı!");
                return false;
            }
        }

        /// <summary>Arama ve kategori filtresine göre listeyi yeniden doldurur.</summary>
        private void ListeyiYenile(Not? secilecek)
        {
            _arayuzGuncelleniyor = true;
            try
            {
                string? kategori = kategoriFiltreComboBox.SelectedItem as string;
                if (kategori == TumKategoriler)
                    kategori = null;

                var gosterilecek = _depo.Filtrele(aramaTextBox.Text, kategori);

                notlarListBox.BeginUpdate();
                notlarListBox.Items.Clear();
                foreach (var not in gosterilecek)
                    notlarListBox.Items.Add(not);
                notlarListBox.SelectedItem = secilecek != null && gosterilecek.Contains(secilecek) ? secilecek : null;
                notlarListBox.EndUpdate();

                bool filtreli = gosterilecek.Count != _depo.Notlar.Count;
                notSayisiLabel.Text = filtreli
                    ? $"{gosterilecek.Count} / {_depo.Notlar.Count} not gösteriliyor"
                    : $"Toplam {_depo.Notlar.Count} not";
            }
            finally
            {
                _arayuzGuncelleniyor = false;
            }
        }

        private void KategorileriYenile()
        {
            _arayuzGuncelleniyor = true;
            try
            {
                var kategoriler = _depo.Kategoriler();

                string? seciliFiltre = kategoriFiltreComboBox.SelectedItem as string;
                kategoriFiltreComboBox.Items.Clear();
                kategoriFiltreComboBox.Items.Add(TumKategoriler);
                foreach (var k in kategoriler)
                    kategoriFiltreComboBox.Items.Add(k);
                int indeks = seciliFiltre == null ? 0 : kategoriFiltreComboBox.Items.IndexOf(seciliFiltre);
                kategoriFiltreComboBox.SelectedIndex = indeks < 0 ? 0 : indeks;

                string yazilanKategori = kategoriComboBox.Text;
                kategoriComboBox.Items.Clear();
                foreach (var k in kategoriler)
                    kategoriComboBox.Items.Add(k);
                kategoriComboBox.Text = yazilanKategori;
            }
            finally
            {
                _arayuzGuncelleniyor = false;
            }
        }

        /// <summary>Notun bilgilerini düzenleyici alanlarına yazar. null verilirse alanları boşaltır.</summary>
        private void EditoruDoldur(Not? not)
        {
            _arayuzGuncelleniyor = true;
            try
            {
                if (not == null)
                {
                    baslikTextBox.Clear();
                    kategoriComboBox.Text = string.Empty;
                    icerikRichTextBox.Clear();
                    tarihLabel.Text = "Yeni not — henüz kaydedilmedi";
                }
                else
                {
                    baslikTextBox.Text = not.Baslik;
                    kategoriComboBox.Text = not.Kategori;
                    IcerigiYaz(not);
                    tarihLabel.Text = $"Oluşturma: {not.OlusturmaTarihi:dd.MM.yyyy HH:mm}     •     " +
                                      $"Son düzenleme: {not.DuzenlemeTarihi:dd.MM.yyyy HH:mm}";
                }
            }
            finally
            {
                _arayuzGuncelleniyor = false;
            }

            _degisiklikVar = false;
            bool notSecili = not != null;
            silButton.Enabled = silMenu.Enabled = notSecili;
            BasligiGuncelle();
        }

        private void IcerigiYaz(Not not)
        {
            if (!string.IsNullOrEmpty(not.IcerikRtf))
            {
                try
                {
                    icerikRichTextBox.Rtf = not.IcerikRtf;
                    return;
                }
                catch (ArgumentException)
                {
                    // RTF verisi bozuksa biçimsiz düz metne geri dönülür.
                }
            }
            icerikRichTextBox.Text = not.Icerik;
        }

        private void BasligiGuncelle()
        {
            string dosya = Path.GetFileName(_depo.DosyaYolu);
            Text = $"Not Defteri — {dosya}{(_degisiklikVar ? " *" : string.Empty)}";
        }

        private void DurumYaz(string mesaj)
        {
            durumLabel.Text = $"[{DateTime.Now:HH:mm:ss}] {mesaj}";
        }

        private static string GecerliDosyaAdi(string ad)
        {
            foreach (char c in Path.GetInvalidFileNameChars())
                ad = ad.Replace(c, '_');
            return string.IsNullOrWhiteSpace(ad) ? "not" : ad;
        }
    }
}

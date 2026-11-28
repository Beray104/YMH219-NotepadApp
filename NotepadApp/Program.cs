namespace NotepadApp;

static class Program
{
    /// <summary>
    ///  Uygulamanın giriş noktası.
    /// </summary>
    [STAThread]
    static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        // İsteğe bağlı: NotepadApp.exe "C:\yol\notlar.json" ile farklı bir not dosyası açılabilir.
        string? dosyaYolu = args.Length > 0 ? args[0] : null;
        Application.Run(new AnaForm(dosyaYolu));
    }
}

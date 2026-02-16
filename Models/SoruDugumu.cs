namespace KarakterAnalizSistemi.Models
{
    public class SoruDugumu
    {
        public string Metin { get; set; }        // Soru veya Sonuç metni
        public string SecenekA { get; set; }     // Buton A yazısı
        public string SecenekB { get; set; }     // Buton B yazısı
        public SoruDugumu SolCocuk { get; set; } // A'ya basınca gidilecek dal
        public SoruDugumu SagCocuk { get; set; } // B'ye basınca gidilecek dal
        public bool SonucMu { get; set; }        // Eğer true ise oyun biter, karakter açıklanır
    }
}
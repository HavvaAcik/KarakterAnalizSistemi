using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace KarakterAnalizSistemi
{
    public partial class Form1 : Form
    {
        Label lblSoru;
        Label lblKalan;
        Button btnA;
        Button btnB;
        Button btnRestart;

        SoruDugumu suankiDugum;
        Dictionary<KarakterTipi, int> puanlar;

        int toplamSoru;
        int cevaplananSoru;

        public Form1()
        {
            InitializeComponent();
            KurulumYap();
            AgaciKur();
            Goster();
        }

        private void KurulumYap()
        {
            this.Text = "Karakter Analiz Testi";
            this.Size = new Size(600, 480);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.LavenderBlush;

            lblSoru = new Label
            {
                Size = new Size(500, 120),
                Location = new Point(50, 40),
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.DeepPink
            };

            lblKalan = new Label
            {
                Size = new Size(200, 30),
                Location = new Point(380, 10),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleRight,
                ForeColor = Color.DarkMagenta
            };

            btnA = new Button
            {
                Size = new Size(220, 80),
                Location = new Point(50, 200),
                BackColor = Color.HotPink,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };
            btnA.Click += BtnA_Click;

            btnB = new Button
            {
                Size = new Size(220, 80),
                Location = new Point(310, 200),
                BackColor = Color.HotPink,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };
            btnB.Click += BtnB_Click;

            btnRestart = new Button
            {
                Text = "Yeniden Dene",
                Size = new Size(150, 50),
                Location = new Point(220, 330),
                BackColor = Color.MediumVioletRed,
                ForeColor = Color.White,
                Visible = false
            };
            btnRestart.Click += (s, e) =>
            {
                AgaciKur();
                Goster();
            };

            this.Controls.Add(lblSoru);
            this.Controls.Add(lblKalan);
            this.Controls.Add(btnA);
            this.Controls.Add(btnB);
            this.Controls.Add(btnRestart);
        }

        private void AgaciKur()
        {
            puanlar = new Dictionary<KarakterTipi, int>
            {
                { KarakterTipi.KafasiAyrı, 0 },
                { KarakterTipi.SessizGozlemci, 0 },
                { KarakterTipi.Organizator, 0 },
                { KarakterTipi.Nostaljik, 0 }
            };

            toplamSoru = 9;
            cevaplananSoru = 0;

            var sonuc = new SoruDugumu { SonucMu = true };

            // SEVİYE 3
            var s8 = new SoruDugumu
            {
                Metin = "Bir plan son anda bozuldu.",
                SecenekA = "Sorun değil",
                SecenekB = "Canım sıkılır",
                A_Puan = KarakterTipi.KafasiAyrı,
                B_Puan = KarakterTipi.Organizator,
                SolCocuk = sonuc,
                SagCocuk = sonuc
            };

            var s9 = new SoruDugumu
            {
                Metin = "Gece dışarı çıkmak mı?",
                SecenekA = "Evde kalmak",
                SecenekB = "Bir yere gitmek",
                A_Puan = KarakterTipi.Nostaljik,
                B_Puan = KarakterTipi.KafasiAyrı,
                SolCocuk = sonuc,
                SagCocuk = sonuc
            };

            // SEVİYE 2
            var s4 = new SoruDugumu
            {
                Metin = "Bir yere geç kaldın.",
                SecenekA = "Umursamam",
                SecenekB = "Stres olurum",
                A_Puan = KarakterTipi.KafasiAyrı,
                B_Puan = KarakterTipi.Organizator,
                SolCocuk = s8,
                SagCocuk = s9
            };

            var s5 = new SoruDugumu
            {
                Metin = "Eski mesajları okur musun?",
                SecenekA = "Evet",
                SecenekB = "Hayır",
                A_Puan = KarakterTipi.Nostaljik,
                B_Puan = KarakterTipi.SessizGozlemci,
                SolCocuk = s8,
                SagCocuk = s9
            };

            var s6 = new SoruDugumu
            {
                Metin = "Grup işinde sen?",
                SecenekA = "Yöneten",
                SecenekB = "Takip eden",
                A_Puan = KarakterTipi.Organizator,
                B_Puan = KarakterTipi.SessizGozlemci,
                SolCocuk = s8,
                SagCocuk = s9
            };

            var s7 = new SoruDugumu
            {
                Metin = "Kalabalık ortam?",
                SecenekA = "Sessiz kalırım",
                SecenekB = "Konuşurum",
                A_Puan = KarakterTipi.SessizGozlemci,
                B_Puan = KarakterTipi.KafasiAyrı,
                SolCocuk = s8,
                SagCocuk = s9
            };

            // SEVİYE 1
            var s2 = new SoruDugumu
            {
                Metin = "Plansız bir gün?",
                SecenekA = "Harika",
                SecenekB = "Zor",
                A_Puan = KarakterTipi.KafasiAyrı,
                B_Puan = KarakterTipi.Organizator,
                SolCocuk = s4,
                SagCocuk = s5
            };

            var s3 = new SoruDugumu
            {
                Metin = "Arkadaş ortamında?",
                SecenekA = "Yönlendirenim",
                SecenekB = "Dinleyenim",
                A_Puan = KarakterTipi.Organizator,
                B_Puan = KarakterTipi.SessizGozlemci,
                SolCocuk = s6,
                SagCocuk = s7
            };

            suankiDugum = new SoruDugumu
            {
                Metin = "Bugün nasıl bir gün istiyorsun?",
                SecenekA = "Akışında",
                SecenekB = "Planlı",
                A_Puan = KarakterTipi.KafasiAyrı,
                B_Puan = KarakterTipi.Organizator,
                SolCocuk = s2,
                SagCocuk = s3
            };
        }

        private void BtnA_Click(object sender, EventArgs e)
        {
            if (!suankiDugum.SonucMu)
            {
                puanlar[suankiDugum.A_Puan]++;
                cevaplananSoru++;
                suankiDugum = suankiDugum.SolCocuk;
                Goster();
            }
        }

        private void BtnB_Click(object sender, EventArgs e)
        {
            if (!suankiDugum.SonucMu)
            {
                puanlar[suankiDugum.B_Puan]++;
                cevaplananSoru++;
                suankiDugum = suankiDugum.SagCocuk;
                Goster();
            }
        }

        private void Goster()
        {
            if (suankiDugum.SonucMu)
            {
                var sonuc = puanlar.OrderByDescending(x => x.Value).First().Key;
                lblSoru.Text = SonucMetniGetir(sonuc);
                lblKalan.Text = "";
                btnA.Visible = btnB.Visible = false;
                btnRestart.Visible = true;
                this.BackColor = Color.HotPink;
                lblSoru.ForeColor = Color.White;
            }
            else
            {
                lblSoru.Text = suankiDugum.Metin;
                lblKalan.Text = $"Kalan Soru: {toplamSoru - cevaplananSoru}";
                btnA.Text = suankiDugum.SecenekA;
                btnB.Text = suankiDugum.SecenekB;
                btnA.Visible = btnB.Visible = true;
                btnRestart.Visible = false;
                this.BackColor = Color.LavenderBlush;
                lblSoru.ForeColor = Color.DeepPink;
            }
        }

        private string SonucMetniGetir(KarakterTipi tip)
        {
            switch (tip)
            {
                case KarakterTipi.KafasiAyrı:
                    return "Sonuç: KAFASI AYRI TAKILAN\n\nHayat akıyor, sen bakıyorsun.";
                case KarakterTipi.SessizGozlemci:
                    return "Sonuç: SESSİZ GÖZLEMCİ\n\nAz konuşur, çok fark edersin.";
                case KarakterTipi.Organizator:
                    return "Sonuç: DOĞUŞTAN ORGANİZATÖR\n\nPlan ve kontrol sende.";
                case KarakterTipi.Nostaljik:
                    return "Sonuç: NOSTALJİ BAĞIMLISI\n\nGeçmiş senin için değerli.";
                default:
                    return "";
            }
        }
    }

    public class SoruDugumu
    {
        public string Metin { get; set; }
        public string SecenekA { get; set; }
        public string SecenekB { get; set; }

        public SoruDugumu SolCocuk { get; set; }
        public SoruDugumu SagCocuk { get; set; }

        public bool SonucMu { get; set; }

        public KarakterTipi A_Puan { get; set; }
        public KarakterTipi B_Puan { get; set; }
    }

    public enum KarakterTipi
    {
        KafasiAyrı,
        SessizGozlemci,
        Organizator,
        Nostaljik
    }
}

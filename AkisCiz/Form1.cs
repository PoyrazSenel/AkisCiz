using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace AkisCiz
{
    public partial class Form1 : Form
    {
        private void SekilEkle(SekilTuru tur, string metin, int x, int y)
        {
            Sekil yeniSekil = new Sekil();

            yeniSekil.Id = siradakiId++;
            yeniSekil.Tur = tur;
            yeniSekil.Metin = metin;
            yeniSekil.X = x;
            yeniSekil.Y = y;
            yeniSekil.Genislik = VarsayilanGenislik;
            yeniSekil.Yukseklik = VarsayilanYukseklik;

            sekiller.Add(yeniSekil);
            canvas.Invalidate();
        }

        private string VarsayilanMetinGetir(SekilTuru tur)
        {
            switch (tur)
            {
                case SekilTuru.Baslangic:
                    return "Başlangıç";

                case SekilTuru.Bitis:
                    return "Bitiş";

                case SekilTuru.Islem:
                    return "İşlem";

                case SekilTuru.Karar:
                    return "Karar";

                case SekilTuru.GirdiCikti:
                    return "Girdi / Çıktı";

                default:
                    return "";
            }
        }

        private GraphicsPath SekilYoluOlustur(Sekil sekil)
        {
            GraphicsPath yol = new GraphicsPath();

            Rectangle alan = new Rectangle(
                sekil.X, sekil.Y,
                sekil.Genislik, sekil.Yukseklik);

            switch (sekil.Tur)
            {
                case SekilTuru.Baslangic:
                case SekilTuru.Bitis:
                    yol.AddEllipse(alan);
                    break;

                case SekilTuru.Islem:
                    yol.AddRectangle(alan);
                    break;

                case SekilTuru.Karar:

                    Point[] kararNoktalari =
                    {
                        new Point(alan.X + alan.Width / 2, alan.Y),
                        new Point(alan.Right, alan.Y + alan.Height / 2),
                        new Point(alan.X + alan.Width / 2, alan.Bottom),
                        new Point(alan.X, alan.Y + alan.Height / 2)
                    };

                    yol.AddPolygon(kararNoktalari);
                    break;

                case SekilTuru.GirdiCikti:

                    int egim = alan.Width / 6;

                    Point[] girdiCiktiNoktalari =
                    {
                        new Point(alan.X + egim, alan.Y),
                        new Point(alan.Right, alan.Y),
                        new Point(alan.Right - egim, alan.Bottom),
                        new Point(alan.X, alan.Bottom)
                    };

                    yol.AddPolygon(girdiCiktiNoktalari);
                    break;
            }

            return yol;
        }

        private void BaglantiModuAyarla(bool aktif)
        {
            baglantiModu = aktif;
            baglantiKaynagi = null;

            baglanti_btn.UseVisualStyleBackColor = false;

            if (aktif)
            {
                baglanti_btn.BackColor = Color.LightSkyBlue;
                baglanti_btn.FlatAppearance.BorderSize = 2;
                baglanti_btn.FlatAppearance.BorderColor = Color.RoyalBlue;
            }
            else
            {
                baglanti_btn.BackColor = Color.White;
                baglanti_btn.FlatAppearance.BorderSize = 0;
            }
        }

        private Sekil SekilBul(Point nokta)
        {
            for (int i = sekiller.Count - 1; i >= 0; i--)
            {
                Sekil sekil = sekiller[i];

                using (GraphicsPath yol = SekilYoluOlustur(sekil))
                {
                    if (yol.IsVisible(nokta))
                    {
                        return sekil;
                    }
                }
            }

            return null;
        }

        private Sekil IdIleSekilBul(int id)
        {
            foreach (Sekil sekil in sekiller)
            {
                if (sekil.Id == id)
                    return sekil;
            }

            return null;
        }

        private void SekilSec(SekilTuru tur)
        {
            BaglantiModuAyarla(false);

            secilenSekil = null;
            secilenTur = tur;
            canvas.Cursor = Cursors.Cross;
            canvas.Invalidate();
        }

        private List<Sekil> sekiller = new List<Sekil>();
        private int siradakiId = 1;
        private SekilTuru? secilenTur = null;
        private const int VarsayilanGenislik = 150;
        private const int VarsayilanYukseklik = 60;
        private Sekil secilenSekil = null;
        private List<Baglanti> baglantilar = new List<Baglanti>();
        private bool baglantiModu = false;
        private Sekil baglantiKaynagi = null;

        public Form1()
        {
            InitializeComponent();
        }

        private void canvas_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            foreach (Baglanti baglanti in baglantilar)
            {
                Sekil kaynak = IdIleSekilBul(baglanti.KaynakId);
                Sekil hedef = IdIleSekilBul(baglanti.HedefId);

                if (kaynak == null || hedef == null)
                    continue;

                Point baslangic = new Point(
                    kaynak.X + kaynak.Genislik / 2,
                    kaynak.Y + kaynak.Yukseklik
                );

                Point bitis = new Point(
                    hedef.X + hedef.Genislik / 2,
                    hedef.Y
                );

                using (Pen kalem = new Pen(Color.Black, 2.5f))
                using (AdjustableArrowCap ok = new AdjustableArrowCap(5, 7))
                {
                    kalem.CustomEndCap = ok;
                    g.DrawLine(kalem, baslangic, bitis);
                }
            }

            using (StringFormat format = new StringFormat())
            {
                format.Alignment = StringAlignment.Center;
                format.LineAlignment = StringAlignment.Center;

                foreach (Sekil sekil in sekiller)
                {
                    using (GraphicsPath yol = SekilYoluOlustur(sekil))
                    {
                        Pen kalem = sekil == secilenSekil
                            ? Pens.Blue
                            : Pens.Black;

                        g.DrawPath(kalem, yol);

                        Rectangle alan = new Rectangle(
                            sekil.X, sekil.Y,
                            sekil.Genislik, sekil.Yukseklik);

                        g.DrawString(sekil.Metin, canvas.Font,
                                     Brushes.Black, alan, format);
                    }
                }
            }
        }

        private void baslangic_btn_Click(object sender, EventArgs e)
        {
            SekilSec(SekilTuru.Baslangic);
        }

        private void bitis_btn_Click(object sender, EventArgs e)
        {
            SekilSec(SekilTuru.Bitis);
        }

        private void islem_btn_Click(object sender, EventArgs e)
        {
            SekilSec(SekilTuru.Islem);
        }

        private void karar_btn_Click(object sender, EventArgs e)
        {
            SekilSec(SekilTuru.Karar);
        }

        private void girdi_cikti_btn_Click(object sender, EventArgs e)
        {
            SekilSec(SekilTuru.GirdiCikti);
        }

        private void canvas_MouseClick(object sender, MouseEventArgs e)
        {
            if (secilenTur == null || e.Button != MouseButtons.Left)
                return;

            int x = e.X - VarsayilanGenislik / 2;
            int y = e.Y - VarsayilanYukseklik / 2;

            int maxX = canvas.ClientSize.Width - VarsayilanGenislik - 1;
            int maxY = canvas.ClientSize.Height - VarsayilanYukseklik - 1;

            if (maxX < 1 || maxY < 1)
                return;

            x = Math.Max(1, Math.Min(x, maxX));
            y = Math.Max(1, Math.Min(y, maxY));

            string metin = VarsayilanMetinGetir(secilenTur.Value);

            SekilEkle(secilenTur.Value, metin, x, y);

            secilenTur = null;
            canvas.Cursor = Cursors.Default;
        }

        private void canvas_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left || secilenTur != null)
                return;

            if (baglantiModu)
            {
                if (baglantiKaynagi == null)
                {
                    baglantiKaynagi = SekilBul(e.Location);
                    secilenSekil = baglantiKaynagi;
                    canvas.Invalidate();
                }
                else
                {
                    Sekil hedef = SekilBul(e.Location);

                    if (hedef == null || hedef == baglantiKaynagi)
                        return;

                    Baglanti yeniBaglanti = new Baglanti();

                    yeniBaglanti.KaynakId = baglantiKaynagi.Id;
                    yeniBaglanti.HedefId = hedef.Id;

                    baglantilar.Add(yeniBaglanti);

                    BaglantiModuAyarla(false);
                    secilenSekil = null;
                    canvas.Cursor = Cursors.Default;
                    canvas.Invalidate();
                }

                return;
            }

            secilenSekil = SekilBul(e.Location);
            canvas.Invalidate();
        }

        private void baglanti_btn_Click(object sender, EventArgs e)
        {
            secilenTur = null;

            BaglantiModuAyarla(true);

            baglantiKaynagi = secilenSekil;

            canvas.Cursor = Cursors.Cross;
            canvas.Invalidate();
        }
    }
}

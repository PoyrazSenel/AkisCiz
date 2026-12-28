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
            yeniSekil.Genislik = 150;
            yeniSekil.Yukseklik = 60;

            sekiller.Add(yeniSekil);
            canvas.Invalidate();
        }

        private List<Sekil> sekiller = new List<Sekil>();
        private int siradakiId = 1;


        public Form1()
        {
            InitializeComponent();

            SekilEkle(SekilTuru.Baslangic, "Başlangıç", 200, 30);
            SekilEkle(SekilTuru.GirdiCikti, "Sayı Gir", 200, 130);
            SekilEkle(SekilTuru.Islem, "Toplam = 0", 200, 230);
            SekilEkle(SekilTuru.Karar, "Sayı > 0", 200, 330);
            SekilEkle(SekilTuru.Bitis, "Bitiş", 200, 430);
        }

        private void canvas_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            StringFormat format = new StringFormat();

            format.Alignment = StringAlignment.Center;
            format.LineAlignment = StringAlignment.Center;

            foreach (Sekil sekil in sekiller)
            {
                Rectangle alan = new Rectangle(
                    sekil.X, sekil.Y,
                    sekil.Genislik, sekil.Yukseklik);

                g.DrawString(sekil.Metin, canvas.Font,
                Brushes.Black, alan, format);

                switch (sekil.Tur)
                {
                    case SekilTuru.Baslangic:
                    case SekilTuru.Bitis:
                        g.DrawEllipse(Pens.Black, alan);
                        break;

                    case SekilTuru.Islem:
                        g.DrawRectangle(Pens.Black, alan);
                        break;

                    case SekilTuru.Karar:
                        Point[] kararNoktalari =
                        {
                            new Point(alan.X + alan.Width / 2, alan.Y),

                            new Point(alan.Right, alan.Y + alan.Height / 2),

                            new Point(alan.X + alan.Width / 2, alan.Bottom),

                            new Point(alan.X, alan.Y + alan.Height / 2)
                        };

                        g.DrawPolygon(Pens.Black, kararNoktalari);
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

                        g.DrawPolygon(Pens.Black, girdiCiktiNoktalari);
                        break;
                }   
            }
            format.Dispose();
        }
    }
}

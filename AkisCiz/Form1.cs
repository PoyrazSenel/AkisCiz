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

        private void SekilSec(SekilTuru tur)
        {
            secilenTur = tur;
            canvas.Cursor = Cursors.Cross;
        }

        private List<Sekil> sekiller = new List<Sekil>();
        private int siradakiId = 1;
        private SekilTuru? secilenTur = null;
        private const int VarsayilanGenislik = 150;
        private const int VarsayilanYukseklik = 60;

        public Form1()
        {
            InitializeComponent();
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

            SekilEkle(secilenTur.Value, secilenTur.Value.ToString(), x, y);

            secilenTur = null;
            canvas.Cursor = Cursors.Default;
        }
    }
}

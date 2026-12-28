using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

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
        }

        private void canvas_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            foreach (Sekil sekil in sekiller)
            {
                if (sekil.Tur == SekilTuru.Islem)
                {
                    g.DrawRectangle(Pens.Black, sekil.X, sekil.Y,
                                    sekil.Genislik, sekil.Yukseklik);
                }
            }
        }
    }
}

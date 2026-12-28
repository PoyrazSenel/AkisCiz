using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AkisCiz
{
    public class Sekil
    {
        public int Id { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
        public int Genislik { get; set; }
        public int Yukseklik { get; set; }
        public string Metin { get; set; }
        public SekilTuru Tur { get; set; }
    }

    public enum SekilTuru
    {
        Baslangic,
        Bitis,
        Islem,
        Karar,
        GirdiCikti
    }
}

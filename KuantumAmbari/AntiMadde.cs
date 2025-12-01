using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KuantumAmbari
{
    public class AntiMadde : KuantumNesnesi, IKritik
    {
        public AntiMadde(string id, double baslangicStabilite, int tehlike)
            : base(id, baslangicStabilite, tehlike)
        {
        }

        public override void AnalizEt()
        {
            StabiliteDusurVeKontrolEt(25);
            Console.WriteLine("Evrenin dokusu titriyor...");
        }

        public void AcilDurumSogutmasi()
        {
            Stabilite = Math.Min(100, Stabilite + 50);
            Console.WriteLine($"Acil soğutma uygulandı. Yeni stabilite: {Stabilite:0.##}%");
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KuantumAmbari
{
    public class VeriPaketi : KuantumNesnesi
    {
        public VeriPaketi(string id, double baslangicStabilite, int tehlike)
            : base(id, baslangicStabilite, tehlike)
        {
        }

        public override void AnalizEt()
        {
            // Stabilite sadece 5 azalsın
            StabiliteDusurVeKontrolEt(5);
            Console.WriteLine("Veri içeriği okundu.");
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KuantumAmbari
{
    // Sadece TEHLİKELİ nesneler bu arayüzü uygular.
    // Arayüz = sınıfa "bu metodu implement etmek zorundasın" demek.
    public interface IKritik
    {
        // Acil soğutma yapılınca stabilite +50 (max 100)
        void AcilDurumSogutmasi();
    }
}

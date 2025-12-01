using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KuantumAmbari
{
    public class KuantumCokusuException : Exception
    {
        // Stabilite 0 veya altına düşünce fırlatılır.
        public KuantumCokusuException(string id)
            // base() → Exception sınıfının mesajını belirliyor
            : base($"KUANTUM ÇÖKÜŞÜ: Nesne {id} patladı.")
        {
        }
    }
}

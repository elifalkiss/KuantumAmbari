using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KuantumAmbari
{
    // Abstract Class -> Ortak özellikleri, zorunlu metotları barındırır.
    public abstract class KuantumNesnesi
    {
        // Nesnenin kimliği
        public string ID { get; private set; }
        // Stabilite: sadece 0–100 arasında olmalı.
        private double stabilite; // backing field

        // Stabilite kapsülleme: değer 0-100 aralığında tutulur (sınırlar sıkı)
        public double Stabilite
        {
            get => stabilite;
            protected set
            {
                // değer aralığını koru: 0..100 arasında tut. dışardan doğrudan hatalı atama engellenir.
                if (value < 0) stabilite = 0;
                else if (value > 100) stabilite = 100;
                else stabilite = value;
            }
        }

        private int tehlikeSeviyesi;
        public int TehlikeSeviyesi
        {
            get => tehlikeSeviyesi;
            protected set
            {
                if (value < 1) tehlikeSeviyesi = 1;
                else if (value > 10) tehlikeSeviyesi = 10;
                else tehlikeSeviyesi = value;
            }
        }


        // Constructor — tüm nesneler buradan doğar
        protected KuantumNesnesi(string id, double baslangicStabilite, int tehlikeSeviyesi)
        {
            ID = id;
            Stabilite = baslangicStabilite;
            TehlikeSeviyesi = tehlikeSeviyesi;
        }

        // alt sınıflarda implemente edilecek
        // ❗ Soyut metod → her alt sınıf KENDİ ANALİZİNİ yazmak zorunda.
        public abstract void AnalizEt();

        // Durum bilgisi muhakkak ortak olarak dönsün
        public virtual string DurumBilgisi()
        {
            return $"ID: {ID} | Stabilite: {Stabilite:0.##}% | Tehlike: {TehlikeSeviyesi}";
        }

        // yardımcı: düşür ve olası çöküşü fırlat
        protected void StabiliteDusurVeKontrolEt(double miktar)
        {
            Stabilite -= miktar;
            if (Stabilite <= 0)
            {
                // Kuantum çöküşü
                throw new KuantumCokusuException(ID);
            }
        }
    }

}

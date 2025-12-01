using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KuantumAmbari
{
    class Program
    {
        static Random rnd = new Random();
        static List<KuantumNesnesi> envanter = new List<KuantumNesnesi>();

        static void Main(string[] args)
        {
            Console.WriteLine("KUANTUM AMBARI KONTROL PANELİ");
            try
            {
                while (true)
                {
                    Console.WriteLine();
                    Console.WriteLine("1. Yeni Nesne Ekle (Rastgele Veri/Karanlık Madde/Anti Madde üretir)");
                    Console.WriteLine("2. Tüm Envanteri Listele (Durum Raporu)");
                    Console.WriteLine("3. Nesneyi Analiz Et (ID isteyerek)");
                    Console.WriteLine("4. Acil Durum Soğutması Yap (Sadece IKritik olanlar için!)");
                    Console.WriteLine("5. Çıkış");
                    Console.Write("Seçiminiz: ");
                    string secim = Console.ReadLine()?.Trim();

                    switch (secim)
                    {
                        case "1":
                            YeniNesneEkle();
                            break;
                        case "2":
                            EnvanteriListele();
                            break;
                        case "3":
                            NesneyiAnalizEt();
                            break;
                        case "4":
                            AcilDurumSogutmasi();
                            break;
                        case "5":
                            Console.WriteLine("Çıkılıyor...");
                            return;
                        default:
                            Console.WriteLine("Geçersiz seçim, tekrar deneyin.");
                            break;
                    }
                }
            }
            catch (KuantumCokusuException ex)
            {
                Console.WriteLine();
                Console.WriteLine("SİSTEM ÇÖKTÜ! TAHLİYE BAŞLATILIYOR...");
                Console.WriteLine(ex.Message);
                // programı sonlandır
                Environment.Exit(0);
            }
        }

        static void YeniNesneEkle()
        {
            // Rastgele tip seçimi
            int t = rnd.Next(3); // 0,1,2
            string id = Guid.NewGuid().ToString().Substring(0, 8); // kısa id
            double baslangicStabilite = rnd.Next(30, 101); // 30..100
            int tehlike = rnd.Next(1, 11); // 1..10

            KuantumNesnesi nesne = null;
            switch (t)
            {
                case 0:
                    nesne = new VeriPaketi(id, baslangicStabilite, tehlike);
                    Console.WriteLine($"Yeni VeriPaketi eklendi. ID: {id}");
                    break;
                case 1:
                    nesne = new KaranlikMadde(id, baslangicStabilite, tehlike);
                    Console.WriteLine($"Yeni KaranlikMadde eklendi. ID: {id}");
                    break;
                case 2:
                    nesne = new AntiMadde(id, baslangicStabilite, tehlike);
                    Console.WriteLine($"Yeni AntiMadde eklendi. ID: {id}");
                    break;
            }

            envanter.Add(nesne);
        }

        static void EnvanteriListele()
        {
            if (!envanter.Any())
            {
                Console.WriteLine("Envanter boş.");
                return;
            }

            Console.WriteLine("----- Envanter Durum Raporu -----");
            foreach (var n in envanter)
            {
                Console.WriteLine(n.DurumBilgisi());
            }
            Console.WriteLine("----------------------------------");
        }

        static KuantumNesnesi BulById(string id)
        {
            return envanter.FirstOrDefault(x => x.ID.Equals(id, StringComparison.OrdinalIgnoreCase));
        }

        static void NesneyiAnalizEt()
        {
            Console.Write("Analiz edilecek nesnenin ID'sini girin: ");
            string id = Console.ReadLine()?.Trim();
            var nesne = BulById(id);
            if (nesne == null)
            {
                Console.WriteLine("Böyle bir nesne bulunamadı.");
                return;
            }

            // Analiz metodu çağır
            nesne.AnalizEt();
            Console.WriteLine($"Analiz sonrası durum: {nesne.DurumBilgisi()}");
        }

        static void AcilDurumSogutmasi()
        {
            Console.Write("Soğutulacak nesnenin ID'sini girin: ");
            string id = Console.ReadLine()?.Trim();
            var nesne = BulById(id);
            if (nesne == null)
            {
                Console.WriteLine("Böyle bir nesne bulunamadı.");
                return;
            }

            // Type checking: IKritik mi?
            if (nesne is IKritik kritik)
            {
                kritik.AcilDurumSogutmasi();
            }
            else
            {
                Console.WriteLine("Bu nesne soğutulamaz!");
            }
        }
    }

}

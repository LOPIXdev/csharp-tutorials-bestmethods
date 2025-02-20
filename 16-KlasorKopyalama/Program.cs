using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _16_KlasorKopyalama
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string kopyalanacakklasor = @"C:\Users\berks\OneDrive\Masaüstü\c#\NesneYonelimliOOP\SendeKodYazYoutube(MatotlarMantik)\NesneYonelimliYt\16-KlasorKopyalama\Kopyalanacakveriler";
            string olusturulacakklasor = @"C:\Users\berks\OneDrive\Masaüstü\c#\NesneYonelimliOOP\SendeKodYazYoutube(MatotlarMantik)\NesneYonelimliYt\16-KlasorKopyalama\OlusturulanKlasor";
            System.IO.Directory.CreateDirectory(olusturulacakklasor);
            string hedefdosyayolu;
            if (System.IO.Directory.Exists(kopyalanacakklasor))
            {
                string[] dosylar = System.IO.Directory.GetFiles(kopyalanacakklasor);
                string dosyaadi;
                foreach (string s in dosylar)
                {
                    dosyaadi = System.IO.Path.GetFileName(s); //dosya yolu olduğu zaman genelde path kullanırız.
                    hedefdosyayolu = System.IO.Path.Combine(olusturulacakklasor, dosyaadi); //iki klasoru combine eder (Dosyanın kaydedileceği klasörün yolu,Kaydedilecek dosyanın adı ve uzantısı)
                    System.IO.File.Copy(s, hedefdosyayolu, true); //tüm elemanları kopyala demek true

                }
                Console.WriteLine("Dosyalar kopyalandı.");
            }
            else
            {
                Console.WriteLine("Kaynak dosya bulunamadı");
            }
            Console.ReadKey();
        }
    }
}

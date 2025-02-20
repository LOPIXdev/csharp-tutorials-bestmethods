using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _15_KlasorSilme_Kopyalama
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string silinecekklasor = @"C:\Users\berks\OneDrive\Masaüstü\c#\NesneYonelimliOOP\SendeKodYazYoutube(MatotlarMantik)\NesneYonelimliYt\15-KlasorSilme,Kopyalama\DenemeKlasor";
            if (System.IO.Directory.Exists(silinecekklasor))
            {
                System.IO.Directory.Delete(silinecekklasor, true); //true olmasa ve dizin boş değilse hata verir
                //hiçbir şiey yazmazsan veya false yazarsan sadece boş klasorleri siler, ama true yazarsan içinde ne varsa siler 
                Console.WriteLine("Klasör tüm içeriğiyle birlikte silindi");
            }
            else
            {
                Console.WriteLine("Silinmek istenilen klasör mevcut değil");
            }
            Console.ReadKey();

        }
    }
}

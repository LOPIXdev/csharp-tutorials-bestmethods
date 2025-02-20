using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _17_KlasorTasima
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string tasinacak = @"C:\Users\berks\OneDrive\Masaüstü\c#\NesneYonelimliOOP\SendeKodYazYoutube(MatotlarMantik)\NesneYonelimliYt\17-KlasorTasima\tasinacakklasor";
            string tasindiburaya = @"C:\Users\berks\OneDrive\Masaüstü\c#\NesneYonelimliOOP\SendeKodYazYoutube(MatotlarMantik)\NesneYonelimliYt\17-KlasorTasima\tasindi\tasinacakklasor";
            //eğer tasindiburaya klasor yoluna tasinacak klasoru eklemezsen hata verir
            System.IO.Directory.Move(tasinacak,tasindiburaya); //içinde her şeyyle taşır
            Console.WriteLine("taşıma işlemi başarılı");
            Console.ReadLine();
        }
    }
}

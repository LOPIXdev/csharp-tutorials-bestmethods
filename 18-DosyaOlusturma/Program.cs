using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace _18_DosyaOlusturma
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string dosyaadi = "olusturulanmetinbelgesi.txt";
            string dosyayolu = @"C:\Users\berks\OneDrive\Masaüstü\c#\NesneYonelimliOOP\SendeKodYazYoutube(MatotlarMantik)\NesneYonelimliYt\18-DosyaOlusturma\islemler";
            string hedefyol = System.IO.Path.Combine(dosyayolu, dosyaadi);
            if (System.IO.File.Exists(hedefyol))
            {
                Console.WriteLine("Dosya zaten var. ");
            }
            else
            {
                Console.WriteLine("Dosya oluşturuluyor..");
                Thread.Sleep(1000);
                System.IO.File.Create(hedefyol);
                Console.WriteLine("Dosya oluşturuldu.");
            }
            Console.ReadKey();
        }
    }
}

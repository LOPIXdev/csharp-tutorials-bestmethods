using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _21_ListDizisiniDosyayaYazdirma
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> meyveler = new List<string>()
            {
            "Elma",
            "Armut",
            "Muz",
            "Çilek"
             };

            string dosyaadi = "meyveler.txt";
            string dosyayolu = @"C:\Users\berks\OneDrive\Masaüstü\c#\NesneYonelimliOOP\SendeKodYazYoutube(MatotlarMantik)\NesneYonelimliYt\21-ListDizisiniDosyayaYazdirma";
            string tamdosyayolu = System.IO.Path.Combine(dosyayolu, dosyaadi);
            System.IO.File.Create(tamdosyayolu).Close();

            using (StreamWriter dosya = new StreamWriter(tamdosyayolu))
            {
                foreach (var x in meyveler)
                {
                    dosya.WriteLine(x);
                }
            }
            Console.WriteLine("List dizisi belgeye başarıyla kaydedildi");
            Console.ReadKey();
        }
    }
}

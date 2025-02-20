using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20_DictionaryDizisiniDosyayaYazma
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<int, string> dizi = new Dictionary<int, string>()
            {
                {101, "Ahmet"},
                {102, "Mehmet"},
                {103, "Ayşe"},
                {104, "Fatma"}
            };

            string dosyaadi = "DictionaryDizisi.txt";
            string dosyayolu = @"C:\Users\berks\OneDrive\Masaüstü\c#\NesneYonelimliOOP\SendeKodYazYoutube(MatotlarMantik)\NesneYonelimliYt\20-DictionaryDizisiniDosyayaYazma\Olusturulanlar";
            string tamdosyayolu = System.IO.Path.Combine(dosyayolu, dosyaadi);
            System.IO.File.Create(tamdosyayolu).Close();

            using(StreamWriter dosya = new StreamWriter(tamdosyayolu))
            {
                foreach (var x in dizi)
                {
                    dosya.WriteLine(x);
                }
            }
            Console.WriteLine("Dictionary dizisi belgeye başarıyla kaydedildi");
            Console.ReadKey();
        }
    }
}

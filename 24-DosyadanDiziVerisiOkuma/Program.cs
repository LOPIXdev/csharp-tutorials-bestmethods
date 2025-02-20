using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _24_DosyadanDiziVerisiOkuma
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string dosyayolu = @"C:\Users\berks\OneDrive\Masaüstü\c#\NesneYonelimliOOP\SendeKodYazYoutube(MatotlarMantik)\NesneYonelimliYt\24-DosyadanDiziVerisiOkuma\DiziVerileri.txt";
            string[] dizi = System.IO.File.ReadAllLines(dosyayolu);
            foreach (string d in dizi)
            {
                Console.WriteLine(d);
            }
            Console.ReadKey();
        }
    }
}

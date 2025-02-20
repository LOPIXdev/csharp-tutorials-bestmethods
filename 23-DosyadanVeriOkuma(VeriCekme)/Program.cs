using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _23_DosyadanVeriOkuma_VeriCekme_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string dosyayolu = @"C:\Users\berks\OneDrive\Masaüstü\c#\NesneYonelimliOOP\SendeKodYazYoutube(MatotlarMantik)\NesneYonelimliYt\23-DosyadanVeriOkuma(VeriCekme)\OkunacakMetin.txt";
            string okunacakmetin = System.IO.File.ReadAllText(dosyayolu);
            Console.WriteLine(okunacakmetin);
            Console.ReadKey();
        }
    }
}

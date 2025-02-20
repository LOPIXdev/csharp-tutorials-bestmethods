using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _13_IcIceKlasorOlusturma
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string klasoradi = @"C:\Users\berks\OneDrive\Masaüstü\c#\NesneYonelimliOOP\SendeKodYazYoutube(MatotlarMantik)\NesneYonelimliYt\13-IcIceKlasorOlusturma\DosyaOlustur";
            System.IO.Directory.CreateDirectory(klasoradi);

            string altklasor = System.IO.Path.Combine(klasoradi, "AltKlasor");
            System.IO.Directory.CreateDirectory(altklasor);
        }
    }
}

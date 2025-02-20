using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO; //Input ve Output kısaltmasııdır

namespace _12_Klasor_Dizin_Olusturma
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string klasoradi = @"C:\Users\berks\OneDrive\Masaüstü\c#\NesneYonelimliOOP\SendeKodYazYoutube(MatotlarMantik)\NesneYonelimliYt\12-Klasor(Dizin)Olusturma\DosyaOlustur";
            //stringe hedef yol vermek istiyorsak başına @ işareti koymalıyız ve "" içerisinde hedef yolu vermeliyiz
            System.IO.Directory.CreateDirectory(klasoradi); //klasor (directiory) böyle oluşturuyoruz
            //çalıştırdığında otomatik DosyaOlustur adında klasör oluşacak
        }
    }
}

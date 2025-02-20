using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
/*
 Contains() Methodu ile arama yapabiliriz, bu method string sınıfına ait method değildir yani string.contains ile ÇAĞIRAMAZSIN
String bir değişken ÜZERİNDEN çağırabilirsin
Eğer aradığımız ifade arama yaptığımız metin üzerinden geçiyorsa geriye bool ile true değeri döner, geçmiyorsa false döner 
*/

// Kullanıcı klavyeden ad ve soyad girsin eğer  kullanıcı rakam girerse contains ile onu uyar
namespace _11_Contains__ileAramaYapmak
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string ad, soyad;
            bool araad, arasoyad;
            Console.WriteLine("Adinizi giriniz: ");
            ad = Console.ReadLine();
            Console.WriteLine("Soyadinizi giriniz: ");
            soyad = Console.ReadLine();
            araad = kontrolfonksiyon(ad);
            arasoyad = kontrolfonksiyon(soyad);
            if (araad==true)
                Console.WriteLine("Lutfen adda rakam girmeyiniz");
            if (arasoyad == true)
                Console.WriteLine("Lutfen soyadda rakam girmeyiniz");
            if (arasoyad == false&&araad==false)
                Console.WriteLine("Kayir ilseminiz basariyla tamamlanmistir..");
            Console.ReadLine();
        }
        public static bool kontrolfonksiyon (string aranacakmetin)
        {
            if (aranacakmetin.Contains('0')==true)
                return true; //eğer tek satırsa kod köşeki paranteze gerek yok 
            if (aranacakmetin.Contains('1') == true)
                return true;
            if (aranacakmetin.Contains('2') == true)
                return true;
            if (aranacakmetin.Contains('3') == true)
                return true;
            if (aranacakmetin.Contains('4') == true)
                return true;
            if (aranacakmetin.Contains('5') == true)
                return true;
            if (aranacakmetin.Contains('6') == true)
                return true;
            if (aranacakmetin.Contains('7') == true)
                return true;
            if (aranacakmetin.Contains('8') == true)
                return true;
            if (aranacakmetin.Contains('9') == true)
                return true;
            else 
                return false;

        }
    }
}

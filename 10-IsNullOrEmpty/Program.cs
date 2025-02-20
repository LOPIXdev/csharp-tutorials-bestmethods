using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
// String.IsNullOrEmpty(); *string türündeki bir değişkene değer atanıp atanmadığını kontorl eder.
//Eğer değişkenin değeri mevcutsa geriye false döndürür.
// Değişkenin değeri boşsa true döndürür.
namespace _10_IsNullOrEmpty
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string ad, soyad, ogrno;
            Console.WriteLine("Adınızı giriniz: ");
            ad = Console.ReadLine();
            Console.WriteLine("Soyadınızı giriniz: ");
            soyad = Console.ReadLine();
            Console.WriteLine("Ogrenci numaranızı giriniz:");
            ogrno = Console.ReadLine();
            //şimdi bu değerler kullanıcı tarafından girildi mi girilmedi mi onu kontrol edeceğiz.
            if (String.IsNullOrEmpty(ad) == true) // bool olarak geriye true ya da false dönecek, eğer true dönerse yani if içine girerse değişken boştur demektir.
            {
                Console.WriteLine("Adinizi bos gecemezsiniz.");
            }
            if (String.IsNullOrEmpty(soyad) == true)
            {
                Console.WriteLine("Soyadinizi bos gecemezsiniz.");  
            }
            if (String.IsNullOrEmpty(ogrno) == true)
            {
                Console.WriteLine("Ogrenci numaranızı bos gecemezisiniz");
            }
            if (String.IsNullOrEmpty(ogrno)==false&&String.IsNullOrEmpty(ad)==false&&String.IsNullOrEmpty(soyad)==false)
            {
                Console.WriteLine("Bilgiler basariyla girlimistir.");
            }
            Console.ReadLine();
        }
    }
}

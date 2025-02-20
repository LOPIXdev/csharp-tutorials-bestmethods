using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
/*
String.Compare() Metodu:
Parametre olarak verilen iki string ifadeyi karşılaştırır ve geriye int türünde bir veri döndürür. 
Eğer dönüş değeri sıfır (0) ise iki metin birbirine eşittir. 
Aksi takdirde parametre olarak verilen metinleri ilk harflerinden itibaren tek tek karşılaştırır ve 
farklılığın olduğu ilk harflerin alfabedeki sıralarına göre -1 veya 1 sayı değerlerini döndürür.

int karsilastirma = String.Compare("admin","admin");
Console.Write(karsilastirma);
Console.ReadKey();
0 DÖNER (eşittir) (çıktı 0 olur)
eğer: int karsilastirma = String.Compare("admin","Admin", true); yaparsan büyük küçük harf duyarsız olur 0 döndürür

int karsilastirma = String.Compare("adminb","admina");
Console.Write(karsilastirma);
Console.ReadKey();
1 DÖNER (ilk uyuşmayan karakter diğerinden sonra gelir o yüzden 1 döner )

int karsilastirma = String.Compare("admina","adminb");
Console.Write(karsilastirma);
Console.ReadKey();
-1 DÖNER (a, b den önce gelir alfabetik olarak)
*/
namespace _7_Metotlar4_MetinselStringMetotlar_
{ //kullanıcı üyelik kaydı gerçekleştiren sistem yap
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Kullanici adinizi giriniz: ");
            string alinankullaniciadi = Console.ReadLine();
            DONSIFRE:
            Console.Write("Sifre giriniz: ");
            string alinansifre = Console.ReadLine();
            Console.Write("Sifrenizi tekrar giriniz: ");
            string alinansifre2 = Console.ReadLine();
            int karsilastirma =string.Compare (alinansifre,alinansifre2);
            if (karsilastirma ==0)
            {
                Console.WriteLine("Tebrikler başarıyla kayıt oldunuz.");
                Console.WriteLine("Çıkmak için herhangi bir tuşa basınız.");
                Console.ReadKey();
            }
            else
            {
                Console.WriteLine("Sifreler uyusmuyor lutfen tekrar deneyiniz.");
                goto DONSIFRE;
            }
        }
    }
}

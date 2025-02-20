using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace _19_txtDosyasınaVeriYazma
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1. YÖNTEM DİZİ ELEMANLARINI TEKER TEKER TEXT DOSYASINDA YAZDIRMA:

            //önce txt oluşturalım (varsa direkt burayı geçebilirisin)
            string dosyaadi = "dizielemanlari.txt";
            string dosyayolu = @"C:\Users\berks\OneDrive\Masaüstü\c#\NesneYonelimliOOP\SendeKodYazYoutube(MatotlarMantik)\NesneYonelimliYt\19-txtDosyasınaVeriYazma\birinciyontem";
            string tamdosyayolu = System.IO.Path.Combine(dosyayolu, dosyaadi);
            System.IO.File.Create(tamdosyayolu).Close(); //kapatmazsak tamdosyayolunu altta kullanamayız

            string[] ogrenciler = { "No: 123", "Ad: Ahmet", "Soyad: Kılıç", "Sınıf: 11-A" };
            System.IO.File.WriteAllLines(tamdosyayolu, ogrenciler);
            Console.WriteLine("Dizi elemanları metin belgesine yazıldı.");

            string ayrac = new string('*', 88);
            Console.WriteLine(ayrac);

            //**********************************************************

            //2. YÖNTEM STRİNG BİR DEĞİŞKENİ TEXT DOSYASINA YAZDIRMA: 

            string dosyaadi2 = "metin.txt";
            string dosyayolu2 = @"C:\Users\berks\OneDrive\Masaüstü\c#\NesneYonelimliOOP\SendeKodYazYoutube(MatotlarMantik)\NesneYonelimliYt\19-txtDosyasınaVeriYazma\ikinciyontem";
            string tamdosyayolu2 = System.IO.Path.Combine(dosyayolu2, dosyaadi2);
            System.IO.File.Create(tamdosyayolu).Close();

            string metin = "bu metin oluşturulan dosyaya yazılan string metnidir";
            System.IO.File.WriteAllText(tamdosyayolu2, metin);
            Console.WriteLine("Metin başarıyla dosyaya yazılmıştır");

            Console.WriteLine(ayrac);

            //**************************************************************

            //3. YÖNTEM BİR DİZİNİN YALNIZCA İSTENİLEN ELEMANLARINI DOSYAYA YAZMA

            string dosyaadi3 = "diziparcasi.txt";
            string dosyayolu3 = @"C:\Users\berks\OneDrive\Masaüstü\c#\NesneYonelimliOOP\SendeKodYazYoutube(MatotlarMantik)\NesneYonelimliYt\19-txtDosyasınaVeriYazma\ucuncuyontem";
            string tamdosyayolu3 = System.IO.Path.Combine(dosyayolu3, dosyaadi3);
            System.IO.File.Create(tamdosyayolu3).Close();

            string[] personel = { "Peronel : Ahmet", "Personel: Büşra", "Müdür: Süleyman", "Müdür: Abdullah" };
            using (System.IO.StreamWriter dosya = new System.IO.StreamWriter(tamdosyayolu3))
            {//using çağrılar ve akışları otomatik olarak kapatır. Kümeli parantez ile kullanılır
             //SystemWriter  Metin dosyalarının metin dosyalarına karakter girişini sağlar, new ile nesne oluşturmamız gerek
                foreach (string x in personel)
                {
                    if (x.Contains("Müdür"))
                    {
                        dosya.WriteLine(x);
                    }
                }
            }
            Console.WriteLine("Dizinin belirtilen elemanları "+dosyaadi3 + " belgesine başarıyla yazılmıştır");

            Console.WriteLine(ayrac);

            //*******************************************************************

            //4. YONTEM VAR OLAN BİR TEXT DOSYASINA METİN EKLEME (ÜSTÜNE YAZMADAN)
            
            using (System.IO.StreamWriter dosya2 = new System.IO.StreamWriter(@"C:\Users\berks\OneDrive\Masaüstü\c#\NesneYonelimliOOP\SendeKodYazYoutube(MatotlarMantik)\NesneYonelimliYt\19-txtDosyasınaVeriYazma\dorduncuyontem\sonunaeklenecek.txt", true))
            {     //üzerine yazmaması için true ekledik, ayrıca yeni metin oluşturmuyoruz çünkü üzerine yazar

                dosya2.WriteLine("EKLENEN SATIR2");
            }
            Console.WriteLine("Dosyaya belirtilen metin başarıyla eklenmiştir");
            Console.ReadKey();




        }
    }
}

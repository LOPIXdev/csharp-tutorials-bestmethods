using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _14_GriilenDegereGoreKlasorOlusturma
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hoşgeldiniz..");
            Console.WriteLine("Lütfen öğrendi numarasını giriniz.");
            string girilenno = Console.ReadLine();
            Console.WriteLine("Lutfen sinifi giriniz.");
            string girilensinif = Console.ReadLine();
            string ogrenciklasoruolustur = @"C:\Users\berks\OneDrive\Masaüstü\c#\NesneYonelimliOOP\SendeKodYazYoutube(MatotlarMantik)\NesneYonelimliYt\14-GriilenDegereGoreKlasorOlusturma\Ogrenciler";
            System.IO.Directory.CreateDirectory(ogrenciklasoruolustur);
           
            string klasoryolu = @"C:\Users\berks\OneDrive\Masaüstü\c#\NesneYonelimliOOP\SendeKodYazYoutube(MatotlarMantik)\NesneYonelimliYt\14-GriilenDegereGoreKlasorOlusturma\Ogrenciler"+ "\\" + girilensinif; 
            // + koyduk çünkü klasor yolunun alt klasoru girilensinif var mı yok mu kontrol edeceğiz.
            if (System.IO.Directory.Exists(klasoryolu) == true) //klasor var mı kontrol ediyor (büyük küçük harf duyarsız)
            {
                string ogrenciklasoruhedefyolu = @"C:\Users\berks\OneDrive\Masaüstü\c#\NesneYonelimliOOP\SendeKodYazYoutube(MatotlarMantik)\NesneYonelimliYt\14-GriilenDegereGoreKlasorOlusturma\Ogrenciler" + "\\" + girilensinif + "\\" + girilenno;
                // çift \\ koyduk çünkü tek koysak bir çok anlama gelebilir tırnak içinde \ kullanmak için \\ kullanmalyız
                System.IO.Directory.CreateDirectory(ogrenciklasoruhedefyolu);
                Console.WriteLine("Tebrikler, öğrenci sınıfının altına öğrenci numarasına özel klasor başarıyla olşturuldu");
            }
            else
            {
                Console.WriteLine("Bu sınıf adına ait bir klasör yok. Yeni klasör yaratmak ister misiniz?");
                don2:
                Console.WriteLine("E/H");
                string alinanonay = Console.ReadLine();
                if (alinanonay.ToLower() == "e")
                {
                    Console.WriteLine("Girdiğiniz sınıfa ait klasör oluşturuluyor..");
                    string olusturulacaksinifklasoru = @"C:\Users\berks\OneDrive\Masaüstü\c#\NesneYonelimliOOP\SendeKodYazYoutube(MatotlarMantik)\NesneYonelimliYt\14-GriilenDegereGoreKlasorOlusturma\Ogrenciler" + "\\" + girilensinif;
                    System.IO.Directory.CreateDirectory(olusturulacaksinifklasoru);
                    Console.WriteLine("Sınıfa ait klasör başarıyla oluşturuldu. Bu sınıfa girdiğiniz öğrenci numarassına ait klasör oluşturmak ister misiniz?");
                    don:
                    Console.WriteLine("E/H");
                    string alinanonay2 = Console.ReadLine();
                    if (alinanonay2.ToLower() == "e")
                    {
                        Console.WriteLine("Öğrenci numarasına ait klasör oluşturuluyor..");
                        string ogrenciklasoruhedefyolu = @"C:\Users\berks\OneDrive\Masaüstü\c#\NesneYonelimliOOP\SendeKodYazYoutube(MatotlarMantik)\NesneYonelimliYt\14-GriilenDegereGoreKlasorOlusturma\Ogrenciler" + "\\" + girilensinif + "\\" + girilenno;
                        System.IO.Directory.CreateDirectory(ogrenciklasoruhedefyolu);
                        Console.WriteLine("Tebrikler, öğrenci sınıfının altına öğrenci numarasına özel klasor başarıyla olşturuldu");
                    }
                    else if (alinanonay2.ToLower() =="h")
                    {
                        Console.WriteLine("sistemden çıkış yapılıyor...");
                    }
                    else
                    {
                        Console.WriteLine("Yanlış tuşlama yaptınız lütfen tekrar deneyiniz. ");
                        goto don;
                    }
                }
                else if (alinanonay.ToLower()=="h")
                {
                    Console.WriteLine("Sistemden çıkış yapılıyor..");
                }
                else
                {
                    Console.WriteLine("Yanlış tuşlama yaptınız lütfen tekrar deneyiniz.");
                    goto don2;
                }
            }
            Console.WriteLine("Çıkmak için herhangi bir tuşa basınız.");
            Console.ReadKey();
            
        }
    }
}

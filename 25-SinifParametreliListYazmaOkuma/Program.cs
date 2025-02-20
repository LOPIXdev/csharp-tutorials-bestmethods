using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace _25_SinifParametreliListYazmaOkuma
{
    class DiziSinifi
    {
        public string ad;
        public string soyad;
        public int yas;
        public string tarih;

        public DiziSinifi(string ad, string soyad, int yas, string tarih)
        {
            this.ad = ad;
            this.soyad = soyad;
            this.yas = yas;
            this.tarih = tarih;

        }

        public void varsayilandizi(List<DiziSinifi> dizi)
        {

            dizi.Add(new DiziSinifi("Berk", "Sacti", 23, "24.09.2001"));
            dizi.Add(new DiziSinifi("Ahmet", "Şahin", 34, "12.08.1997"));
        }

        public override string ToString()
        {
            return $"{ad}, {soyad}, {yas}, {tarih}";
        }

        //*************************************************************************

        public void Diziyikaydet(List<DiziSinifi> dizi)
        {
            string dosyayolu = @"C:\Users\berks\OneDrive\Masaüstü\c#\NesneYonelimliOOP\SendeKodYazYoutube(MatotlarMantik)\NesneYonelimliYt\25-SinifParametreliListYazmaOkuma\Kayitlar";
            Console.WriteLine("Lütfen kaydetmek istediğiniz dosyanın adını giriniz");
            string alinandosyaadi = Console.ReadLine();
            string dosyaadi = alinandosyaadi + ".txt";
            Console.WriteLine(dosyaadi);
            string tamdosyayolu = System.IO.Path.Combine(dosyayolu, dosyaadi);
            if (System.IO.File.Exists(tamdosyayolu))
            {
                Console.WriteLine("Daha önce kayıt dosyası oluşturulmuş");
                Thread.Sleep(400);
            }
            else
            {
                Console.WriteLine("Daha önce hiç kayıt oluşturulmamış. Kayıt oluşturuluyor..");
                System.IO.File.Create(tamdosyayolu).Close();
                Thread.Sleep(1000);
                Console.WriteLine(dosyaadi + " Adlı dosya oluşturuldu. Değişiklikler buraya kaydedilecek");
            }

            Console.WriteLine("Güncellemeler kaydediliyor..");
            Thread.Sleep(600);
            using (StreamWriter dosya = new StreamWriter(tamdosyayolu))
            {
                foreach (var x in dizi)
                {
                    dosya.WriteLine(x);
                }
            }
            Console.WriteLine("Güncellemeler başarıyla kaydedildi.");
        }

        //*********************************************************************************

        public void ElemanEkle(List<DiziSinifi> dizi)
        {
            bool dongu = true;
            while (dongu)
            {
                Console.WriteLine("Eklemek istediğiniz kişinin adını giriniz.");
                string alinanad = Console.ReadLine();
                Console.WriteLine("Eklemek istediğiniz kişinin soyadını giriniz.");
                string alinansoyad = Console.ReadLine();
                Console.WriteLine("Eklemek istediğiniz kişinin yaşını giriniz");
                int alinanyas = int.Parse(Console.ReadLine());
                Console.WriteLine("Bir tarih giriniz (gün.ay.yıl) şeklinde");
                string alinantarih = Console.ReadLine();
                dizi.Add(new DiziSinifi(alinanad, alinansoyad, alinanyas, alinantarih));
                Console.WriteLine("Tebrikler, kullanıcı başarıyla eklendi, Başka bir kullanıcı eklemek ister misiniz?");
                bool dongu2 = true;
                while (dongu2)
                {
                    Console.WriteLine("E/H");
                    string alinanonay = Console.ReadLine();

                    if (alinanonay.ToLower() == "e")
                    {
                        Console.WriteLine("Lütfen tekrar eklemek istediğiniz kullanıcı bilgilerini giriniz");
                        dongu2 = false;
                    }
                    else if (alinanonay.ToLower() == "h")
                    {
                        Console.WriteLine("Panelden çıkılıyor...");
                        dongu = false;
                        dongu2 = false;
                    }
                    else
                    {
                        Console.WriteLine("Yanlış bir tuşlama yaptınız lütfen tekrar deneyiniz");
                    }
                }
            }
        }

        //***********************************************************************************

        public void diziyigoruntule(List<DiziSinifi> dizi)
        {
            foreach (var x in dizi)
            {
                Console.WriteLine($"Ad: {x.ad}, Soyad: {x.soyad}, Yaş: {x.yas}, Tarih: {x.tarih}");
            }
        }

        //**********************************************************************************

        public void DiziyiUzerineEkle(List<DiziSinifi> dizi)
        {
            string klasoryolu = @"C:\Users\berks\OneDrive\Masaüstü\c#\NesneYonelimliOOP\SendeKodYazYoutube(MatotlarMantik)\NesneYonelimliYt\25-SinifParametreliListYazmaOkuma\Kayitlar\";
            string[] dosyalar = Directory.GetFiles(klasoryolu, "*.txt"); //klasoryolundaki dosyalardan txt uzantıları al ,dosyalar dizinine ata
            if (dosyalar.Length == 0)
            {
                Console.WriteLine("Klasörde hiç dosya yok.");
                return;
            }
            Console.WriteLine("Değiştirmek istediğiniz kaydı seçiniz");
            for (int i = 0; i < dosyalar.Length; i++)
            {
                Console.WriteLine($"{i + 1} - {Path.GetFileName(dosyalar[i])}"); //dosya adını almamızı sağlar
            }
            Console.WriteLine("Lütfen hangi dosyayı değiştirmek istediginizi seciniz.");
            int alinansecim = int.Parse(Console.ReadLine());
            string secilendosya = dosyalar[alinansecim - 1];
            if (alinansecim > 0 && alinansecim <= dosyalar.Length)
            {
                string icerik = File.ReadAllText(secilendosya);
                Console.WriteLine("Secilen dosya icerigi: \n" + icerik);
            }
            else
            {
                Console.WriteLine("Seçim geçersiz");
            }


            Console.WriteLine("Şuanki içeriği seçilen dosyanın üzerine yazmak ister misiniz?");
            Console.WriteLine("E/H");
            string alinanonay = Console.ReadLine();
            if (alinanonay.ToLower() == "e")
            {
                Console.WriteLine("Seçilen dosya şuanki dizinin üzerine yazılıyor..");
                Thread.Sleep(700);
                using (StreamWriter dosya = new StreamWriter(secilendosya, true)) //üzerine yazması için false yazardık, eklemek için true 
                {
                    foreach (var x in dizi)
                    {
                        dosya.WriteLine(x);
                    }
                }
                Console.WriteLine("Öğrenci listesi başarıyla güncellendi");
            }
            else if (alinanonay.ToLower() == "h")
            {
                Console.WriteLine("Çıkış yapılıyor...");
            }
            else
            {
                Console.WriteLine("Yanlış tuşlama yaptınız..");
            }

        }

        //************************************************************************

        public void AyniOlanlarDisindaDiziyiUzerineEkle(List<DiziSinifi> dizi)
        {
            string klasoryolu = @"C:\Users\berks\OneDrive\Masaüstü\c#\NesneYonelimliOOP\SendeKodYazYoutube(MatotlarMantik)\NesneYonelimliYt\25-SinifParametreliListYazmaOkuma\Kayitlar\";
            string[] dosyalar = Directory.GetFiles(klasoryolu, "*.txt"); //klasoryolundaki dosyalardan txt uzantıları al ,dosyalar dizinine ata
            if (dosyalar.Length == 0)
            {
                Console.WriteLine("Klasörde hiç dosya yok.");
                return;
            }
            Console.WriteLine("Güncellemek istediğiniz kaydı seçiniz");
            for (int i = 0; i < dosyalar.Length; i++)
            {
                Console.WriteLine($"{i + 1} - {Path.GetFileName(dosyalar[i])}"); //dosya adını almamızı sağlar
            }
            Console.WriteLine("Lütfen hangi dosyanın altına yazmak istediginizi seciniz.");
            int alinansecim = int.Parse(Console.ReadLine());
            string secilendosya = null;
            if (alinansecim > 0 && alinansecim <= dosyalar.Length)
            {
                secilendosya = dosyalar[alinansecim - 1];
                string icerik = File.ReadAllText(secilendosya);
                Console.WriteLine("Secilen dosya icerigi: \n" + icerik);
            }
            else
            {
                Console.WriteLine("Seçim geçersiz");
            }

            string[] mevcutIcerik = File.ReadAllLines(secilendosya);
            //türkçe karakter sorunu yaşarsan (secilendosya, Encoding.UTF8); yap
            HashSet<string> mevcutElemanlar = new HashSet<string>(mevcutIcerik);
            //hashset listi farklı eleman olmasına engel olur, tek bir eleman olarak yazdırır.
            Console.Write("Şu anki içeriği seçilen dosyanın SONUNA eklemek ister misiniz? (E/H): ");
            string alinanonay = Console.ReadLine();
            if (alinanonay.ToLower() == "e")
            {
                Console.WriteLine("Yeni elemanlar ekleniyor...");
                Thread.Sleep(700);
                using (StreamWriter dosya2 = new StreamWriter(secilendosya, true))
                {
                    foreach (var x in dizi)
                    {
                        string eleman = x.ToString();
                        if (!mevcutElemanlar.Contains(eleman))
                        {
                            dosya2.WriteLine(eleman);
                            //mevcutElemanlar.Add(eleman);
                        }
                    }
                }
                Console.WriteLine("Yeni dizi elemanları başarıyla eklendi.");
            }
            else if (alinanonay == "h")
            {
                Console.WriteLine("Çıkış yapılıyor...");
            }
            else
            {
                Console.WriteLine("Yanlış tuşlama yaptınız.");
            }
        }

        //*******************************************************************************

        public void KayitliDosyayiAc(List<DiziSinifi> dizi)
        {
            string klasoryolu = @"C:\Users\berks\OneDrive\Masaüstü\c#\NesneYonelimliOOP\SendeKodYazYoutube(MatotlarMantik)\NesneYonelimliYt\25-SinifParametreliListYazmaOkuma\Kayitlar\";
            string[] dosyalar = System.IO.Directory.GetFiles(klasoryolu, "*.txt"); //system io kullanmasan da olur kütüphanede ekli zaten
            if (dosyalar.Length == 0)
            {
                Console.WriteLine("Bu klasorde dosya bulunmamaktadır");
                return;
            }
            Console.WriteLine("Yüklemek istediğiniz kaydı giriniz.");
            for (int i = 0; i < dosyalar.Length; i++)
            {
                Console.WriteLine($"{i + 1} - {System.IO.Path.GetFileName(dosyalar[i])}");
            }
            int alinandosyarakam = int.Parse(Console.ReadLine());
            if (alinandosyarakam <= 0)
            {
                Console.WriteLine("Seçim geçersiz");
                return;
            }
            string secilendosya = dosyalar[alinandosyarakam - 1];
            string[] mevcuticerik = File.ReadAllLines(secilendosya);
            Console.WriteLine("Secilen dosya icerigi: " + string.Join("\n", mevcuticerik));//string.Join() metodu, bir dizi veya koleksiyondaki elemanları belirli bir ayraçla birleştirip tek bir string haline getiren bir C# metodudur.
            Console.WriteLine("Bu dosyayı yüklemek istediğinizden emin misiniz?");
            Console.WriteLine("E/H");
            string alinanonay = Console.ReadLine();
            if (alinanonay.ToLower() == "e")
            {
                dizi.Clear(); //bunu yapmazsan kayıt dosyası var olan dizilerin altına yazılır
                foreach (var x in mevcuticerik)  // Dosyadaki her satırı işleyip 'dizi' listesine ekle
                {
                    // Her satırdaki veriyi ayırarak DiziSinifi nesnesine dönüştür
                    // Burada varsayalım ki her satırda "ID,Ad,Soyad" formatında veriler var
                    string[] bilgiler = x.Split(',');

                    if (bilgiler.Length == 4) //4 bilgiden oluşuyor her bir dizi elemanı
                    {
                        //Bu bilgileri DiziSinifi nesnesine aktaralım
                         DiziSinifi yenidizi = new DiziSinifi(bilgiler[0], bilgiler[1], int.Parse(bilgiler[2]), bilgiler[3]);
                         dizi.Add(yenidizi);                                         
                    }
                    else
                    {
                        Console.WriteLine($"Hatalı veri formatı: {x}");
                        return;
                    }
                }
                Console.WriteLine("Dosya başarıyla yüklendi.");
            }
            else if (alinanonay.ToLower() == "h")
            {
                return;
            }
            else
            {
                Console.WriteLine("Yanlış tuşlama yaptınız..");
                return;
            }


        }
    }
    //*****************************************************************
    internal class Program
    {
        static void Main(string[] args)
        {
            List<DiziSinifi> dizilistesi = new List<DiziSinifi>();
            DiziSinifi dizinesnesi = new DiziSinifi(null, null, 0, null);
            dizinesnesi.varsayilandizi(dizilistesi);
            dizinesnesi.diziyigoruntule(dizilistesi);
            //dizinesnesi.ElemanEkle(dizilistesi);
            //dizinesnesi.Diziyikaydet(dizilistesi);
            //dizinesnesi.DiziyiUzerineEkle(dizilistesi);
            //dizinesnesi.AyniOlanlarDisindaDiziyiUzerineEkle(dizilistesi);
            dizinesnesi.KayitliDosyayiAc(dizilistesi);
            dizinesnesi.diziyigoruntule(dizilistesi);

            Console.ReadKey();
        }
    }
}


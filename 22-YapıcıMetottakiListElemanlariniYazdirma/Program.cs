using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _22_YapıcıMetottakiListElemanlariniYazdirma
{
    class Ogrenci
    {
        public int ID { get; set; }
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public int Yas { get; set; }
        // Yapıcı Metot (Constructor)
        public Ogrenci(int id, string ad, string soyad, int yas)
        {
            ID = id;
            Ad = ad;
            Soyad = soyad;
            Yas = yas;
        }
        // ToString metodunu ezerek formatlı çıktı alıyoruz
        public override string ToString()
        {
            return $"{ID}, {Ad}, {Soyad}, {Yas}";
        }
    }

    // 📌 Öğrenci işlemlerini yönetecek sınıf
    class OgrenciYoneticisi
    {
        public void OgrenciEkle(List<Ogrenci> liste)
        {
            liste.Add(new Ogrenci(1, "Ahmet", "Yılmaz", 20));
            liste.Add(new Ogrenci(2, "Ayşe", "Kara", 22));
            liste.Add(new Ogrenci(3, "Mehmet", "Demir", 19));
        }
    }

    class Program
    {
        static void Main()
        {
            // 📌 1. Öğrenci listesi oluştur
            List<Ogrenci> ogrenciler = new List<Ogrenci>();
            // 📌 2. Öğrenci yöneticisini oluştur ve listeye öğrenci ekle
            OgrenciYoneticisi yonetici = new OgrenciYoneticisi();
            yonetici.OgrenciEkle(ogrenciler);
            // 📌 3. Dosya yolu belirle
            string dosyaYolu = @"C:\Users\berks\OneDrive\Masaüstü\c#\NesneYonelimliOOP\SendeKodYazYoutube(MatotlarMantik)\NesneYonelimliYt\22-YapıcıMetottakiListElemanlariniYazdirma\yapicimetotelemanlari.txt";
            // 📌 4. Öğrenci listesini dosyaya yaz
            using (StreamWriter dosya = new StreamWriter(dosyaYolu))
            {
                foreach (Ogrenci ogr in ogrenciler)
                {
                    dosya.WriteLine(ogr.ToString()); // 📌 5. Her nesneyi dosyaya yaz
                }
            }
            Console.WriteLine("Öğrenci listesi başarıyla kaydedildi! ");
            Console.ReadKey();
        }
    }
}

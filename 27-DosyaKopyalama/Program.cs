using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _27_DosyaKopyalama
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Bu projeden yer alan klasörler ve dosyalar bu proje için manuel oluşturuldu..
            //txt olmasına gerek yok her türlü dosyayı bu yöntemle kopyalayabilirsin
            string kaynakklasor = @"C:\Users\berks\OneDrive\Masaüstü\c#\NesneYonelimliOOP\SendeKodYazYoutube(MatotlarMantik)\NesneYonelimliYt\27-DosyaKopyalama\Kaynak";
            string hedefklasor = @"C:\Users\berks\OneDrive\Masaüstü\c#\NesneYonelimliOOP\SendeKodYazYoutube(MatotlarMantik)\NesneYonelimliYt\27-DosyaKopyalama\Hedef";
            string dosyaadi = "deneme.txt";
            string kaynakdosya = System.IO.Path.Combine(kaynakklasor, dosyaadi);
            string hedefdosya = System.IO.Path.Combine(hedefklasor, dosyaadi);
            System.IO.File.Copy(kaynakdosya, hedefdosya);
            //uzatmamak için if vs çok kullanmadım temel mantığı anla yeter
        }
    }
}

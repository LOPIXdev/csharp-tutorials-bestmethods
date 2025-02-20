using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Threading;

namespace _26_DosyaSilme
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // hazır oluşturulmuş dosya üzerinden gidicez eğer lazım olursa önceki projelere bak
            //biz burada aşağıdaki dosya yolunda olan deneme.txt dosyası üzerinden bu işi yapacağız
            string dosyayolu = @"C:\Users\berks\OneDrive\Masaüstü\c#\NesneYonelimliOOP\SendeKodYazYoutube(MatotlarMantik)\NesneYonelimliYt\26-DosyaSilme\Silme\deneme.txt";
            if (!System.IO.File.Exists(dosyayolu))
            {
                Console.WriteLine("Dizinde bu dosyaya ait herhangi bir şey yok!");
                Thread.Sleep(2000);
                return;
            }
            System.IO.File.Delete(dosyayolu);
            Console.WriteLine("Dosya silindi.");
            Console.ReadKey();

        }
    }
}

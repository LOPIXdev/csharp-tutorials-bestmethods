using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
namespace _8_Timer2
{
    internal class Program
    {
        private static int x = 5; //tanımladığımız bu fonksiyonu tüm satırlarda kullanabiliriz (aynı class içinde)
        private static Timer sayac = new Timer();
        static void Main(string[] args)
        {
            sayac.Interval = 1000;
            sayac.Elapsed += zamanlanmisgorev;
            sayac.Start();
            Console.ReadKey(); //ReadLine den farklı olarak bu herhangi bir tuşa basarsan çıkış yapıyor dieğr sadece enter

        }
        private static void zamanlanmisgorev (Object ssource, System.Timers.ElapsedEventArgs e)
        {
            x--;
            Console.Clear();
            Console.WriteLine("Konsoldan Cıkıs yapılıyor. Kalan sure: " +x);
            if (x==0)
            {
                Console.WriteLine("Sure bitti");
                sayac.Stop();
                Environment.Exit(0);
            }
        }
    }
}

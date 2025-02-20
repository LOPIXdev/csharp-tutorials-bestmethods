using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers; // time kullanabilmek için kütüphaneye timer eklemeliyiz.

namespace _7_Timer1AraKonu
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Timer zamanlayici = new Timer(); //timer sınıfının tüm özelliklerini zamanlayıcı nesnesine aktardık.
            zamanlayici.Interval = 2000; //Timer hangi zaman aralıklarında çalışacak ms cinsinden ekledik. (2 saniyede 1 kez)
            //Interval ile belirlenen süre her geçtiğinde zamanlanmisgorev komutu tetikleencek
            zamanlayici.Elapsed += zamanlanmisgorev;
            zamanlayici.Start(); //zamanlayici yi aktif hale getirir.
            Console.ReadLine();
        }
        private static void zamanlanmisgorev (Object source , System.Timers.ElapsedEventArgs e)
        {
            Console.WriteLine("Omrunden 2 saniye  daha azaldı :D ");
        }
    }
}

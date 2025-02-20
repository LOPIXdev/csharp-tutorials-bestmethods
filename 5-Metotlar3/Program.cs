using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _5_Metotlar3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            sinif1 nesneolustur = new sinif1(); //nesneolustur adında bir nesne türettik böylece sinif1 adındaki sınıfın tüm özelliklerini nesneolustur adındaki nesneye aktardık
            int toplamamain = nesneolustur.toplamametodu(22, 33); //burada da nesneye aktardığımız için sınıfı nesnenin ismiyle sınıfı çağırıyoruz
            Console.WriteLine(toplamamain);
            Console.ReadKey();
        }
    }
    class sinif1
    {
        public int toplamametodu(int a, int b) //eğer static kullanmayacaksan main fonksiyonunu içinde mutalaka nesne oluşturmalısn
        {
            return a + b;
        }
    }
}

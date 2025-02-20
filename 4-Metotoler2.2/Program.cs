using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//bir dikdörtgenin uzun kenar ve ksıa kenar değerleri girildiğinde alanınını ve çevresini hesaplayan program
namespace _4_Metotoler2._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Uzun kenari giriniz: ");
            double uzunkenar = Convert.ToDouble(Console.ReadLine());
            Console.Write("Kısa kenari giriniz: ");
            double kisakenar = Convert.ToDouble(Console.ReadLine());
            double alan = alanvecevre.alanmetot(uzunkenar, kisakenar); //eğer class varsa class yokkenki haline eğişittirin karşısına sadece classi ekle yeter
            double cevre = alanvecevre.cevremetot(uzunkenar, kisakenar);
            Console.WriteLine("Alan:{0} ", alan); // + kullanmak yerine {0} ile değer gireceğini belli edebilirsin
            Console.WriteLine("Cevre: "+ cevre);
            Console.ReadLine();
        }
        

    }
    class alanvecevre
    {
        public static double alanmetot(double uzunk, double kisak)
        {
            return uzunk * kisak;
        }
        public static double cevremetot(double uzunk2, double kisak2)
        {
            return 2*(uzunk2 + kisak2);
        }
    }
}

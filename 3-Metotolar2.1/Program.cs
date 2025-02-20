using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3_Metotolar2._1
{
    internal class Program
    { //iki sayının metot kullanarak toplamını gerçekleşitr
        static void Main(string[] args)
        {
                    
            int toplammain = toplama(4, 5);
            Console.WriteLine(toplammain);
            Console.ReadKey();
        }
        private static int toplama (int a, int b)
        {
             return (a + b);
        }
    }
}

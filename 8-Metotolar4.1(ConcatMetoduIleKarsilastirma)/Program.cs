using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// string.Concat(); //string türünde yazılan verileri parantez içinde birleştirmeyi sağlar,
// birleştirilecekler string olmak zorunda değil, diğer verileri de string olarak saklayabilirsin.

namespace _8_Metotolar4._1_ConcatMetoduIleKarsilastirma_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string ad = "berk";
                string soyad = "sacti";
            string universite = "KOU";
            double yas = 23;
            string birlestirhepsini = string.Concat(ad + " " + soyad + " " + universite + " " + yas);
            Console.WriteLine(birlestirhepsini);
            Console.ReadLine();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//https://www.youtube.com/watch?v=1Da5ZdSzyBE&list=PLSuhOGv534vQ47x-ka7B08FElLfhTGMOT&index=28
namespace _1_Metotlar1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Orneksinif.yazdir(); // eeğer class üzerinden bir deger cağıracaksan mutlaka calss ismiyle çağırmalısın
            Console.ReadLine();
        }
        class Orneksinif
        {
            public static void yazdir () //eğer private olsaydi çağıramazdın hata verirdin //static, metodun nesne oluşturmadan doğrudan kullanılmasını sağlar.
            { //Eğer static olmasaydı, önce bir nesne oluşturup öyle çağırmamız gerekirdi: main de  Program p = new Program(); gibi
                Console.WriteLine("Merhaba");
            }
        }
    }
}

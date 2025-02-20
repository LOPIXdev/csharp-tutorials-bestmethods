using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2_Metotlar2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string yazilacakmetin = "Bu metni diğer metottaki parantez içindeki metin değişkenine gönderiyorum";
            metinyaz(yazilacakmetin); // burada metinyaz metotundaki metin değişkenine yukarıdaki yazlacakmetin i gönderiyoruz
            Console.ReadKey(); 
        }
        public static void metinyaz(string metin) //dışarıdan bu metota veri gelecekse parantez içerisine bu verileri tutumak için değişkenler yazmalıyız
        { // yani metin isimli değişkene dışarıdan veri göndereceğiz ama metottan dışarı veri gitmez çünkü void kullandık
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine(metin);
            }
        }
    }
}

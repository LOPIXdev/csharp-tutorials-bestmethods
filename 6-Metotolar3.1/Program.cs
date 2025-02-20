using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
//kullanıcı 2 adet sayı girsin bu sayılarla hangi işlemi yapacağını belirleyecek. (toplama,çıkarma,bölme,çarpma)
//metotlar kullanarak bunu yansıt
namespace _6_Metotolar3._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Birinci sayiyi giriniz: ");
            int ilkgirilen = int.Parse(Console.ReadLine());
            Console.Write("Ikinci sayıyı giriniz: ");
            int ikincigirilen = int.Parse(Console.ReadLine());
            sinif1 sinifnesnesi = new sinif1();
            int topla = sinifnesnesi.toplama(ilkgirilen, ikincigirilen);
            int cikar = sinifnesnesi.cikarma(ilkgirilen, ikincigirilen);
            int carp = sinifnesnesi.carpma(ilkgirilen, ikincigirilen);
            double bol = sinifnesnesi.bolme(ilkgirilen, ikincigirilen);
        ISLEMDON: //burada goto komutuyla tekrar kullanıcıyı bu satıra taşıyabiliyoruz
            Console.WriteLine("Yapmak istediginiz islemi seciniz: (+, -, *, /)");
                Console.WriteLine("Cikis icin q ya basiniz");
                char girilenislem = Convert.ToChar(Console.ReadLine());
                switch (girilenislem)
                {
                    case '+':
                        Console.WriteLine("Toplamı: " + topla);
                        break;
                    case '-':
                        Console.WriteLine("Cıkarma: " + cikar);
                        break;
                    case '*':
                        Console.WriteLine("Carpımı" + carp);
                        break;
                    case '/':
                        Console.WriteLine("Bolumu: " + bol);
                        break;
                    case 'q':
                    Environment.Exit(0);
                    break;
                    default:
                        Console.Clear();
                        Console.WriteLine("Yanlış tuşlama yaptınız");
                        break;
                }
            SORU2:
            Console.WriteLine("Yeni bir islem yapmak istiyor musunuz? (E/H)");
            char yeniislem = Convert.ToChar(Console.ReadLine());
            if (yeniislem =='E'||yeniislem=='e')
            {
                goto ISLEMDON;
            }
            else if (yeniislem =='h'||yeniislem=='H')
            {
                Console.WriteLine("Tekrar bekleriz gule gule");
                Thread.Sleep(2000);
                Environment.Exit(0);
            }
            else
            {
                Console.WriteLine("Yanlış secim yaptınız tekrar deneyin");
                goto SORU2;
            }
            Console.ReadKey();
            }
        }
    }
    class sinif1
    {
        public int toplama(int x, int y)
        {
            return x + y;
        }
        public int cikarma(int x, int y)
        {
            return x - y;
        }
        public int carpma(int x, int y)
        {
            return x * y;
        }
        public double bolme(double x, double y)
        {
            return x / y;
        }

    }


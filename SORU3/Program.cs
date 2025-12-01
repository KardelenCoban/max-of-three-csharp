using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sayı_sıralama
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a;      // Birinci sayıya değişken ataması yapılır.
            int b;       // İkinci sayıya değişken ataması yapılır.
            int c;       // Üçüncü sayıya değişken ataması yapılır.
            

            Console.WriteLine(" LÜTFEN BİRİNCİ SAYIYI GİRİNİZ.");   //Kullanıcıdan ilk sayı istenir.
            a = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine(" LÜTFEN İKİNCİ SAYIYI GİRİRNİZ.");   // Kullanıcıdan ikinci sayı istenir.
            b = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine(" LÜTFEN ÜÇÜNCÜ SAYIYI GİRİNİZ.");    // Kullanıcıdan üçüncü sayı istenir.
            c = Convert.ToInt32(Console.ReadLine());
            if (a > b && a > c && b > c)
            {
                Console.WriteLine(" EN BÜYÜK SAYI  : " + a);    // İlk sayının diğer iki sayıdan büyük olma durumunda ekrana yazılır.
            }
            else if (b > a && b > c && a > c)
            {
                Console.WriteLine(" EN BÜYÜK SAYI : " + b);     // İkinci sayını diğer iki sayıdan büyük olma durmunda ekrana yazılır.
            }
            else if( c > a && c> b && b> a)
            {
                Console.WriteLine(" EN BÜYÜK SAYI : " + c);      // Üçüncü sayının diğer iki sayıdan büyük olma durmunda ekrana yazılır.
            }
            else if( a > b && c> b)
            {
                Console.WriteLine(" EN BÜYÜK SAYI : " +  a );     // İlk sayının diğer iki sayıdan büyük olma durumunda ekrana yazılır.
            }
            else if( b > a && c > a)
            {
                Console.WriteLine(" EN BÜYÜK SAYI  : " + b);       //İkinci sayını diğer iki sayıdan büyük olma durmunda ekrana yazılır.
            }
            else
            {
                Console.WriteLine(" SAYILAR EŞİTTİR( EN BÜYÜK SAYI YOKTUR ");    // Üç sayınında aynı değer girilmesi durumnda  ekrana yazılır.
            }
            
            
              
            



        }
    }
}

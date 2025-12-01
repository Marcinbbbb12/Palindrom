using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Palindrom
{
    internal class Program
    {

        static bool CzyPalindrom(string tekst)
        {
            tekst = tekst.ToLower();
            int lewy = 0;
            int prawy = tekst.Length - 1;
            while (lewy < prawy)
            {
                if (tekst[lewy] != tekst[prawy])
                {
                    return false;
                }
                lewy++;
                prawy--;
            }
            return true;
        }



        static void Main(string[] args)
        {
            Console.WriteLine("Podaj tekst:");
            string tekst = Console.ReadLine();
            if (CzyPalindrom(tekst))
            {
                Console.WriteLine("Tekst jest palindromem.");
            }
            else
            {
                Console.WriteLine("Tekst nie jest palindromem.");
            }
            Console.ReadKey();
            Console.WriteLine("testy");
            string[] testy = { "Abba", "abba", "aBBa", "ABBA" };

            foreach (var test in testy)
            {
                bool wynik = CzyPalindrom(test);
                Console.WriteLine($"Tekst: {test}, Czy palindrom: {wynik}");
            }
        }
    }
}
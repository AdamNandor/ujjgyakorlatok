using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ujjgyakorlatok
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //ujjgyakorlatok
            //Készíts egy 20 elemű egydimenziós, egész számokból álló tömböt
            //Töltsd fel 20 és 30 közé eső véletlen számokkal
            //Határozd meg a tömb legkisebb és legnagyobb elemét (a tanult programozási tételekkel)
            /*
            int[] szamok = new int[20];
            Random rnd = new Random();
            for (int i = 0; i < szamok.Length; i++)
            {
                szamok[i] = rnd.Next(20,31);
            }
            int maximum = szamok[0];
            int minimum = szamok[0];
            for (int i = 0; i < szamok.Length; i++)
            {
                if (szamok[i] > maximum)
                {
                    maximum = szamok[i];
                }
                if (szamok[i] < minimum)
                {
                    minimum = szamok[i];
                }
            }
            Console.WriteLine($"A tömb maximuma: {maximum}");
            Console.WriteLine($"A tömb minimuma: {minimum}");
            */

            // Készíts egy szövegeket tartalmazó hét elemű tömböt. Állapítsd meg hány olyan szöveg van a tömbben, amiben van u betű!

            string[] szavak = new string[] { "kutya", "autó", "repülő", "óra", "póló", "táska", "monitor" };
            int u = 0;
            for (int i = 0; i < szavak.Length; i++)
            {
                if (szavak[i].Contains("u") || szavak[i].Contains("U"))
                {
                    u++;
                }
            }
            Console.WriteLine($"Az u betűt tartalmazó szavak száma:{u}");
            }
        }
    }

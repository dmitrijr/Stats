
using System.ComponentModel;
using System.Text.RegularExpressions;

namespace Stats
{
    internal class Program
    {
        /*
        Sugeneruokite 1000 elementų masyvą su atsitiktiniais reikšmėmis (reikšmės nuo 1 iki
        100). Sugrupuokite juos į grupes po 10 (1–10, 11–20, … 91–100) ir parodykite kiek
        procentaliai kiekvienai grupei priklauso elementų (2 tšk). Pvz.:
        1-10 -> 12%
        11-20 -> 3%
        ir .t.t
        */

        private const int Count = 1000;
        private const int MinValue = 1;
        private const int MaxValue = 100;
        private const int GroupCount = 10;


        static void Main(string[] args)
        {
            var array = GenerateArray(Count, MinValue, MaxValue);
            Print(array);

            Console.WriteLine();
            Console.WriteLine("=============");

            var frequency = new int[GroupCount];

            for (int i = 0; i < array.Length; i++)
            {
                var index = (array[i] - 1) / 10;
                frequency[index]++;
            }

            for (int i = 0; i < frequency.Length; i++)
            {
                var from = i * 10 + 1;
                var to = from + 9;
                var percents = GetPercents(frequency[i], Count);
                Console.WriteLine($"{from}-{to} -> {Math.Round(percents, 2)}%");
            }
        }

        private static double GetPercents(double value, double count)
        {
            return value / count * 100.0;
        }

        private static void Print(int[] array)
        {
            for (int i = 0; i < array.Length; i++)
            {
                Console.Write($"{array[i]} ");
            }
        }

        private static int[] GenerateArray(int count, int minValue, int maxValue)
        {
            if (count <= 0 || minValue > maxValue)
                return null;

            var random = new Random();
            var array = new int[count];

            for (int i = 0; i < count; i++)
            {
                array[i] = random.Next(minValue, maxValue + 1);
            }

            return array;
        }
    }
}
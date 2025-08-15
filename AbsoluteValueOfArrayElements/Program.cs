using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbsoluteValueOfArrayElements
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите длину массива для замены на абслаютные значения");
            int n = int.Parse(Console.ReadLine());

            int[] array = new int[n];
            for(int i = 0; i < n; i++)
            {
                Console.WriteLine($"array({i})");
                array[i] = int.Parse(Console.ReadLine());
            }

            for (int i = 0; i < n; i++)
            {
                array[i] = array[i] < 0 ? -array[i] : array[i];
            }
            Console.WriteLine(string.Join(" ", array));
        }
    }
}

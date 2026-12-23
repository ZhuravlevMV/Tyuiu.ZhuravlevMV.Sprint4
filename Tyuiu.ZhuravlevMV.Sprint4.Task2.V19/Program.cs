using System;
using Tyuiu.ZhuravlevMV.Sprint4.Task2.V19.Lib;
namespace Tyuiu.ZhuravlevMV.Sprint4.Task2.V19
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #4 | Выполнил: Журавлев М. В. | ИБКСб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Tyuiu.ZhuravlevMV.Sprint4.Task2.V19 | Журавлев М. В. | ИБКСб-26-1");
            Console.WriteLine("***************************************************************************");
            Random r = new Random(); int[] a = new int[14]; for (int i = 0; i < 14; i++) a[i] = r.Next(4, 10); Console.WriteLine(ds.Calculate(a));
            Console.ReadKey();
        }
    }
}

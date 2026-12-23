using System;
using Tyuiu.ZhuravlevMV.Sprint4.Task1.V13.Lib;
namespace Tyuiu.ZhuravlevMV.Sprint4.Task1.V13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #4 | Выполнил: Журавлев М. В. | ИБКСб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Tyuiu.ZhuravlevMV.Sprint4.Task1.V13 | Журавлев М. В. | ИБКСб-26-1");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine(ds.Calculate(new int[] { 8, 1, 5, 4, 2, 1, 2, 7, 6, 1 }));
            Console.ReadKey();
        }
    }
}

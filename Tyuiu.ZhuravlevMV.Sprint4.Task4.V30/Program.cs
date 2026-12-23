using System;
using Tyuiu.ZhuravlevMV.Sprint4.Task4.V30.Lib;
namespace Tyuiu.ZhuravlevMV.Sprint4.Task4.V30
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #4 | Выполнил: Журавлев М. В. | ИБКСб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Tyuiu.ZhuravlevMV.Sprint4.Task4.V30 | Журавлев М. В. | ИБКСб-26-1");
            Console.WriteLine("***************************************************************************");
            int[,] m = { { 3, 4, 6, 6, 5 }, { 6, 7, 6, 3, 5 }, { 5, 3, 5, 7, 6 }, { 6, 4, 7, 6, 6 }, { 7, 4, 3, 4, 5 } }; var r = ds.Calculate(m); Console.WriteLine(r.Length);
            Console.ReadKey();
        }
    }
}

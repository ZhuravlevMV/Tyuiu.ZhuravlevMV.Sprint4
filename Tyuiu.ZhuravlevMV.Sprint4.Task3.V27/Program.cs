using System;
using Tyuiu.ZhuravlevMV.Sprint4.Task3.V27.Lib;
namespace Tyuiu.ZhuravlevMV.Sprint4.Task3.V27
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #4 | Выполнил: Журавлев М. В. | ИБКСб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Tyuiu.ZhuravlevMV.Sprint4.Task3.V27 | Журавлев М. В. | ИБКСб-26-1");
            Console.WriteLine("***************************************************************************");
            int[,] m = { { 4, 3, 5, 5, 3 }, { 6, 7, 4, 4, 3 }, { 3, 3, 7, 3, 6 }, { 3, 4, 3, 7, 7 }, { 3, 5, 6, 3, 6 } }; Console.WriteLine(ds.Calculate(m));
            Console.ReadKey();
        }
    }
}

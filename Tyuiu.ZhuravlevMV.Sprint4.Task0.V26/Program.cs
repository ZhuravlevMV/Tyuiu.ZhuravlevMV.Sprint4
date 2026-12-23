using System;
using Tyuiu.ZhuravlevMV.Sprint4.Task0.V26.Lib;
namespace Tyuiu.ZhuravlevMV.Sprint4.Task0.V26
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #4 | Выполнил: Журавлев М. В. | ИБКСб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Tyuiu.ZhuravlevMV.Sprint4.Task0.V26 | Журавлев М. В. | ИБКСб-26-1");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine(ds.GetSumOddArrEl(new int[] { 9, 3, 7, 1, 5, 5, 3, 2, 1, 7 }));
            Console.ReadKey();
        }
    }
}

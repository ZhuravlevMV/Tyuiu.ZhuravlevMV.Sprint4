using System;
using Tyuiu.ZhuravlevMV.Sprint4.Task7.V6.Lib;
namespace Tyuiu.ZhuravlevMV.Sprint4.Task7.V6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #4 | Выполнил: Журавлев М. В. | ИБКСб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Tyuiu.ZhuravlevMV.Sprint4.Task7.V6 | Журавлев М. В. | ИБКСб-26-1");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine(ds.Calculate(3, 4, "458963214789"));
            Console.ReadKey();
        }
    }
}

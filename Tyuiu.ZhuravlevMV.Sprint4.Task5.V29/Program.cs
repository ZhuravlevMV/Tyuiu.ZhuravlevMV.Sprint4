using System;
using Tyuiu.ZhuravlevMV.Sprint4.Task5.V29.Lib;
namespace Tyuiu.ZhuravlevMV.Sprint4.Task5.V29
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #4 | Выполнил: Журавлев М. В. | ИБКСб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Tyuiu.ZhuravlevMV.Sprint4.Task5.V29 | Журавлев М. В. | ИБКСб-26-1");
            Console.WriteLine("***************************************************************************");
            Random r = new Random(); int[,] m = new int[5, 5]; for (int i = 0; i < 5; i++) for (int j = 0; j < 5; j++) m[i, j] = r.Next(-9, 10); Console.WriteLine(ds.Calculate(m));
            Console.ReadKey();
        }
    }
}

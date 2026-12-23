using System;
using Tyuiu.ZhuravlevMV.Sprint4.Task6.V24.Lib;
namespace Tyuiu.ZhuravlevMV.Sprint4.Task6.V24
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #4 | Выполнил: Журавлев М. В. | ИБКСб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Tyuiu.ZhuravlevMV.Sprint4.Task6.V24 | Журавлев М. В. | ИБКСб-26-1");
            Console.WriteLine("***************************************************************************");
            string[] arr = { "Компьютер", "Телефон", "Планшет", "Принтер", "Сканер", "Монитор", "Клавиатура" }; Console.WriteLine(string.Join(", ", ds.Calculate(arr)));
            Console.ReadKey();
        }
    }
}

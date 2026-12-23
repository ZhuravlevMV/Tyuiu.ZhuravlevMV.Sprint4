using Tyuiu.ZhuravlevMV.Sprint4.Task6.V24.Lib;
namespace Tyuiu.ZhuravlevMV.Sprint4.Task6.V24.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            string[] arr = { "Компьютер", "Телефон", "Планшет", "Принтер", "Сканер", "Монитор", "Клавиатура" };
            CollectionAssert.AreEqual(new string[] { "Компьютер", "Клавиатура" }, new DataService().Calculate(arr));
        }
    }
}

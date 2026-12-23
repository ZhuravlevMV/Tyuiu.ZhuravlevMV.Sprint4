using Tyuiu.ZhuravlevMV.Sprint4.Task2.V19.Lib;
namespace Tyuiu.ZhuravlevMV.Sprint4.Task2.V19.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate() { Assert.AreEqual(12, new DataService().Calculate(new int[] { 4, 5, 6, 7 })); }
    }
}

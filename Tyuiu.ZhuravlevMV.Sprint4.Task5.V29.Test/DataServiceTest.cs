using Tyuiu.ZhuravlevMV.Sprint4.Task5.V29.Lib;
namespace Tyuiu.ZhuravlevMV.Sprint4.Task5.V29.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate() { Assert.AreEqual(2, new DataService().Calculate(new int[,] { { -1, 5 }, { 0, 3 } })); }
    }
}

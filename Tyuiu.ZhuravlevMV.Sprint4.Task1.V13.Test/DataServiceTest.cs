using Tyuiu.ZhuravlevMV.Sprint4.Task1.V13.Lib;
namespace Tyuiu.ZhuravlevMV.Sprint4.Task1.V13.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate() { Assert.AreEqual(22, new DataService().Calculate(new int[] { 8, 1, 5, 4, 2, 1, 2, 7, 6, 1 })); }
    }
}

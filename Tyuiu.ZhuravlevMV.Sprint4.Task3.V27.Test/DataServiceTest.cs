using Tyuiu.ZhuravlevMV.Sprint4.Task3.V27.Lib;
namespace Tyuiu.ZhuravlevMV.Sprint4.Task3.V27.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            int[,] m = { { 4, 3, 5, 5, 3 }, { 6, 7, 4, 4, 3 }, { 3, 3, 7, 3, 6 }, { 3, 4, 3, 7, 7 }, { 3, 5, 6, 3, 6 } };
            Assert.AreEqual(8, new DataService().Calculate(m));
        }
    }
}

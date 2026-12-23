using Tyuiu.ZhuravlevMV.Sprint4.Task4.V30.Lib;
namespace Tyuiu.ZhuravlevMV.Sprint4.Task4.V30.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            int[,] m = { { 3, 4 }, { 6, 7 } };
            int[,] r = new DataService().Calculate(m);
            Assert.AreEqual(0, r[0, 0]);
        }
    }
}

using Tyuiu.ZhuravlevMV.Sprint4.Task7.V6.Lib;
namespace Tyuiu.ZhuravlevMV.Sprint4.Task7.V6.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate() { Assert.AreEqual(34, new DataService().Calculate(3, 4, "458963214789")); }
    }
}

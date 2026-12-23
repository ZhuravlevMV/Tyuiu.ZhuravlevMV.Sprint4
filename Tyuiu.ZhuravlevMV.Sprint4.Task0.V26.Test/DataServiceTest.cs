using Tyuiu.ZhuravlevMV.Sprint4.Task0.V26.Lib;
namespace Tyuiu.ZhuravlevMV.Sprint4.Task0.V26.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetSumOddArrEl() { Assert.AreEqual(41, new DataService().GetSumOddArrEl(new int[] { 9, 3, 7, 1, 5, 5, 3, 2, 1, 7 })); }
    }
}

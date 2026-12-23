using tyuiu.cources.programming.interfaces.Sprint4;
namespace Tyuiu.ZhuravlevMV.Sprint4.Task0.V26.Lib
{
    public class DataService : ISprint4Task0V26
    {
        public int GetSumOddArrEl(int[] array)
        {
            int s = 0;
            foreach (int x in array)
                if (x % 2 != 0) s += x;
            return s;
        }
    }
}

using tyuiu.cources.programming.interfaces.Sprint4;
namespace Tyuiu.ZhuravlevMV.Sprint4.Task7.V6.Lib
{
    public class DataService : ISprint4Task7V6
    {
        public int Calculate(int n, int m, string value)
        {
            int sum = 0;
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    int num = int.Parse(value[i * m + j].ToString());
                    if (num % 2 != 0) sum += num;
                }
            }
            return sum;
        }
    }
}

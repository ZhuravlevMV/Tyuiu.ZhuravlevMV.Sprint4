using tyuiu.cources.programming.interfaces.Sprint4;
namespace Tyuiu.ZhuravlevMV.Sprint4.Task4.V30.Lib
{
    public class DataService : ISprint4Task4V30
    {
        public int[,] Calculate(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            int[,] res = (int[,])matrix.Clone();
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    if (res[i, j] % 2 != 0) res[i, j] = 0;
            return res;
        }
    }
}

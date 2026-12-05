using System.ComponentModel.Design;
using System.Resources;
using tyuiu.cources.programming.interfaces.Sprint5;
namespace tyuiu.denisovld.sprint5.Task2.V2.Lib
{
    public class DataService : ISprint5Task2V2
    {
        public string SaveToFileTextData(int[,] matrix)
        {
            string pathe = Path.Combine(Path.GetTempPath(), "OutPutFileTask2.csv");

            FileInfo fileexists = new FileInfo(pathe);
            bool exists = fileexists.Exists;
            if (exists) { File.Delete(pathe); }

            int rows = matrix.GetLength(0);
            int cols = matrix.Length / rows;
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (matrix[i, j] < 0)
                    {
                        matrix[i, j] = 0;
                    }    
                    else
                    {
                        matrix[i, j] = 1;
                    }

                }   
            }
            string str = "";
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (j != cols - 1)
                    {
                        str = str + matrix[i, j] + ";";
                    }
                    else
                    {
                        str = str + matrix[i, j];
                    }

                }
                if (i != rows - 1)
                {
                    File.AppendAllText(pathe, str + Environment.NewLine);
                }
                else
                {
                    File.AppendAllText(pathe, str);
                }
                str = "";
            }
            return pathe;
        }
    }
}

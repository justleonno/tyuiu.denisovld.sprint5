using System.ComponentModel.Design;
using tyuiu.cources.programming.interfaces.Sprint5;
namespace tyuiu.denisovld.sprint5.Task1.V28.Lib
{
    public class DataService : ISprint5Task1V28
    {
        public string SaveToFileTextData(int startValue, int stopValue)
        {
            string pathe = Path.Combine(Path.GetTempPath(), "OutPutFileTask1.txt");

            FileInfo fileexists = new FileInfo(pathe);
            bool exists = fileexists.Exists;
            if (exists) { File.Delete(pathe); }

            double y;
            string str; 

            for (int i = startValue; i <= stopValue; i++)
            {
                if ((i - 0.7) != 0)
                {
                    y = ((Math.Cos(i) / (i - 0.7)) - Math.Sin(i) * 12 * i + 2);
                    y = Math.Round(y, 3);
                    str = Convert.ToString(y);
                    
                }
                else
                {
                    y = 0;
                    str = Convert.ToString(y);

                }
                if (i != stopValue)
                {
                    File.AppendAllText(pathe, str + Environment.NewLine);
                }
                else
                {
                    File.AppendAllText(pathe, str);
                } 
                
                    
            }
            return pathe;
        }
    }
}

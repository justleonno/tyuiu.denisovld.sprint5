using tyuiu.cources.programming.interfaces.Sprint5;
using static System.Net.Mime.MediaTypeNames;
namespace tyuiu.denisovld.sprint5.Task5.V19.Lib
{
    public class DataService : ISprint5Task5V19
    {
        public double LoadFromDataFile(string path)
        {
            string text = File.ReadAllText(path);
            string[] strs = text.Split(' ');
            double max = 0;
            double min = 10000;
            foreach (string str in strs)
            {
                if (Convert.ToDouble(str.Replace(".", ",")) < 10 && Convert.ToDouble(str.Replace(".", ",")) > -10 && Convert.ToDouble(str.Replace(".", ",")) == Math.Round(Convert.ToDouble(str.Replace(".", ",")), 0))
                {
                    if (Convert.ToDouble(str.Replace(".", ",")) > max)
                    {
                        max = Convert.ToDouble(str.Replace(".", ","));
                    }
                    if (Convert.ToDouble(str.Replace(".", ",")) < min)
                    {
                        min = Convert.ToDouble(str.Replace(".", ","));
                    }
                }    
            }
            return Math.Abs((Math.Round((min - max), 3)));
            
           
        }
    }
}

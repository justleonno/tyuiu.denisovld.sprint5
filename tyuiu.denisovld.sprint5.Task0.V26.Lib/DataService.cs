using System.IO;
using tyuiu.cources.programming.interfaces.Sprint5;
namespace tyuiu.denisovld.sprint5.Task0.V26.Lib
{
    public class DataService : ISprint5Task0V26
    {
        public string SaveToFileTextData(int x)
        {
            string pathe = Path.Combine(Directory.GetCurrentDirectory(), "OutPutFileTask0.txt");


            double f = 0.7 * Math.Pow(x, 3) + 1.52 * Math.Pow(x, 2);
            string lol = Convert.ToString(f);
            f = Math.Round(f, 3);
            File.WriteAllText(pathe, lol);
            return pathe;
        }
    }
}

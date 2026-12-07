using tyuiu.cources.programming.interfaces.Sprint5;
namespace tyuiu.denisovld.sprint5.Task4.V19.Lib
{
    public class DataService : ISprint5Task4V19
    {
        public double LoadFromDataFile(string path)
        {
            string palt = File.ReadAllText(path);
            double x = Convert.ToDouble(palt.Replace(".", ","));
            double res = Math.Pow((x / Math.Cos(x)), 2);
            res = Math.Round(res, 3);
            return res;
        }
    }
}

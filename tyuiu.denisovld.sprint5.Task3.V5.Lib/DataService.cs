using System.Text;
using tyuiu.cources.programming.interfaces.Sprint5;
namespace tyuiu.denisovld.sprint5.Task3.V5.Lib
{
    public class DataService : ISprint5Task3V5
    {
        public string SaveToFileTextData(int x)
        {
            string pathe = Path.Combine(Path.GetTempPath(), "OutPutFileTask3.bin");
            double f = Convert.ToDouble(2) * Math.Pow(x, 3) + 0.5 * Math.Pow(x, 2) - 3.5 * x + Convert.ToDouble(2);
            f = Math.Round(f, 3);

            using (BinaryWriter write = new BinaryWriter(File.Open(pathe, FileMode.OpenOrCreate), Encoding.UTF8))
            {
                write.Write(BitConverter.GetBytes(f));
            }    
            return pathe;
        }
    }
}

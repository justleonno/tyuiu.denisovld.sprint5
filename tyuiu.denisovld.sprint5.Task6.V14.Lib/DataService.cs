using tyuiu.cources.programming.interfaces.Sprint5;
namespace tyuiu.denisovld.sprint5.Task6.V14.Lib
{
    public class DataService : ISprint5Task6V14
    {
        public int LoadFromDataFile(string path)
        {
            int count = 0;
            string lol = File.ReadAllText(path);
            foreach (char line in lol)
            {
                if (char.IsPunctuation(line) == true)
                {
                    count++;
                }
            }
            return count;
        }
    }
}

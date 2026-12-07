using tyuiu.cources.programming.interfaces.Sprint5;
namespace tyuiu.denisovld.sprint5.Task7.V30.Lib
{
    public class DataService : ISprint5Task7V30
    {
        public string LoadDataAndSave(string path)
        {
            string lol = File.ReadAllText(path);
            string kek = "";
            for (int i = 0; i < lol.Length; i++)
            {   if ((i != lol.Length - 1 ) && (i != 0))
                {
                    if ((char.IsDigit(Convert.ToChar(lol[i]))) && (!char.IsDigit(Convert.ToChar(lol[i + 1]))) && (!char.IsDigit(Convert.ToChar(lol[i - 1]))))
                    {
                        kek += "9";
                    }
                    else { kek += lol[i]; }
                }
                else if (i == lol.Length - 1)
                {
                    if ((char.IsDigit(Convert.ToChar(lol[i]))) && (!char.IsDigit(Convert.ToChar(lol[i - 1]))))
                        {
                        kek += "9";
                    }
                    else
                    {
                        kek += lol[i];
                    }
                }
                else if (i == 0)
                {
                    if ((char.IsDigit(Convert.ToChar(lol[i]))) && (!char.IsDigit(Convert.ToChar(lol[i + 1]))))
                        {
                        kek += "9";
                    }
                    else
                    {
                        kek += lol[i];
                    }
                }
            }
            return kek;
        }
    }
}
    

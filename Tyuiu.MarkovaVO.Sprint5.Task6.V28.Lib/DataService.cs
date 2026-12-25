using System.Reflection.PortableExecutable;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.MarkovaVO.Sprint5.Task6.V28.Lib
{
    public class DataService : ISprint5Task6V28
    {
        public int LoadFromDataFile(string path)
        {
            int count = 0;
            using (StreamReader reader = new StreamReader(path))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] parts = line.Split(' ');

                    for (int i = 0; i < parts.Length; i++)
                    {
                        if (int.TryParse(parts[i], out int number))
                        {
                            if (number >= 1000 && number <= 9999)
                            {
                                count += 1;
                            }
                        }
                    }
                }
            }    
            return count;
        }
    }
}

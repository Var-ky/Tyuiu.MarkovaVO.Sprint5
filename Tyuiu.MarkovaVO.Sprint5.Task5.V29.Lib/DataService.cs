using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.MarkovaVO.Sprint5.Task5.V29.Lib
{
    public class DataService : ISprint5Task5V29
    {
        public double LoadFromDataFile(string path)
        {
            int min = 100;

            using (StreamReader reader = new StreamReader(path))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] parts = line.Split(' ');

                    foreach (string part in parts)
                    {
                        if (int.TryParse(part, out int val))
                        {
                            if (val >= 10 && val <= 99 && val < min)
                            {
                                min = val;
                            }
                        }
                    }
                }
            }
            return min;
        }
    }
}

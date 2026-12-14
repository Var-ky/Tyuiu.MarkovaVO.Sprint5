using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.MarkovaVO.Sprint5.Task1.V12.Lib
{
    public class DataService : ISprint5Task1V12
    {
        public string SaveToFileTextData(int startValue, int stopValue)
        {
            string path = Path.Combine(new string[] { Path.GetTempPath(), "OutPutFileTask0.txt" });
            
            FileInfo fileInfo = new FileInfo(path);
            bool fileExists = fileInfo.Exists;

            if (fileExists)
            {
                File.Delete(path);
            }

            double res;
            string strRes;

            for (int x = startValue; x <= stopValue; x++)
            {
                if (Math.Sin(x) - 2 == 0)
                {
                    res = 0;
                }
                else
                {
                    res = (5*x+2.5) / (Math.Sin(x) - 2) + 2;
                    res = Math.Round(res, 2);
                    strRes = Convert.ToString(res);
                    
                    if(x!= stopValue)
                    {
                        File.AppendAllText(path, strRes + Environment.NewLine);
                    }
                    else
                    {
                        File.AppendAllText(path, strRes);
                    }
                }
            }
            return path;
        }
    }
}

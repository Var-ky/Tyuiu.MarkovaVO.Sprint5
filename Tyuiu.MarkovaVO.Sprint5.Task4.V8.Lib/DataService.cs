using System.Text;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.MarkovaVO.Sprint5.Task4.V8.Lib
{
    public class DataService : ISprint5Task4V8
    {
        public double LoadFromDataFile(string path)
        {
            string strX = File.ReadAllText(path);
            double x = Convert.ToDouble(strX.Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
            double res = Math.Pow(x, 2)/ Math.Sin(x) + 3.0;
            res = Math.Round(res, 3);
            
            return res;
        }
    }
}

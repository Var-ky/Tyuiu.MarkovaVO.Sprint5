using Tyuiu.MarkovaVO.Sprint5.Task7.V14.Lib;

namespace Tyuiu.MarkovaVO.Sprint5.Task7.V14
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #5 | Выполнила: Маркова В. О | ПИНб-26-1";
            Console.WriteLine("*******************************************************************************");
            Console.WriteLine("* Спринт #5                                                                   *");
            Console.WriteLine("* Тема: Потоковый метод записи данных в бинарный файл.                        *");
            Console.WriteLine("* Задание #7                                                                 *");
            Console.WriteLine("* Вариант #14                                                                 *");
            Console.WriteLine("* Выполнила: Маркова Варвара Олеговна | ПИНб-26-1                             *");
            Console.WriteLine("*******************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                    *");
            Console.WriteLine("* Дан файл С:\\DataSprint5\\InPutDataFileTask7V14.txt (файл взять из архива   *");
            Console.WriteLine("* согласно вашему варианту. Создать папку в ручную С:\\DataSprint5\\ и        *");
            Console.WriteLine("* скопировать в неё файл) в котором есть набор символьных данных. Заменить    *");
            Console.WriteLine("* все строчные латинские буквы на заглавные.Полученный результат сохранить в файл OutPutDataFileTask7V14.txt. *");
            Console.WriteLine("*******************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                            *");
            Console.WriteLine("*******************************************************************************");

            string path = Path.Combine(new string[] { @"C:\DataSprint5", "InPutDataFileTask7V14.txt" });

            Console.WriteLine("Данные находятся в файле " + path);

            Console.WriteLine("*******************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                                  *");
            Console.WriteLine("*******************************************************************************");

            string res = ds.LoadDataAndSave(path);

            Console.WriteLine(res);
            Console.ReadKey();
        }
    }
}

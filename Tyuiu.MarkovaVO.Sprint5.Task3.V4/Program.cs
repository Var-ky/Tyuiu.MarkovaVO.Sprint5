using Tyuiu.MarkovaVO.Sprint5.Task3.V4.Lib;

namespace Tyuiu.MarkovaVO.Sprint5.Task3.V4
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
            Console.WriteLine("* Задание #3                                                                  *");
            Console.WriteLine("* Вариант #4                                                                  *");
            Console.WriteLine("* Выполнила: Маркова Варвара Олеговна | ПИНб-26-1                             *");
            Console.WriteLine("*******************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                    *");
            Console.WriteLine("* Дана функция y = ln ((x+1)/(x+2)) вычислить его значение при x = 3,         *");
            Console.WriteLine("* результат сохранить в бинарный файл OutPutFileTask3.bin и вывести на        *");
            Console.WriteLine("* консоль. Округлить до трёх знаков после запятой.                            *");
            Console.WriteLine("*                                                                             *");
            Console.WriteLine("*******************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                            *");
            Console.WriteLine("*******************************************************************************");

            double x = 3;

            Console.WriteLine("x = " + x);

            Console.WriteLine("*******************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                                  *");
            Console.WriteLine("*******************************************************************************");

            string res = ds.SaveToFileTextData(x);

            Console.WriteLine("Файл: " + res);
            Console.WriteLine("Создан");
            Console.ReadKey();
        }
    }
}

using Tyuiu.MarkovaVO.Sprint5.Task1.V12.Lib;

namespace Tyuiu.MarkovaVO.Sprint5.Task1.V12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #5 | Выполнила: Маркова В. О | ПИНб-26-1";
            Console.WriteLine("*******************************************************************************");
            Console.WriteLine("* Спринт #5                                                                   *");
            Console.WriteLine("* Тема: Класс File. Запись набора данных в текстовый файл.                    *");
            Console.WriteLine("* Задание #1                                                                  *");
            Console.WriteLine("* Вариант #12                                                                 *");
            Console.WriteLine("* Выполнила: Маркова Варвара Олеговна | ПИНб-26-1                             *");
            Console.WriteLine("*******************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                    *");
            Console.WriteLine("* Дана функция F(x)=(5x+2.5)/(sin(x)-2)+2 на заданном диапозоне [-5;5] с      *");
            Console.WriteLine("* шагом 1 , Произвести проверку деления на ноль. При делении на ноль вернуть  *");
            Console.WriteLine("* значение 0. Результат сохранить в файл OutPutFileTask1.txt и вывести на     *");
            Console.WriteLine("* консоль в таблицу. Значения округлить до двух знаков после запятой.         *");
            Console.WriteLine("*******************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                            *");
            Console.WriteLine("*******************************************************************************");

            int startValue = -5;
            int stopValue = 5;

            Console.WriteLine($"Диапозон [{startValue} {stopValue}]");

            Console.WriteLine("*******************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                                  *");
            Console.WriteLine("*******************************************************************************");
            
            string res = ds.SaveToFileTextData(startValue, stopValue);

            Console.WriteLine("Файл: " + res);
            Console.WriteLine("Создан");
            Console.ReadKey();
        }
    }
}

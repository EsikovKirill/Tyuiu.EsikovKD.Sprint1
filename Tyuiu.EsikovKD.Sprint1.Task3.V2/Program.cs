using System;

using Tyuiu.EsikovKD.Sprint1.Task3.V2.Lib;

namespace Tyuiu.EsikovKD.Sprint1.Task3.V2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Спринт #1 | Выполнил: Есиков К. Д. | ИБКСб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #1                                                               *");
            Console.WriteLine("* Тема: Создания итогового решения по спринту                             *");
            Console.WriteLine("* Задание #3                                                              *");
            Console.WriteLine("* Вариант #2                                                              *");
            Console.WriteLine("* Выполнил: Есиков Кирилл Дмитриевич | ИБКСб-26-1                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Напишите программу вычисления стоимости покупки, состоящей из           *");
            Console.WriteLine("* нескольких тетрадей и карандашей. Пользователь вводит данные о          *");
            Console.WriteLine("* каждой составляющей покупки в отдельной строке: сначала цену,           *");
            Console.WriteLine("* затем количество. Ответ округлите до 3 знаков после запятой.            *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            Console.Write("Цена тетради = ");
            double priceNotebook = Convert.ToDouble(Console.ReadLine());
            Console.Write("Количество тетрадей = ");
            int countNotebook = Convert.ToInt32(Console.ReadLine());
            Console.Write("Цена карандаша = ");
            double pricePencil = Convert.ToDouble(Console.ReadLine());
            Console.Write("Количество карандашей = ");
            int countPencil = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            DataService ds = new DataService();
            Console.WriteLine("Стоимость покупки = " + ds.PurchaseAmount(priceNotebook, countNotebook, pricePencil, countPencil));

            Console.ReadKey();
        }
    }
}
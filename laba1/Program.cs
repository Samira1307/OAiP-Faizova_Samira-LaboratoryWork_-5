using System;

//Создать класс Goods(товар). В классе должны быть
//представлены поля: наименование товара, дата оформления, цена товара,
//количество единиц товара, номер накладной, по которой товар поступил на
//склад. Реализовать методы изменения цены товара, изменения количества
//товара (увеличения и уменьшения), вычисления стоимости товара. Должен
//быть метод для отображения стоимости товара в виде строки.
namespace laba1
{
    class Program
    {
        static void Main(string[] args)
        {
            Goods good1 = new Goods();
            Console.WriteLine(good1.TotalSumDouble());
            Console.WriteLine(good1.TotalSumString());
            good1.IncreaseCount(1);
            good1.DecreaseCount(5);

        }
    }
}
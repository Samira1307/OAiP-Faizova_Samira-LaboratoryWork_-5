using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba1
{
    public class Goods
    {
        private string name;
        private string date;
        private int invoice;
        private double price;
        private int count;
        public Goods(string name = "Товар №1", string date = "01.01.2001", double price = 1.00, int count = 1, int invoice = 123456)
        {
            this.name = name;
            this.date = date;
            this.price = price;
            this.count = count;
            this.invoice = invoice;
        }

        public string SetPrice(double price)
        {

            this.price = price;
            return ($"Новая цена товара: {this.price} $");
        }

        public double TotalSumDouble()
        {
            double sum = price * count;
            return sum;
        }

        public string TotalSumString()
        {
            string sum = Convert.ToString(price * count);
            return ($"Сумма покупки составила {sum} $");
        }

        public void IncreaseCount(int amount)
        {
            count += amount;
            Console.WriteLine($"Новое количество товара на складе: {count}");

        }

        public void DecreaseCount(int amount)
        {
            if (count < amount)
            { Console.WriteLine("Недостаточно товаров на складе!"); }
            else
            {
                count -= amount;
                Console.WriteLine($"Новое количество товара на складе: {count}");
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace пр2
{
  

    public class ProductOutOfStockException : Exception
    {
        public string ProductName { get; }
        public int AvailableQuantity { get; }

        public ProductOutOfStockException(string productName, int availableQuantity)
            : base($"Товар \"{productName}\" закончился! Осталось: {availableQuantity}")
        {
            ProductName = productName;
            AvailableQuantity = availableQuantity;
        }
    }

    public class OnlineShop
    {
        private Dictionary<string, int> products;

        public OnlineShop()
        {
            products = new Dictionary<string, int>
        {
            {"iPhone", 0},
            {"Samsung", 5},
            {"Xiaomi", 10},
            {"Nokia", 3}
        };
        }

        public void Buy(string product, int quantity)
        {
            if (!products.ContainsKey(product))
            {
                throw new ProductOutOfStockException(product, 0);
            }

            if (products[product] < quantity)
            {
                throw new ProductOutOfStockException(product, products[product]);
            }

            products[product] -= quantity;
            Console.WriteLine($"Куплено {quantity} шт. товара \"{product}\". Осталось: {products[product]}");
        }
    }

    class Program
    {
        static void Main()
        {
            OnlineShop shop = new OnlineShop();

            Console.WriteLine("Покупаем iPhone - 2шт");
            try
            {
                shop.Buy("iPhone", 2);
            }
            catch (ProductOutOfStockException e)
            {
                Console.WriteLine($"Ошибка: {e.Message}");
            }

            Console.WriteLine("\nПокупаем Samsung - 3шт");
            try
            {
                shop.Buy("Samsung", 3);
            }
            catch (ProductOutOfStockException e)
            {
                Console.WriteLine($"Ошибка: {e.Message}");
            }

            Console.WriteLine("\nПокупаем Nokia - 5шт");
            try
            {
                shop.Buy("Nokia", 5);
            }
            catch (ProductOutOfStockException e)
            {
                Console.WriteLine($"Ошибка: {e.Message}");
            }
        }
    }
}

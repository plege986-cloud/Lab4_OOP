using System;

namespace Lab4_OOP
{
    struct Product
    {
        public string Name;
        public int Price;
        public int Quantity;

        public Product(string name, int price, int quantity)
        {
            Name = name;
            Price = price;
            Quantity = quantity;
        }
    }

    class Customer
    {
        public int CardNumber;
        public int Money;
        public int Purchased;
        public int Spent;

        public Customer(int cardNumber, int money)
        {
            CardNumber = cardNumber;
            Money = money;
            Purchased = 0;
            Spent = 0;
        }
    }

    class Shop
    {
        public int Profit = 0;

        public Product[] Products =
        {
            new Product("Хліб", 35, 50),
            new Product("Молоко", 50, 40),
            new Product("Сир", 120, 30),
            new Product("Яблука", 45, 50),
            new Product("Шоколад", 80, 35),
            new Product("Кава", 250, 25),
            new Product("Чай", 100, 30),
            new Product("Сік", 65, 40)
        };

        public bool Buy(Customer customer, int index)
        {
            if (Products[index].Quantity <= 0 ||
                customer.Money < Products[index].Price)
            {
                return false;
            }

            int price = Products[index].Price;

            Products[index].Quantity--;
            customer.Money -= price;
            customer.Purchased++;
            customer.Spent += price;
            Profit += price;

            return true;
        }

        public int FindProduct(Customer customer, Random rnd)
        {
            int[] available = new int[Products.Length];
            int count = 0;

            for (int i = 0; i < Products.Length; i++)
            {
                if (Products[i].Quantity > 0 &&
                    Products[i].Price <= customer.Money)
                {
                    available[count] = i;
                    count++;
                }
            }

            if (count == 0)
                return -1;

            return available[rnd.Next(count)];
        }
    }

    internal class Class1
    {
        public static void Run()
        {
            Random rnd = new Random();
            Shop shop = new Shop();

            Console.Write("Введіть кількість покупців: ");

            if (!int.TryParse(Console.ReadLine(), out int count)
                || count < 1 || count > 1000)
            {
                Console.WriteLine("Введіть число від 1 до 1000!");
                return;
            }

            Customer[] customers = new Customer[count];
            bool[] usedCards = new bool[1001];

            for (int i = 0; i < count; i++)
            {
                int card;

                do
                {
                    card = rnd.Next(1, 1001);
                }
                while (usedCards[card]);

                usedCards[card] = true;

                customers[i] = new Customer(
                    card, rnd.Next(1000, 10001));

                Console.WriteLine(
                    $"Картка №{card}, баланс: " +
                    $"{customers[i].Money} грн");
            }

            bool purchases;

            do
            {
                purchases = false;

                foreach (Customer customer in customers)
                {
                    int index = shop.FindProduct(customer, rnd);

                    if (index != -1 && shop.Buy(customer, index))
                    {
                        purchases = true;
                    }
                }
            }
            while (purchases);

            Customer maxProducts = customers[0];
            Customer maxSpent = customers[0];

            Console.WriteLine("\n===== Результати покупців =====");

            foreach (Customer customer in customers)
            {
                Console.WriteLine(
                    $"Картка №{customer.CardNumber}: " +
                    $"товарів — {customer.Purchased}, " +
                    $"витрачено — {customer.Spent} грн, " +
                    $"залишок — {customer.Money} грн");

                if (customer.Purchased > maxProducts.Purchased)
                    maxProducts = customer;

                if (customer.Spent > maxSpent.Spent)
                    maxSpent = customer;
            }

            Console.WriteLine("\n===== Залишки товарів =====");

            foreach (Product product in shop.Products)
            {
                Console.WriteLine(
                    $"{product.Name}: {product.Quantity} шт.");
            }

            Console.WriteLine("\n===== Підсумки магазину =====");
            Console.WriteLine($"Прибуток: {shop.Profit} грн");

            Console.WriteLine(
                $"Найбільше товарів купив покупець " +
                $"№{maxProducts.CardNumber}: " +
                $"{maxProducts.Purchased} шт.");

            Console.WriteLine(
                $"Найбільше грошей витратив покупець " +
                $"№{maxSpent.CardNumber}: " +
                $"{maxSpent.Spent} грн");
        }
    }
}
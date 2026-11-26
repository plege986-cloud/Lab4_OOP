using System;

namespace Lab4_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            while (true)
            {
                Console.WriteLine("\nЛабораторна робота 4");
                Console.WriteLine("1. Симуляція магазину");
                Console.WriteLine("2. Соціальна мережа");
                Console.WriteLine("0. Вихід");
                Console.Write("Оберіть завдання: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        Class1.Run();
                        break;
                    case "2":
                        Class2.Run();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Невірний вибір!");
                        break;
                }
            }
        }
    }
}
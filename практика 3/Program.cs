using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace практика_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int coffee = 10;
            int milk = 5;
            int sugar = 15;

            bool exit = false;

            while (!exit)
            {
                Console.WriteLine("КОФЕМАШИНА");
                Console.WriteLine("1. Эспрессо");
                Console.WriteLine("2. Латте");
                Console.WriteLine("3. Капучино");
                Console.WriteLine("4. Добавить сахар");
                Console.WriteLine("5. Показать остатки");
                Console.WriteLine("6. Заправить кофемашину");
                Console.WriteLine("7. Выход");
                Console.Write("Выберите действие: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        coffee = espresso(coffee, milk, sugar);
                        break;
                    case "2":
                        coffee = latte(coffee, milk, sugar);
                        break;
                    case "3":
                        coffee = capuchino(coffee, milk, sugar);
                        break;
                    case "4":
                        sugar = caxar(sugar);
                        break;
                    case "5":
                        resursa(coffee, milk, sugar);
                        break;
                    case "6":
                        int[] resources = RefillMachine();
                        coffee = resources[0];
                        milk = resources[1];
                        sugar = resources[2];
                        break;
                    case "7":
                        exit = true;
                        Console.WriteLine("До свидания!");
                        break;
                    default:
                        Console.WriteLine("Неверный выбор. Попробуйте снова.");
                        break;
                }
            }
        }
        static bool AskForSugar()
        {
            Console.Write("Добавить сахар? (да/нет): ");
            string answer = Console.ReadLine().ToLower();
            return answer == "да";
        }
        static int caxar(int sugar)
        {
            Console.WriteLine("Добавляем сахар");

            if (sugar >= 1)
            {
                sugar--;
                Console.WriteLine("Сахар добавлен.");
                Console.WriteLine($"Осталось сахара: {sugar}");
            }
            else
            {
                Console.WriteLine("Сахар закончился. Заправьте кофемашину.");
            }
            return sugar;
        }
        static bool CheckResources(int coffee, int milk, int sugar,
                             int needCoffee, int needMilk, int needSugar)
        {
            bool zapas = true;

            if (coffee < needCoffee)
            {
                Console.WriteLine("Недостаточно кофе.");
                zapas = false;
            }

            if (milk < needMilk)
            {
                Console.WriteLine("Недостаточно молока.");
                zapas = false;
            }

            if (sugar < needSugar)
            {
                Console.WriteLine("Недостаточно сахара.");
                zapas = false;
            }

            if (!zapas)
            {
                Console.WriteLine("Приготовление невозможно!");
            }

            return zapas;
        }
        static void resursa(int coffee, int milk, int sugar)
        {
            Console.WriteLine("Запасы");
            Console.WriteLine($"Кофе: {coffee} порций");
            Console.WriteLine($"Молоко: {milk} порций");
            Console.WriteLine($"Сахар: {sugar} порций");
        }
        static int[] RefillMachine()
        {
            Console.WriteLine("Заправка кофемашины");

            int coffee = 10;
            int milk = 5;
            int sugar = 15;

            Console.WriteLine("Кофемашина заправлена.");

            return new int[] { coffee, milk, sugar };
        }
        static int espresso(int coffee, int milk, int sugar)
        {
            if (!CheckResources(coffee, milk, sugar, 1, 0, 0))
                return coffee;
            bool addSugar = AskForSugar();
            if (addSugar && sugar < 1)
            {
                Console.WriteLine("Недостаточно сахара. Готовим без сахара.");
                addSugar = false;
            }
            int sugarToUse = addSugar ? 1 : 0;
            Console.WriteLine("Использовано ресурсов:");
            Console.WriteLine($"  Кофе: 1 порция");
            Console.WriteLine($"  Молоко: 0 порций");
            Console.WriteLine($"  Сахар: {sugarToUse} порция(ий)");
            coffee -= 1;

            Console.WriteLine($"Эспрессо {(addSugar ? "с сахаром" : "без сахара")} готов!");

            return coffee;
        }
        static int latte(int coffee, int milk, int sugar)
        {
            if (!CheckResources(coffee, milk, sugar, 1, 2, 0))
                return coffee;
            bool addSugar = AskForSugar();
            if (addSugar && sugar < 1)
            {
                Console.WriteLine("Недостаточно сахара! Готовим без сахара.");
                addSugar = false;
            }
            int sugarToUse = addSugar ? 1 : 0;
            Console.WriteLine("Использовано ресурсов:");
            Console.WriteLine($"  Кофе: 1 порция");
            Console.WriteLine($"  Молоко: 2 порции");
            Console.WriteLine($"  Сахар: {sugarToUse} порция(ий)");
            coffee -= 1;
            Console.WriteLine($"Латте {(addSugar ? "с сахаром" : "без сахара")} готов");
            return coffee;
        }
        static int capuchino(int coffee, int milk, int sugar)
        {
            if (!CheckResources(coffee, milk, sugar, 1, 1, 0))
                return coffee;
            bool addSugar = AskForSugar();
            if (addSugar && sugar < 1)
            {
                Console.WriteLine("Недостаточно сахара! Готовим без сахара.");
                addSugar = false;
            }
            int sugarToUse = addSugar ? 1 : 0;
            Console.WriteLine("Использовано ресурсов:");
            Console.WriteLine($"  Кофе: 1 порция");
            Console.WriteLine($"  Молоко: 1 порция");
            Console.WriteLine($"  Сахар: {sugarToUse} порция(ий)");
            coffee -= 1;
            Console.WriteLine($"Капучино {(addSugar ? "с сахаром" : "без сахара")} готов!");
            return coffee;
        }
    }
}
}

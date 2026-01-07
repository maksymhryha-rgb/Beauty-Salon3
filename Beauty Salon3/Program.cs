using System;

struct Service
{
    public string Name;
    public double Price;
    public int Quantity;
    public string Category;

    public Service(string name, double price, int quantity, string category)
    {
        Name = name;
        Price = price;
        Quantity = quantity;
        Category = category;
    }

    public void Display()
    {
        Console.WriteLine($"{Name,-15} | {Category,-10} | {Price,6} грн | Кількість: {Quantity}");
    }
}

class BeautySalonLab3
{
    static Service[] services = new Service[5];
    static int serviceCount = 0;

    static void Main()
    {
        Console.Title = "Салон краси";

        if (!LoginSystem())
            return;

        bool exit = false;
        while (!exit)
        {
            ShowMenu();
            Console.Write("Ваш вибір: ");

            try
            {
                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        InputServices();
                        break;
                    case 2:
                        ShowServices();
                        break;
                    case 3:
                        ShowStatistics();
                        break;
                    case 0:
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Невірний пункт меню!");
                        break;
                }
            }
            catch
            {
                Console.WriteLine("Помилка введення!");
            }
        }

        Console.WriteLine("Програма завершена.");
    }

    // СИСТЕМА ВХОДУ 
    static bool LoginSystem()
    {
        const string correctLogin = "admin";
        const string correctPassword = "1234";
        int attempts = 3;

        do
        {
            Console.Write("Логін: ");
            string login = Console.ReadLine();
            Console.Write("Пароль: ");
            string password = Console.ReadLine();

            if (login == correctLogin && password == correctPassword)
            {
                Console.WriteLine("Доступ дозволено.");
                return true;
            }

            attempts--;
            Console.WriteLine($"Невірні дані! Залишилось спроб: {attempts}");

        } while (attempts > 0);

        Console.WriteLine("Доступ заборонено.");
        return false;
    }

    //ГОЛОВНЕ МЕНЮ 
    static void ShowMenu()
    {
        Console.WriteLine("\n=== ГОЛОВНЕ МЕНЮ ===");
        Console.WriteLine("1. Ввести послуги");
        Console.WriteLine("2. Переглянути послуги");
        Console.WriteLine("3. Статистика");
        Console.WriteLine("0. Вихід");
    }

    // ВВЕДЕННЯ ДАНИХ 
    static void InputServices()
    {
        serviceCount = 0;

        for (int i = 0; i < services.Length; i++)
        {
            try
            {
                Console.Write($"\nНазва послуги {i + 1}: ");
                string name = Console.ReadLine();

                Console.Write("Категорія: ");
                string category = Console.ReadLine();

                Console.Write("Ціна: ");
                double price = double.Parse(Console.ReadLine());
                if (price <= 0)
                    continue;

                Console.Write("Кількість: ");
                int quantity = int.Parse(Console.ReadLine());

                services[serviceCount++] = new Service(name, price, quantity, category);
            }
            catch
            {
                Console.WriteLine("Помилка введення. Повторіть.");
                i--;
            }
        }
    }

    // ВИВЕДЕННЯ ДАНИХ
    static void ShowServices()
    {
        Console.WriteLine("\n=== СПИСОК ПОСЛУГ ===");

        for (int i = 0; i < serviceCount; i++)
            services[i].Display();
    }

    // СТАТИСТИКА 
    static void ShowStatistics()
    {
        double totalSum = 0;
        double minPrice = double.MaxValue;
        double maxPrice = double.MinValue;
        string cheapest = "";
        string expensive = "";
        int expensiveCount = 0;

        for (int i = 0; i < serviceCount; i++)
        {
            double price = services[i].Price;
            int qty = services[i].Quantity;

            totalSum += price * qty;

            if (price > 500)
                expensiveCount++;

            if (price < minPrice)
            {
                minPrice = price;
                cheapest = services[i].Name;
            }

            if (price > maxPrice)
            {
                maxPrice = price;
                expensive = services[i].Name;
            }
        }

        double average = serviceCount > 0 ? totalSum / serviceCount : 0;

        Console.WriteLine("\n=== СТАТИСТИКА ===");
        Console.WriteLine($"Загальна сума: {totalSum} грн");
        Console.WriteLine($"Середня вартість: {average:F2} грн");
        Console.WriteLine($"Послуг дорожче 500 грн: {expensiveCount}");
        Console.WriteLine($"Найдешевша послуга: {cheapest} ({minPrice} грн)");
        Console.WriteLine($"Найдорожча послуга: {expensive} ({maxPrice} грн)");
    }
}


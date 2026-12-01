using System;
using System.Collections.Generic;

class Product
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

    public bool IsAvailable()
    {
        return Quantity > 0;
    }
}

class Customer
{
    public int CardNumber;
    public int Money;
    public int ItemsBought;
    public int MoneySpent;

    public Customer(Random rnd)
    {
        CardNumber = rnd.Next(1, 1001);   // 1..1000
        Money = rnd.Next(1000, 10001);    // 1000..10000
    }

    public bool CanAfford(Product p)
    {
        return Money >= p.Price;
    }
}

// Структура для підсумкового звіту
struct ShopReport
{
    public int Profit;
    public int TopBuyerCard;
    public int TopBuyerItems;
    public int TopSpenderCard;
    public int TopSpenderMoney;
}

class Shop
{
    public List<Product> Products = new List<Product>();
    public int Profit = 0;

    public Shop(Random rnd)
    {
        Products.Add(new Product("Молоко", 40, rnd.Next(5, 16)));
        Products.Add(new Product("Яйця", 60, rnd.Next(5, 16)));
        Products.Add(new Product("Шоколад", 80, rnd.Next(5, 16)));
        Products.Add(new Product("Олія", 95, rnd.Next(5, 16)));
        Products.Add(new Product("Сир", 150, rnd.Next(5, 16)));
        Products.Add(new Product("Кава", 250, rnd.Next(5, 16)));
        Products.Add(new Product("М'ясо", 300, rnd.Next(5, 16)));
    }

    // Товари, які є в наявності і які покупець може дозволити собі
    public List<Product> GetAffordableProducts(Customer c)
    {
        List<Product> result = new List<Product>();
        foreach (Product p in Products)
        {
            if (p.IsAvailable() && c.CanAfford(p))
                result.Add(p);
        }
        return result;
    }

    // Продаж: пункт 6 завдання
    public void Sell(Customer c, Product p)
    {
        p.Quantity--;
        c.Money -= p.Price;
        c.MoneySpent += p.Price;
        c.ItemsBought++;
        Profit += p.Price;
    }

    // Один покупець робить одну покупку. Повертає false, якщо купити нічого не може
    public bool TryServe(Customer c, Random rnd)
    {
        List<Product> options = GetAffordableProducts(c);
        if (options.Count == 0)
            return false;

        Product chosen = options[rnd.Next(options.Count)];
        Sell(c, chosen);
        return true;
    }
}

class Program
{
    static int ReadCustomerCount()
    {
        while (true)
        {
            Console.Write("Введіть кількість покупців: ");
            if (int.TryParse(Console.ReadLine(), out int n) && n > 0)
                return n;
            Console.WriteLine("Потрібно ціле число більше 0.");
        }
    }

    static List<Customer> CreateCustomers(int count, Random rnd)
    {
        List<Customer> list = new List<Customer>();
        for (int i = 0; i < count; i++)
            list.Add(new Customer(rnd));
        return list;
    }

    static void RunSimulation(Shop shop, List<Customer> customers, Random rnd)
    {
        bool someoneBought = true;
        while (someoneBought)
        {
            someoneBought = false;
            foreach (Customer c in customers)
            {
                if (shop.TryServe(c, rnd))
                    someoneBought = true;
            }
        }
    }

    static ShopReport BuildReport(Shop shop, List<Customer> customers)
    {
        ShopReport report = new ShopReport();
        report.Profit = shop.Profit;

        Customer topBuyer = customers[0];
        Customer topSpender = customers[0];
        foreach (Customer c in customers)
        {
            if (c.ItemsBought > topBuyer.ItemsBought) topBuyer = c;
            if (c.MoneySpent > topSpender.MoneySpent) topSpender = c;
        }

        report.TopBuyerCard = topBuyer.CardNumber;
        report.TopBuyerItems = topBuyer.ItemsBought;
        report.TopSpenderCard = topSpender.CardNumber;
        report.TopSpenderMoney = topSpender.MoneySpent;
        return report;
    }

    static void PrintReport(ShopReport r)
    {
        Console.WriteLine();
        Console.WriteLine("=== Підсумок ===");
        Console.WriteLine($"Прибуток магазину: {r.Profit}");
        Console.WriteLine($"Найбільше товарів купив: картка №{r.TopBuyerCard} ({r.TopBuyerItems} шт.)");
        Console.WriteLine($"Найбільше витратив: картка №{r.TopSpenderCard} ({r.TopSpenderMoney} грн)");
    }

    static void Main()
    {
        Random rnd = new Random();

        int count = ReadCustomerCount();
        Shop shop = new Shop(rnd);
        List<Customer> customers = CreateCustomers(count, rnd);

        RunSimulation(shop, customers, rnd);

        ShopReport report = BuildReport(shop, customers);
        PrintReport(report);
    }
}

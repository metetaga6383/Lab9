using System;

class InvalidPriceException : Exception
{
    public InvalidPriceException(string message) : base(message)
    {
    }
}

class Product
{
    private decimal price;

    public string Name { get; set; }

    public decimal Price
    {
        get { return price; }
        set
        {
            if (value <= 0)
            {
                throw new InvalidPriceException("Price must be positive.");
            }
            price = value;
        }
    }

    public Product(string name, decimal price)
    {
        Name = name;
        Price = price;
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("--- Question 1 ---");
        Task1();

        Console.WriteLine();

        Console.WriteLine("--- Question 2 ---");
        Task2();
    }

    static void Task1()
    {
        try
        {
            Console.Write("First number: ");
            int a = int.Parse(Console.ReadLine());

            Console.Write("Second number: ");
            int b = int.Parse(Console.ReadLine());

            Console.WriteLine("Result: " + (a / b));
        }
        catch (FormatException)
        {
            Console.WriteLine("Please enter a valid number.");
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("Cannot divide by zero.");
        }
        finally
        {
            Console.WriteLine("Done.");
        }
    }

    static void Task2()
    {
        Product product = new Product("BMW F20 118i", 1500000);
        Console.WriteLine("Product: " + product.Name + " => " + product.Price + " TL");

        try
        {
            product.Price = 1800000;
        }
        catch (InvalidPriceException ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
        Console.WriteLine("Current price: " + product.Price + " TL");
    }
}
using System;

class Product
{
    public int Id;
    public string Name;
    public decimal Price;
    public int Stock;

    public Product(int id, string name, decimal price, int stock)
    {
        Id = id;
        Name = name;

        if (price > 0)
        {
            Price = price;
        }
        else
        {
            Console.WriteLine("Xeta: qiymet 0-dan boyuk olmalidir! Qiymet 1 AZN goturuldu.");
            Price = 1;
        }

        if (stock >= 0)
        {
            Stock = stock;
        }
        else
        {
            Console.WriteLine("Xeta: stok menfi ola bilmez! Stok 0 goturuldu.");
            Stock = 0;
        }
    }

    public void Sell(int quantity)
    {
        if (quantity <= 0)
        {
            Console.WriteLine("Xeta: say 0-dan boyuk olmalidir!");
            return;
        }

        if (quantity > Stock)
        {
            Console.WriteLine("Xeta: stokda kifayet qeder mehsul yoxdur!");
            return;
        }

        Stock = Stock - quantity;
        Console.WriteLine(quantity + " eded mehsul satildi.");
    }

    public void Restock(int quantity)
    {
        if (quantity <= 0)
        {
            Console.WriteLine("Xeta: say 0-dan boyuk olmalidir!");
            return;
        }

        Stock = Stock + quantity;
        Console.WriteLine(quantity + " eded mehsul anbara elave olundu.");
    }

    public decimal CalculateTotalValue()
    {
        decimal totalValue = Price * Stock;
        return totalValue;
    }

    public void ShowInfo()
    {
        Console.WriteLine("Id: " + Id);
        Console.WriteLine("Mehsulun adi: " + Name);
        Console.WriteLine("Qiymet: " + Price + " AZN");
        Console.WriteLine("Stok: " + Stock);
        Console.WriteLine("Umumi deyer: " + CalculateTotalValue() + " AZN");
        Console.WriteLine();
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Mehsulun Id-si: ");
        int id = Convert.ToInt32(Console.ReadLine());
        Console.Write("Mehsulun adi: ");
        string name = Console.ReadLine();
        Console.Write("Qiymet: ");
        decimal price = Convert.ToDecimal(Console.ReadLine());
        Console.Write("Stok: ");
        int stock = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine();

        Product product1 = new Product(id, name, price, stock);
        product1.ShowInfo();

        Console.Write("Nece eded satilsin: ");
        int sellQuantity = Convert.ToInt32(Console.ReadLine());
        product1.Sell(sellQuantity);
        Console.Write("Anbara nece eded elave olunsun: ");
        int restockQuantity = Convert.ToInt32(Console.ReadLine());
        product1.Restock(restockQuantity);
        Console.WriteLine();

        product1.ShowInfo();

        Console.ReadLine();
    }
}

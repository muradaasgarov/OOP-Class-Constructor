using System;

class Book
{
    public string Title;
    public string Author;
    public int PageCount;
    public double Price;

  
    public Book()
    {
        Title = "Namelum";
        Author = "Namelum";
        PageCount = 0;
        Price = 0;
    }

    
    public Book(string title)
    {
        Title = title;
        Author = "Namelum";
        PageCount = 0;
        Price = 0;
    }

    
    public Book(string title, string author, int pageCount, double price)
    {
        Title = title;
        Author = author;
        PageCount = pageCount;
        Price = price;
    }

    public void ShowInfo()
    {
        Console.WriteLine("Kitabin adi: " + Title);
        Console.WriteLine("Muellif: " + Author);
        Console.WriteLine("Sehife sayi: " + PageCount);
        Console.WriteLine("Qiymet: " + Price + " AZN");
        Console.WriteLine();
    }
}

class Program
{
    static void Main(string[] args)
    {
        Book book1 = new Book();
        Book book2 = new Book("Ali ve Nino");
        Book book3 = new Book("Sefiller", "Viktor Hugo", 250, 12.5);

        book1.ShowInfo();
        book2.ShowInfo();
        book3.ShowInfo();

        Console.ReadLine();
    }
}

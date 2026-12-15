using System;

class Rectangle
{
    public int Width;
    public int Height;

    public Rectangle(int w, int h)
    {
        Width = w;
        Height = h;
    }


    public int CalculateArea()
    {
        int area = Width * Height;
        return area;
    }

    public int CalculatePerimeter()
    {
        int perimeter = 2 * (Width + Height);
        return perimeter;
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Eni daxil edin: ");
        int w = Convert.ToInt32(Console.ReadLine());
        Console.Write("Hundurluyu daxil edin: ");
        int h = Convert.ToInt32(Console.ReadLine());

        Rectangle r = new Rectangle(w ,h );

        Console.WriteLine("Sahe: " + r.CalculateArea());
        Console.WriteLine("Perimetr: " + r.CalculatePerimeter());

        Console.ReadLine();
    }
}

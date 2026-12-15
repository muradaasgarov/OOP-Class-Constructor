using System;

class Circle
{
    public double Radius;

    public Circle(double radius)
    {
        Radius = radius;
    }

    public double CalculateArea()
    {
        double area = 3.14 * Radius * Radius;
        return Math.Round(area, 2);
    }

    public double CalculateCircumference()
    {
        double circumference = 2 * 3.14 * Radius;
        return Math.Round(circumference, 2);
    }

    public void ShowInfo()
    {
        Console.WriteLine("Radius: " + Radius);
        Console.WriteLine("Sahe: " + CalculateArea());
        Console.WriteLine("Cevrenin uzunlugu: " + CalculateCircumference());
        Console.WriteLine();
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.Write("1-ci dairenin radiusu: ");
        double radius1 = Convert.ToDouble(Console.ReadLine());
        Console.Write("2-ci dairenin radiusu: ");
        double radius2 = Convert.ToDouble(Console.ReadLine());
        Console.Write("3-cu dairenin radiusu: ");
        double radius3 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine();

        Circle circle1 = new Circle(radius1);
        Circle circle2 = new Circle(radius2);
        Circle circle3 = new Circle(radius3);

        circle1.ShowInfo();
        circle2.ShowInfo();
        circle3.ShowInfo();

        Console.ReadLine();
    }
}

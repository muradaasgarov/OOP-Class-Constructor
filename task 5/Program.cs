using System;

class Employee
{
    public int Id;
    public string FullName;
    public decimal Salary;
    public string Department;

    public Employee(int id, string fullName, decimal salary, string department)
    {
        Id = id;
        FullName = fullName;
        Salary = salary;
        Department = department;
    }

    public void IncreaseSalary(decimal amount)
    {
        Salary = Salary + amount;
    }

    public decimal CalculateAnnualSalary()
    {
        decimal annualSalary = Salary * 12;
        return annualSalary;
    }

    public void ShowInfo()
    {
        Console.WriteLine("Id: " + Id);
        Console.WriteLine("Ad Soyad: " + FullName);
        Console.WriteLine("Sobe: " + Department);
        Console.WriteLine("Maas: " + Salary + " AZN");
        Console.WriteLine("Illik maas: " + CalculateAnnualSalary() + " AZN");
        Console.WriteLine();
    }
}

class Program
{
    static void Main(string[] args)
    {
        Employee emp1 = new Employee(1, "Aysel Mammadova", 1200, "IT");
        Employee emp2 = new Employee(2, "Rauf Aliyev", 900, "Muhasibatliq");
        Employee emp3 = new Employee(3, "Nigar Hasanova", 1500, "Satis");

        emp1.IncreaseSalary(300);
        emp2.IncreaseSalary(150);
        emp3.IncreaseSalary(200);

        emp1.ShowInfo();
        emp2.ShowInfo();
        emp3.ShowInfo();

        Console.ReadLine();
    }
}

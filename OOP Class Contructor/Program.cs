#region Task1

Student student1 = new Student("Murad", "Esgerov", 22, "SE201");
Student student2 = new Student("Elizaman", "Bayramov", 20, "SE201");
Student student3 = new Student("Akif", "Babazade", 33, "SE201");

student1.PrintInfo();
student2.PrintInfo();
student3.PrintInfo();

Console.WriteLine("Enter your first name:");
string firstName = Console.ReadLine();
Console.WriteLine("Enter your last name:");
string lastName = Console.ReadLine();
Console.WriteLine("Enter your age:");
int age = int.Parse(Console.ReadLine());
Console.WriteLine("Enter your group name:");
string groupName = Console.ReadLine();

Student student4 = new Student(firstName, lastName, age, groupName);
student4.PrintInfo();

internal class Student

{
    public string Name;
    public string LastName;
    public int Age;
    public string Groupname;

    public Student(string firstName, string lastName, int age, string groupName)
    {
        Name = firstName;
        LastName = lastName;
        Age = age;
        Groupname = groupName;
    }
    public void PrintInfo()
    {
        Console.WriteLine($"Name: {Name}, Last Name: {LastName}, Age: {Age}, Group Name: {Groupname}");
    }
}
#endregion

#region Task2
public class Car
{
    public string Brand;
    public string Model;
    public int Year;
    public string Color;
    public int Speed;

    public Car(string brand, string model, string color, int year, int speed)
    {
        Brand = brand;
        Model = model;
        Color = color;
        Year = year;
        Speed = speed;
    }
    public void Start()
    {
        Console.WriteLine($"{Brand} {Model} işə düşdü.");
    }

    public void Stop()
    {
        Console.WriteLine($"{Brand} {Model} dayandı.");
    }

    public void ShowInfo()
    {
        Console.WriteLine($"Marka: {Brand}, Model: {Model}, Rəng: {Color}, İl: {Year}, Sürət: {Speed} km/s");
    }
}
#endregion

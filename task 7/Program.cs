using System;

class BankAccount
{
    public string AccountNumber;
    public string OwnerName;
    public decimal Balance;

    public BankAccount(string accountNumber, string ownerName, decimal balance)
    {
        AccountNumber = accountNumber;
        OwnerName = ownerName;
        Balance = balance;
    }

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Xeta: menfi ve ya sifir mebleg qebul edilmir!");
            return;
        }

        Balance = Balance + amount;
        Console.WriteLine(amount + " AZN hesaba elave olundu.");
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Xeta: menfi ve ya sifir mebleg qebul edilmir!");
            return;
        }

        if (amount > Balance)
        {
            Console.WriteLine("Xeta: balansda kifayet qeder pul yoxdur!");
            return;
        }

        Balance = Balance - amount;
        Console.WriteLine(amount + " AZN hesabdan cixarildi.");
    }

    public void ShowBalance()
    {
        Console.WriteLine("Hesab nomresi: " + AccountNumber);
        Console.WriteLine("Sahibi: " + OwnerName);
        Console.WriteLine("Balans: " + Balance + " AZN");
        Console.WriteLine();
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.Write("1-ci hesabin nomresi: ");
        string number1 = Console.ReadLine();
        Console.Write("Sahibi: ");
        string owner1 = Console.ReadLine();
        Console.Write("Balans: ");
        decimal balance1 = Convert.ToDecimal(Console.ReadLine());
        Console.WriteLine();

        Console.Write("2-ci hesabin nomresi: ");
        string number2 = Console.ReadLine();
        Console.Write("Sahibi: ");
        string owner2 = Console.ReadLine();
        Console.Write("Balans: ");
        decimal balance2 = Convert.ToDecimal(Console.ReadLine());
        Console.WriteLine();

        BankAccount account1 = new BankAccount(number1, owner1, balance1);
        BankAccount account2 = new BankAccount(number2, owner2, balance2);

        Console.Write("1-ci hesaba ne qeder pul qoyulsun: ");
        decimal deposit1 = Convert.ToDecimal(Console.ReadLine());
        account1.Deposit(deposit1);
        Console.Write("1-ci hesabdan ne qeder pul cixarilsin: ");
        decimal withdraw1 = Convert.ToDecimal(Console.ReadLine());
        account1.Withdraw(withdraw1);
        Console.WriteLine();

        Console.Write("2-ci hesaba ne qeder pul qoyulsun: ");
        decimal deposit2 = Convert.ToDecimal(Console.ReadLine());
        account2.Deposit(deposit2);
        Console.Write("2-ci hesabdan ne qeder pul cixarilsin: ");
        decimal withdraw2 = Convert.ToDecimal(Console.ReadLine());
        account2.Withdraw(withdraw2);
        Console.WriteLine();

        account1.ShowBalance();
        account2.ShowBalance();

        Console.ReadLine();
    }
}

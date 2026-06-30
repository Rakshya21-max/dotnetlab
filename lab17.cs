using System;

enum AccountType
{
    Saving,
    Current,
    FixedDeposit
}

class BankAccount
{
    public string HolderName { get; set; } = "";
    public AccountType Type { get; set; }
    public double Balance { get; set; }

    public void Display()
    {
        Console.WriteLine($"Account Holder : {HolderName}");
        Console.WriteLine($"Account Type   : {Type}");
        Console.WriteLine($"Balance        : {Balance:C}");
    }
}

class Program
{
    static void Main()
    {
        BankAccount[] accounts =
        {
            new BankAccount { HolderName = "Rakshya", Type = AccountType.Saving, Balance = 25000 },
            new BankAccount { HolderName = "Pratik", Type = AccountType.Current, Balance = 50000 },
            new BankAccount { HolderName = "Nisha", Type = AccountType.FixedDeposit, Balance = 100000 }
        };

        Console.WriteLine("Lab 17 - Executed by Rakshya Maharjan");


        Console.WriteLine("=== Account Types (Enum) ===\n");
        foreach (BankAccount account in accounts)
        {
            account.Display();
            Console.WriteLine();
        }
    }
}

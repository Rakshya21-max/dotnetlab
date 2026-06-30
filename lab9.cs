using System;

abstract class Payment
{
    public string CustomerName { get; set; } = "";
    public double Amount { get; set; }

    public abstract void ProcessPayment();
    public abstract void DisplayPaymentDetails();
}

class CreditCard : Payment
{
    public string CardNumber { get; set; } = "";

    public override void ProcessPayment()
    {
        Console.WriteLine($"Processing credit card payment of {Amount:C}...");
        Console.WriteLine("Payment approved via credit card gateway.");
    }

    public override void DisplayPaymentDetails()
    {
        Console.WriteLine($"Credit Card Payment");
        Console.WriteLine($"  Customer : {CustomerName}");
        Console.WriteLine($"  Card No. : **** **** **** {CardNumber[^4..]}");
        Console.WriteLine($"  Amount   : {Amount:C}");
    }
}

class DebitCard : Payment
{
    public string BankName { get; set; } = "";

    public override void ProcessPayment()
    {
        Console.WriteLine($"Processing debit card payment of {Amount:C} from {BankName}...");
        Console.WriteLine("Amount debited successfully.");
    }

    public override void DisplayPaymentDetails()
    {
        Console.WriteLine($"Debit Card Payment");
        Console.WriteLine($"  Customer : {CustomerName}");
        Console.WriteLine($"  Bank     : {BankName}");
        Console.WriteLine($"  Amount   : {Amount:C}");
    }
}

class DigitalWallet : Payment
{
    public string WalletProvider { get; set; } = "";

    public override void ProcessPayment()
    {
        Console.WriteLine($"Processing {WalletProvider} wallet payment of {Amount:C}...");
        Console.WriteLine("Wallet transaction completed.");
    }

    public override void DisplayPaymentDetails()
    {
        Console.WriteLine($"Digital Wallet Payment");
        Console.WriteLine($"  Customer : {CustomerName}");
        Console.WriteLine($"  Provider : {WalletProvider}");
        Console.WriteLine($"  Amount   : {Amount:C}");
    }
}

class Program
{
    static void Main()
    {
        Payment[] payments =
        {
            new CreditCard { CustomerName = "Sita Rai", Amount = 5000, CardNumber = "4111222233334444" },
            new DebitCard { CustomerName = "Hari Thapa", Amount = 2500, BankName = "Nepal Bank" },
            new DigitalWallet { CustomerName = "Gita Gurung", Amount = 1200, WalletProvider = "eSewa" }
        };

        Console.WriteLine("Lab 9 - Executed by Rakshya Maharjan");


        Console.WriteLine("=== Payment Processing (Runtime Polymorphism) ===\n");

        foreach (Payment payment in payments)
        {
            payment.DisplayPaymentDetails();
            payment.ProcessPayment();
            Console.WriteLine();
        }
    }
}

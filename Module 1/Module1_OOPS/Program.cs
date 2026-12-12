
using System;
using System.Collections.Generic;

// 1. Abstract base class
public abstract class PaymentProcessor
{
    protected decimal Amount { get; set; }

    public PaymentProcessor(decimal amount)
    {
        Amount = amount;
    }

    public abstract bool ProcessPayment();

    public void PrintReceipt()
    {
        Console.WriteLine($"Receipt: Payment of {Amount:C} completed.");
        Console.WriteLine();
    }
}

// 2. Credit Card payment processor
public class CreditCardProcessor : PaymentProcessor
{
    private string cardNumber;

    public CreditCardProcessor(decimal amount, string cardNumber)
        : base(amount)
    {
        this.cardNumber = cardNumber;
    }

    public override bool ProcessPayment()
    {
        Console.WriteLine("[Card] Authorizing credit card...");

        bool isValid = cardNumber.Length == 16;

        if (isValid)
        {
            Console.WriteLine($"[Card] Charged {Amount:C}");
        }
        else
        {
            Console.WriteLine("[Card] Authorization failed");
        }

        return isValid;
    }
}

// 3. PayPal payment processor
public class PayPalProcessor : PaymentProcessor
{
    private string email;

    public PayPalProcessor(decimal amount, string email)
        : base(amount)
    {
        this.email = email;
    }

    public override bool ProcessPayment()
    {
        Console.WriteLine($"[PayPal] Logging in as {email}...");

        bool isValid = email.Contains('@');

        if (isValid)
        {
            Console.WriteLine($"[PayPal] Paid {Amount:C}");
        }
        else
        {
            Console.WriteLine("[PayPal] Login failed");
        }

        return isValid;
    }
}

// 4. Main program
public class Program
{
    public static void Main()
    {
        List<PaymentProcessor> payments = new List<PaymentProcessor>()
        {
            new CreditCardProcessor(1500m, "1234567812345678"),
            new PayPalProcessor(250m, "user@mail.com")
        };

        foreach (PaymentProcessor payment in payments)
        {
            if (payment.ProcessPayment())
            {
                payment.PrintReceipt();
            }
        }
    }
}

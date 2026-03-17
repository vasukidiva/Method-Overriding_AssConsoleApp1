using System;

// Base class
class Payment
{
    public virtual void MakePayment()
    {
        Console.WriteLine("Processing payment...");
    }
}

// Credit Card class
class CreditCard : Payment
{
    public override void MakePayment()
    {
        Console.WriteLine("Payment made using Credit Card");
    }
}

// PayPal class
class PayPal : Payment
{
    public override void MakePayment()
    {
        Console.WriteLine("Payment made using PayPal");
    }
}

// UPI class
class UPI : Payment
{
    public override void MakePayment()
    {
        Console.WriteLine("Payment made using UPI");
    }
}

// Main class
class Program
{
    static void Main()
    {
        Payment p;

        p = new CreditCard();
        p.MakePayment();

        p = new PayPal();
        p.MakePayment();

        p = new UPI();
        p.MakePayment();
    }
}

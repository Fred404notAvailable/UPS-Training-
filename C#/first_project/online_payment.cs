using System;

// Abstract base class
public abstract class Payment {

    // Properties
    public string TransactionId { get; private set; }
    public string CustomerName  { get; set; }

    public Payment(string transactionId, string customerName) {
        TransactionId = transactionId;
        CustomerName  = customerName;
    }

    // Abstract method - each payment type must implement this
    public abstract void ProcessPayment(double amount);

    // Concrete method - shared across all payment types
    public void GenerateReceipt(string method, double amount, double charge, double finalAmount) {
        Console.WriteLine("\n--- Receipt ---");
        Console.WriteLine("Transaction ID    : " + TransactionId);
        Console.WriteLine("Payment Method    : " + method);
        Console.WriteLine("Customer          : " + CustomerName);
        Console.WriteLine("Transaction Amount: " + amount);
        Console.WriteLine("Transaction Charge: " + charge);
        Console.WriteLine("Final Amount      : " + finalAmount);
        Console.WriteLine("Payment Successful");
        Console.WriteLine("---------------\n");
    }
}

// UPI Payment - 0% charge
public class UPIPayment : Payment {

    public UPIPayment(string transactionId, string customerName)
        : base(transactionId, customerName) { }

    public override void ProcessPayment(double amount) {
        if (amount <= 0)
            throw new ArgumentException("Payment amount must be greater than zero.");

        double charge      = amount * 0.00;
        double finalAmount = amount + charge;

        GenerateReceipt("UPI", amount, charge, finalAmount);
    }
}

// Credit Card Payment - 2% charge
public class CreditCardPayment : Payment {

    public CreditCardPayment(string transactionId, string customerName)
        : base(transactionId, customerName) { }

    public override void ProcessPayment(double amount) {
        if (amount <= 0)
            throw new ArgumentException("Payment amount must be greater than zero.");

        double charge      = amount * 0.02;
        double finalAmount = amount + charge;

        GenerateReceipt("Credit Card", amount, charge, finalAmount);
    }
}

// Debit Card Payment - 1% charge
public class DebitCardPayment : Payment {

    public DebitCardPayment(string transactionId, string customerName)
        : base(transactionId, customerName) { }

    public override void ProcessPayment(double amount) {
        if (amount <= 0)
            throw new ArgumentException("Payment amount must be greater than zero.");

        double charge      = amount * 0.01;
        double finalAmount = amount + charge;

        GenerateReceipt("Debit Card", amount, charge, finalAmount);
    }
}

public class Payment_Main {
    public static void Main(string[] args) {
        Console.WriteLine("--- Online Payment System ---\n");

        try {
            Console.Write("Enter Customer Name   : ");
            string customer = Console.ReadLine();

            Console.Write("Enter Transaction ID  : ");
            string txnId = Console.ReadLine();

            Console.Write("Enter Payment Amount  : ");
            double amount = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Select Payment Method :");
            Console.WriteLine("1. UPI");
            Console.WriteLine("2. Credit Card");
            Console.WriteLine("3. Debit Card");
            Console.Write("Enter choice          : ");
            string choice = Console.ReadLine();

            Payment payment;

            if (choice == "1")
                payment = new UPIPayment(txnId, customer);
            else if (choice == "2")
                payment = new CreditCardPayment(txnId, customer);
            else if (choice == "3")
                payment = new DebitCardPayment(txnId, customer);
            else {
                Console.WriteLine("Invalid choice.");
                return;
            }

            payment.ProcessPayment(amount);
        }
        catch (FormatException) {
            Console.WriteLine("Invalid input. Please enter a numeric value for amount.");
        }
        catch (ArgumentException ex) {
            Console.WriteLine("Payment failed. " + ex.Message);
        }
    }
}

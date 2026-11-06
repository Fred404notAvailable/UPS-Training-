using System;

public class BankAccount {

    private double balance;

    public BankAccount(double initialBalance) {
        balance = initialBalance;
    }

    public void Deposit(double amount) {
        try {
            if (amount <= 0)
                throw new ArgumentException("Deposit amount must be greater than zero.");

            balance += amount;
            Console.WriteLine("Deposited: " + amount.ToString("F2"));
        }
        catch (FormatException) {
            Console.WriteLine("Invalid input. Please enter a numeric value.");
        }
        catch (ArgumentException ex) {
            Console.WriteLine("Deposit failed. " + ex.Message);
        }
        finally {
            Console.WriteLine("Deposit process has ended.\n");
        }
    }

    public void Withdraw(double amount) {
        try {
            if (amount <= 0)
                throw new ArgumentException("Withdrawal amount must be greater than zero.");

            if (amount > balance)
                throw new InvalidOperationException("Insufficient balance. Available: " + balance.ToString("F2"));

            balance -= amount;
            Console.WriteLine("Withdrawn: " + amount.ToString("F2"));
        }
        catch (FormatException) {
            Console.WriteLine("Invalid input. Please enter a numeric value.");
        }
        catch (ArgumentException ex) {
            Console.WriteLine("Withdrawal failed. " + ex.Message);
        }
        catch (InvalidOperationException ex) {
            Console.WriteLine("Withdrawal failed. " + ex.Message);
        }
        finally {
            Console.WriteLine("Withdrawal process has ended.\n");
        }
    }

    public void CheckBalance() {
        Console.WriteLine("Current Balance: " + balance.ToString("F2") + "\n");
    }
}

public class Bank_Main {
    public static void Main(string[] args) {
        Console.Write("Enter initial balance: ");
        double initialBalance;

        try {
            initialBalance = Convert.ToDouble(Console.ReadLine());
        }
        catch (FormatException) {
            Console.WriteLine("Invalid input. Starting with balance 0.");
            initialBalance = 0;
        }

        BankAccount account = new BankAccount(initialBalance);
        Console.WriteLine("Account created.\n");

        while (true) {
            Console.WriteLine("1. Deposit");
            Console.WriteLine("2. Withdraw");
            Console.WriteLine("3. Check Balance");
            Console.WriteLine("4. Exit");
            Console.Write("Choose an option: ");

            string choice = Console.ReadLine();
            Console.WriteLine();

            if (choice == "1") {
                Console.Write("Enter deposit amount: ");
                double amt;
                if (double.TryParse(Console.ReadLine(), out amt))
                    account.Deposit(amt);
                else
                    Console.WriteLine("Invalid input. Please enter a numeric value.\n");

            } else if (choice == "2") {
                Console.Write("Enter withdrawal amount: ");
                double amt;
                if (double.TryParse(Console.ReadLine(), out amt))
                    account.Withdraw(amt);
                else
                    Console.WriteLine("Invalid input. Please enter a numeric value.\n");

            } else if (choice == "3") {
                account.CheckBalance();

            } else if (choice == "4") {
                break;

            } else {
                Console.WriteLine("Invalid option. Please choose 1-4.\n");
            }
        }

        Console.WriteLine("Final Balance");
        account.CheckBalance();
        Console.WriteLine("Thank you for using the Bank Account System.");
    }
}

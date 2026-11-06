using System;

public class LoginError : Exception {
    public LoginError(string msg) : base(msg) {
    }
}

public class Program {
    public static void Main(string[] args) {
        int tries = 3;
        int count = 0;
        string username = "Fred";
        string Pass = "Fred@2005";
        
        try {
            while (count < tries) {
                Console.WriteLine("Enter the username:");
                string inpuser = Console.ReadLine();

                Console.WriteLine("Enter the Password:");
                string inpass = Console.ReadLine();

                if ((inpuser == username) && (inpass == Pass)) {
                    Console.WriteLine("Login Success");
                    return;
                } else {
                    count++;
                    int remainingTries = tries - count;
                    if (remainingTries > 0) {
                        Console.WriteLine($"Wrong Credentials. You have {remainingTries} try(ies) left.\n");
                    }
                }
            }

            throw new LoginError("Maximum login attempts exceeded.");
        }
        catch (LoginError ex) {
            Console.WriteLine("\nCustom Exception Caught: " + ex.Message);
        }
    }
}
using System;
using System.IO;

public class ATM_log {

    public string file_create(string filename) {
        string folderPath = Directory.GetCurrentDirectory();
        string filePath = Path.Combine(folderPath, filename);

        if (!File.Exists(filePath)) {
            File.Create(filePath).Close();
            Console.WriteLine("File created: " + filePath);
        } else {
            Console.WriteLine("File already exists: " + filePath);
        }

        return filePath;
    }

    public void log_entries(string entry, string path, string status) {
        string log = entry + " | Status: " + status;
        File.AppendAllText(path, log + Environment.NewLine);
    }
}

public class ATM_Log_Prg {

    public string datetime_get() {
        return DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
    }

    public static void Main(string[] args) {
        string time_now = "";
        string log_str = "";
        string path = "";

        ATM_log atm_log = new ATM_log();
        ATM_Log_Prg atm_log_prg = new ATM_Log_Prg();

        path = atm_log.file_create("atm_log.txt");
        int balance = 100000;

        Console.WriteLine("Enter your ATM Pin");
        int pin = Convert.ToInt32(Console.ReadLine());

        if (pin == 2005) {
            time_now = atm_log_prg.datetime_get();
            log_str = "Correct pin Entered at " + time_now;
            atm_log.log_entries(log_str, path, "Success");

            Console.WriteLine("Enter your Choice");
            Console.WriteLine("A. Check Balance\nB. Withdraw Money\nC. Deposit Money");
            string cha = Console.ReadLine();

            switch (cha) {
                case "A":
                    Console.WriteLine("Your Balance is " + balance);
                    time_now = atm_log_prg.datetime_get();
                    log_str = "User Selected Balance check at " + time_now;
                    atm_log.log_entries(log_str, path, "Success");
                    break;

                case "B":
                    Console.WriteLine("Enter the amount to withdraw");
                    int withdraw = Convert.ToInt32(Console.ReadLine());
                    if (withdraw <= balance) {
                        balance = balance - withdraw;
                        Console.WriteLine("You have withdrawn " + withdraw);
                        Console.WriteLine("Your Balance is " + balance);
                        time_now = atm_log_prg.datetime_get();
                        log_str = "Withdrawn " + withdraw + " at " + time_now;
                        atm_log.log_entries(log_str, path, "Success");
                    } else {
                        Console.WriteLine("Insufficient Balance");
                        time_now = atm_log_prg.datetime_get();
                        log_str = "Failed to Withdraw " + withdraw + " at " + time_now;
                        atm_log.log_entries(log_str, path, "Failed");
                    }
                    break;

                case "C":
                    Console.WriteLine("Enter the amount to deposit");
                    int deposit = Convert.ToInt32(Console.ReadLine());

                    Console.WriteLine("Enter the mode of deposit");
                    Console.WriteLine("A. Cash\nB. UPI");
                    string mode = Console.ReadLine();

                    if (mode == "A") {
                        Console.WriteLine("You have deposited " + deposit + " in cash");
                        balance = balance + deposit;
                        time_now = atm_log_prg.datetime_get();
                        log_str = "Deposited " + deposit + " using Cash at " + time_now;
                        atm_log.log_entries(log_str, path, "Success");
                    } else if (mode == "B") {
                        Console.WriteLine("You have deposited " + deposit + " through UPI");
                        balance = balance + deposit;
                        time_now = atm_log_prg.datetime_get();
                        log_str = "Deposited " + deposit + " using UPI at " + time_now;
                        atm_log.log_entries(log_str, path, "Success");
                    } else {
                        Console.WriteLine("Invalid mode of deposit");
                        time_now = atm_log_prg.datetime_get();
                        log_str = "Failed to Deposit at " + time_now;
                        atm_log.log_entries(log_str, path, "Failed");
                    }

                    Console.WriteLine("Your Balance is " + balance);
                    break;

                default:
                    Console.WriteLine("Enter a valid Choice");
                    break;
            }
        } else {
            Console.WriteLine("Invalid Pin");
            time_now = atm_log_prg.datetime_get();
            log_str = "Wrong pin Entered at " + time_now;
            atm_log.log_entries(log_str, path, "Failed");
        }
    }
}

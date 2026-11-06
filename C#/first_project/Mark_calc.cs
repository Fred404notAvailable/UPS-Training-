using System;

public class StudentMark {

    private string GetResult(double average) {
        if (average >= 85) return "Distinction";
        if (average >= 60) return "First Class";
        if (average >= 50) return "Second Class";
        if (average >= 35) return "Pass";
        return "Fail";
    }

    public void Calculate() {
        string[] subjects = { "English", "Mathematics", "Science", "History", "Computer" };
        double[] marks = new double[5];
        double total = 0;

        Console.WriteLine("--- Student Mark Calculator ---\n");

        try {
            for (int i = 0; i < subjects.Length; i++) {
                Console.Write(subjects[i] + " marks: ");
                marks[i] = Convert.ToDouble(Console.ReadLine());

                if (marks[i] < 0 || marks[i] > 100)
                    throw new ArgumentOutOfRangeException(subjects[i], "Marks must be between 0 and 100.");

                total += marks[i];
            }

            double average = total / subjects.Length;
            string result = GetResult(average);

            Console.WriteLine("\n--- Result ---");
            for (int i = 0; i < subjects.Length; i++)
                Console.WriteLine(subjects[i] + ": " + marks[i]);

            Console.WriteLine("Total  : " + total);
            Console.WriteLine("Average: " + average.ToString("F2"));
            Console.WriteLine("Result : " + result + "\n");
        }
        catch (FormatException) {
            Console.WriteLine("Invalid input. Please enter a numeric value.");
        }
        catch (ArgumentOutOfRangeException ex) {
            Console.WriteLine("Invalid marks for " + ex.ParamName + ". Marks must be between 0 and 100.");
        }
        catch (Exception ex) {
            Console.WriteLine("An unexpected error occurred: " + ex.Message);
        }
        finally {
            Console.WriteLine("Calculation process has ended.");
        }
    }
}

public class Mark_Main {
    public static void Main(string[] args) {
        StudentMark s = new StudentMark();
        s.Calculate();
    }
}

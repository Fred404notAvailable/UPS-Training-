using System;

public class Employee {

    // Private fields
    private int employeeId;
    private string name;
    private double basicSalary;

    // Properties
    public int EmployeeId {
        get { return employeeId; }
    }

    public string Name {
        get { return name; }
        set { name = value; }
    }

    public double BasicSalary {
        get { return basicSalary; }
        set {
            if (value < 0)
                throw new ArgumentException("Basic salary cannot be negative.");
            basicSalary = value;
        }
    }

    public double TotalSalary {
        get; private set;
    }

    // Constructor
    public Employee(int id, string name, double basicSalary) {
        this.employeeId = id;
        this.Name = name;
        this.BasicSalary = basicSalary;
    }

    // Calculate HRA, DA and Total Salary
    public void CalculateSalary() {
        double hra = basicSalary * 0.20;
        double da  = basicSalary * 0.10;
        TotalSalary = basicSalary + hra + da;
    }

    // Display salary details
    public void DisplaySalaryDetails() {
        double hra = basicSalary * 0.20;
        double da  = basicSalary * 0.10;

        Console.WriteLine("Employee ID  : " + EmployeeId);
        Console.WriteLine("Employee Name: " + Name);
        Console.WriteLine("Basic Salary : " + basicSalary);
        Console.WriteLine("HRA          : " + hra);
        Console.WriteLine("DA           : " + da);
        Console.WriteLine("Total Salary : " + TotalSalary);
    }
}

public class Employee_Main {
    public static void Main(string[] args) {
        Console.WriteLine("--- Employee Salary Management ---\n");

        try {
            Console.Write("Enter Employee ID   : ");
            int id = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Employee Name : ");
            string name = Console.ReadLine();

            Console.Write("Enter Basic Salary  : ");
            double salary = Convert.ToDouble(Console.ReadLine());

            Employee emp = new Employee(id, name, salary);
            emp.CalculateSalary();

            Console.WriteLine();
            emp.DisplaySalaryDetails();
        }
        catch (FormatException) {
            Console.WriteLine("Invalid input. Please enter numeric values for ID and salary.");
        }
        catch (ArgumentException ex) {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}

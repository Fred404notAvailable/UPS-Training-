using System;

class Employee
{
    public int EmployeeId;
    public string Name;
    public double BasicSalary;

    public Employee(int employeeId, string name, double basicSalary)
    {
        EmployeeId = employeeId;
        Name = name;
        BasicSalary = basicSalary;
    }

    public void DisplayEmployeeDetails()
    {
        Console.WriteLine("Employee Id: " + EmployeeId);
        Console.WriteLine("Employee Name: " + Name);
        Console.WriteLine("Basic Salary: " + BasicSalary);
    }

    public double CalculateBasicSalary()
    {
        return BasicSalary;
    }
}

class Manager : Employee
{
    public double HRA;
    public double DA;
    public double Allowance;

    public Manager(int employeeId, string name, double basicSalary)
        : base(employeeId, name, basicSalary)
    {
        HRA = 0.20 * basicSalary;
        DA = 0.10 * basicSalary;
        Allowance = 5000;
    }

    public double CalculateTotalSalary()
    {
        return CalculateBasicSalary() + HRA + DA + Allowance;
    }

    public void DisplaySalarySlip()
    {
        Console.WriteLine("Employee Name: " + Name);
        Console.WriteLine("Basic Salary: " + CalculateBasicSalary());
        Console.WriteLine("HRA: " + HRA);
        Console.WriteLine("DA: " + DA);
        Console.WriteLine("Allowance: " + Allowance);
        Console.WriteLine("Total Salary: " + CalculateTotalSalary());
    }
}

class Program
{
    static void Main()
    {
        Manager manager = new Manager(101, "Fred", 70000);
        manager.DisplaySalarySlip();
    }
}
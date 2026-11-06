using System;
using System.Collections.Generic;
using System.Linq;

// Student Class
class Student
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Department { get; set; } = "";
    public int Marks { get; set; }
}

class Program
{
    static void Main()
    {
        // Student Collection
        List<Student> students = new List<Student>
        {
            new Student { Id = 1, Name = "Arun", Department = "CSE", Marks = 85 },
            new Student { Id = 2, Name = "Priya", Department = "IT", Marks = 90 },
            new Student { Id = 3, Name = "Kumar", Department = "CSE", Marks = 45 },
            new Student { Id = 4, Name = "Divya", Department = "ECE", Marks = 75 },
            new Student { Id = 5, Name = "Ravi", Department = "IT", Marks = 35 }
        };
        
        var result1 = students.Where(s => s.Marks < 40); 

        Console.WriteLine("Marks < 30:");
        foreach (var s in result1)
        {
            Console.WriteLine(s.Name + " - " + s.Marks);
        }

        var result2 = students.Where(s => s.Marks > 80);

        Console.WriteLine("\nMarks > 80:");
        foreach (var s in result2) 
        {
            Console.WriteLine(s.Name + " - " + s.Marks);
        }
        
        
        var resultgrp = students.Where(s => s.Marks >= 90).GroupBy(s => s.Department);

        foreach (var group in resultgrp)
        {
            Console.WriteLine("\nDepartment: " + group.Key);

            foreach (var s in group)
            {
                Console.WriteLine(s.Name);
            }
        }
        Console.WriteLine("MAX = "+(students.Max(s => s.Marks)));
        Console.WriteLine("MIN = "+(students.Min(s => s.Marks)));

        var resultmax = students.GroupBy(s => s.Department);

        foreach (var group in resultmax)
{
    Console.WriteLine("Department: " + group.Key);
    Console.WriteLine("Maximum Mark: " + group.Max(s => s.Marks));

}
    var resultmin = students.GroupBy(s => s.Department);

     foreach (var group in resultmin)
{
    Console.WriteLine("Department: " + group.Key);
    Console.WriteLine("Minimum Mark: " + group.Min(s => s.Marks));
}
    }

}
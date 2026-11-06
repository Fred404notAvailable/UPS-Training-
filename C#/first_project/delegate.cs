using System;
using System.Collections.Generic;
class Program
{
    // define a method that returns sum of two int numbers 
    static int ADD(int x, int y)
    {
        return x + y;
    }
    static int SUB(int x, int y)
    {
        return x - y;
    }
    static int MUL(int x, int y)
    {
        return x * y;
    }


    // define a delegate
    public delegate int myDelegate(int num1, int num2);

    static void Main()
    {
        

       static void Main()
    {
        myDelegate d = new myDelegate(ADD);
        Console.WriteLine("Addition: " + d(5, 6));
        d = SUB;
        Console.WriteLine("Subtraction: " + d(5, 6));
        d = MUL;
        Console.WriteLine("Multiplication: " + d(5, 6));
    }
	
    }
    }
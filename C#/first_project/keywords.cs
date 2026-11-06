using System;
using System.ComponentModel.DataAnnotations;
public class Single_Inheritance
{
    public sealed class A1
    {
        public void Display()
        {
            Console.WriteLine("Hi");
        }
    }
    public class A2 : A1
    {
        
        public void Name(string name)
        {
            Console.WriteLine("hi"+name);
        }
    }
    public static void Main(String[] args)
    {
        A2 obj=new A2();
        A2.Display();
    }
}
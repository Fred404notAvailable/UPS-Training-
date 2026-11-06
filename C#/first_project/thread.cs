using System;
using System.Threading;
public class Add1
{
    public static void add(int n1,int n2)
    {
        Console.WriteLine("Processing the addition operation");
        Console.WriteLine(Thread.CurrentThread.Name);
        Thread.Sleep(3000);
        Console.WriteLine("Addition :"+(n1+n2));
    }
}
public class Sub1{
     public static void Sub(int n1,int n2)
    {
        Console.WriteLine("Sub processing");
        Console.WriteLine(Thread.CurrentThread.Name);
        Thread.Sleep(2000);
        Console.WriteLine("sub :"+(n1-n2));
    }
} 
public class prg{
    public static void Main(string[] args)
    {
        int n1=10;
        int n2=20;
        Thread t1 = new Thread(() => Add1.add(n1, n2))        ;
        Thread t2 = new Thread(() => Sub1.Sub(n1, n2));
        t1.Start();
        t1.Name = "Addition-Thread";
        //t1.Join();
        t2.Start();
        t2.Name = "Subtraction-Thread";
        Console.WriteLine("Main thread is also running");
    }
}

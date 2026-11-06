using System;
public class Calc{
    public static void Main(string[] args){
        try{
            Console.WriteLine("Enter the first Numbeer");
            int n1= Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter the Second Numbeer");
            int n2= Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter the Choise\n1.ADD\n2.SUB\n3.MUL\n4.DIV");
            int ch= Convert.ToInt32(Console.ReadLine());
        switch(ch){
            case 1:
                Console.WriteLine("Addition:"+(n1+n2));
                break;
            case 2:
                Console.WriteLine("Subtraction:"+(n1-n2));
                break;
            case 3:
                Console.WriteLine("Multiplication:"+(n1*n2));
                break;
            case 4:
                Console.WriteLine("Division:"+(n1/n2));    
                break;
            default:
                Console.WriteLine("Invalid Choise");
                break;
        }
        
        }
        catch (FormatException)
        {
            Console.WriteLine("\nPlease enter a valid integer, not text or empty values.");
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("\nYou cannot divide a number by zero.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n An unexpected error occurred: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("\nThank you for using the calculator.");
        }
    }
}
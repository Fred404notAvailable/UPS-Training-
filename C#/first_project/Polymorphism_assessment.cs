using System;

class DiscountCalculator
{
    public double CalculateDiscount(double price, double discountPercent)
    {
        double discount = price * discountPercent / 100;
        double finalPrice = price - discount;

        Console.WriteLine("Original Price: " + price);
        Console.WriteLine("Discount: " + discount);
        Console.WriteLine("Final Price: " + finalPrice);
        return finalPrice;
    }

    public double CalculateDiscount(double price, double discountPercent, double couponDiscount)
    {
        double discount = price * discountPercent / 100;
        double totalDiscount = discount + couponDiscount;
        double finalPrice = price - totalDiscount;

        Console.WriteLine("Original Price: " + price);
        Console.WriteLine("Discount: " + discount);
        Console.WriteLine("Coupon Discount: " + couponDiscount);
        Console.WriteLine("Final Price: " + finalPrice);
        return finalPrice;
    }

    public double CalculateDiscount(double price, string membershipType)
    {
        double discountPercent = 0;

        if (membershipType == "Gold")
        {
            discountPercent = 20;
        }
        else if (membershipType == "Silver")
        {
            discountPercent = 10;
        }
        else if (membershipType == "Regular")
        {
            discountPercent = 5;
        }

        double discount = price * discountPercent / 100;
        double finalPrice = price - discount;

        Console.WriteLine("Membership: " + membershipType);
        Console.WriteLine("Membership Discount: " + discountPercent + "%");
        Console.WriteLine("Final Price: " + finalPrice);
        return finalPrice;
    }

    public double CalculateDiscount(double price, double discountPercent, int quantity)
    {
        double totalPercent = discountPercent;

        if (quantity > 5)
        {
            totalPercent = totalPercent + 5;
        }

        double totalPrice = price * quantity;
        double discount = totalPrice * totalPercent / 100;
        double finalPrice = totalPrice - discount;

        Console.WriteLine("Original Price: " + totalPrice);
        Console.WriteLine("Quantity: " + quantity);
        Console.WriteLine("Discount: " + discount);
        Console.WriteLine("Final Price: " + finalPrice);
        return finalPrice;
    }
}

class Program
{
    static void Main()
    {
        DiscountCalculator calculator = new DiscountCalculator();

        calculator.CalculateDiscount(10000, 20);
        Console.WriteLine();

        calculator.CalculateDiscount(10000, 20, 500.0);
        Console.WriteLine();

        calculator.CalculateDiscount(10000, "Gold");
        Console.WriteLine();

        calculator.CalculateDiscount(1000, 10, 6);
    }
}
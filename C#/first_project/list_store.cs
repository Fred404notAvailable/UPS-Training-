using System;
using System.Dynamic;
using Microsoft.VisualBasic;
public class Array_List
{
    public static void Main(String[] args)
    {
        List<int> arr=new List<int>();
        HashSet<int> set=new HashSet<int>();
        Dictionary<int,string> map=new Dictionary<int, string>();
        int sum=0;
        int idx=0;
        Console.WriteLine("Enter the numbers : ");
        for(int i = 0; i < 5; i++)
        {
            Console.Write("Enter the number "+(i+1)+" : ");
            int num=Convert.ToInt32(Console.ReadLine());
            arr.Add(num);
            set.Add(num);
            sum+=num;
        }
        Console.WriteLine("The sum of the array : "+sum);
        Console.Write("The elements in the List : ");
        foreach(var i in arr){
        Console.Write(i+" ");
        }
        Console.WriteLine();
        Console.Write("The elements in the Hash Set : ");
        foreach(var i in set){
        Console.Write(i+" ");
        }
        string[] name=["apple","orrange","banana","kiwi"];
        for(int i = 1; i < 5; i++)
        {
            map.Add((i),name[i-1]);
        }
        Console.WriteLine();
        foreach(KeyValuePair<int,string> i in map)
        {
            Console.Write(i+" ");
        }



    }
}

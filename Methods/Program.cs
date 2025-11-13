using System;
using System.ComponentModel;
class Program
{
    /* static void DisplayMessage()
     {
         Console.WriteLine("Hello, World!");
     }
     static void Main(string[] args)
     {
         DisplayMessage();
     }
    static void AddNumbers(int num1,int num2)
     {
         int sum = num1 + num2;
         Console.WriteLine("The sum is: " + sum);
     }
    static void Main(string[] args)
     {
         AddNumbers(5, 10);
     }
    static void Greet(string name = "Guest")
    {
        Console.WriteLine("Hello," + name + "!");
    }
    static void Main(string[] args)
        {
        Greet();
    Greet("Alice");
}c

    static void Main(string[] args)
    {
        int result = Add(3, 5);
        Console.WriteLine("The sum is:" + result);
}
    static int Add(int a, int b)
    {
        int sum = a + b;
        return sum;
    }*/

    static void DisplayInfo(string name,int age,string city)
    {
        Console.WriteLine($"Name:{name}, Age:{age}, City:{city}");
    }
    static void Main(string[]args)
    {
               DisplayInfo(age:30,city:"New York",name:"John");
    }

}
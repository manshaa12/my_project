
using System;
using ConsoleApp7;
class Program
{
    static void Main()
    {
        Calculator calc = new Calculator();
        Console.WriteLine(calc.Add(5, 3));
        Console.WriteLine(calc.Subtract(5, 3));
        Console.WriteLine(calc.Multiply(5, 3));
        Console.WriteLine(calc.Divison(5, 3));
    }
        
}

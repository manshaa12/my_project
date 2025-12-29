using System;

public class Recursionn
{
    public static void Main()
    {

        string name = "Mansha";

        string reversed = Reverse(name);

        Console.WriteLine("Original Name = " + name);
        Console.WriteLine("Reversed Name = " + reversed);
    }

    static string Reverse(string s)
    {
        if (s.Length <= 1)
            return s;

        return Reverse(s.Substring(1)) + s[0];
    }
}



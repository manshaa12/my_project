using System;
using System.Collections.Generic;
class e2_29
{
    static void Main()
    {
        // 1. List of 8 integers → remove > 50 and print remaining
        List<int> nums = new List<int>() { 10, 55, 23, 99, 45, 60, 5, 80 };
        Console.WriteLine("1. Numbers <= 50:");

        for (int i = nums.Count - 1; i >= 0; i--)
        {
            if (nums[i] > 50)
                nums.RemoveAt(i);
        }

        foreach (int n in nums)
            Console.WriteLine(n);


        // 2. Find second largest number WITHOUT sorting
        List<int> numbers = new List<int>() { 25, 60, 10, 90, 45, 75 };

        int largest = int.MinValue;
        int secondLargest = int.MinValue;

        foreach (int n in numbers)
        {
            if (n > largest)
            {
                secondLargest = largest;
                largest = n;
            }
            else if (n > secondLargest && n != largest)
            {
                secondLargest = n;
            }
        }

        Console.WriteLine("\n2. Second Largest Number = {secondLargest}");


        // 3. LinkedList operations
        LinkedList<string> names = new LinkedList<string>();

        names.AddLast("Riya");
        names.AddLast("Amit");
        names.AddLast("John");

        names.AddFirst("Start");
        names.AddLast("End");

        names.RemoveFirst();

        Console.WriteLine("\n3. LinkedList Elements:");
        foreach (string s in names)
            Console.WriteLine(s);


        // 4. Dictionary<EmployeeId, EmployeeName>
        Dictionary<int, string> employees = new Dictionary<int, string>()
        {
            { 101, "Rahul" },
            { 102, "Sneha" },
            { 103, "Aman" },
            { 104, "Priya" },
            { 105, "Karan" }
        };

        int searchId = 103;
        Console.WriteLine("4. Employee Name for ID 103:");
        Console.WriteLine(employees[searchId]);


        // 5. Students above average marks
        Dictionary<string, int> studentMarks = new Dictionary<string, int>()
        {
            { "Riya", 85 },
            { "Amit", 70 },
            { "Neha", 95 },
            { "John", 60 },
            { "Vikram", 80 }
        };

        int total = 0;
        foreach (var s in studentMarks)
            total += s.Value;

        double avg = (double)total / studentMarks.Count;

        Console.WriteLine("\n5. Students scoring above average ({avg}):");

        foreach (var s in studentMarks)
        {
            if (s.Value > avg)
                Console.WriteLine("{s.Key} = {s.Value}");
        }
    }
}



using System;
using System.Windows.Markup;
class Program
{
    static void Work()
    {
        //1.list of integers,add 10 nos,print all even nos
        List<int> numbers = new List<int>() { 3, 8, 12, 5, 9, 26, 67, 56, 97, 45 };
        Console.WriteLine("even nos:");
        foreach (int n in numbers)
            if (n %2 ==0)
                Console.WriteLine(n);

        //2.remove all odd nos and print updated list
        numbers.RemoveAll(n  => n %2 == 0);
        Console.WriteLine("\nList after removing odd nos:");
        numbers.ForEach(Console.WriteLine);

        //3.Find sum and average
        int sum = numbers.Sum();
        double avg = numbers.Average();
        Console.WriteLine("Sum = {sum}, Average = {avg}");

        //4.Reverse list manually (no reverse())
        List<int> reversed = new List<int>();
        for (int i  = numbers.Count - 1; i >= 0; i--)
            reversed.Add(numbers[i]);
        Console.WriteLine("Reversed list:");
        reversed.ForEach(Console.WriteLine);

        //5.2nd largest element without sorting
        int largest = int.MinValue, secondLargest = int.MinValue;
        foreach (int n in numbers)
        {
            if (n > largest)
            {
                secondLargest = largest;

            }
            else if (n > secondLargest && n != largest){
                secondLargest = n;
            }
        }
        Console.WriteLine("Second largest = {secondLargest}");

        //Dictionary

        //1.studentId student name dictionary
        Dictionary<int, string> students = new Dictionary<int, string>()
        {
            {101, "Riya" },
            {102, "Arjun" },
            {103, "Neha" },
            {104, "Rahul" },
            { 105, "Sara"}
        };
        Console.WriteLine("Student with ID 103:" + students[103]);

        //2.product names & prices,total cost
        Dictionary<string, int> products = new Dictionary<string, int>
        {
            {"Pen", 10 },
            {"Book", 80 },
            {"Bag", 1200 }
        };
        int totalCost = products.Values.Sum();
        Console.WriteLine("\nTotal Cost = " + totalCost);

        //3.count frequency of each word in a sentence
        string sentence = "cat dog ball sheep dog cat";
        string[] words = sentence.Split(' ');
        Dictionary<string, int> freq = new Dictionary<string, int>();

        foreach (string w in words)
        {
            if (freq.ContainsKey(w))
                freq[w]++;
            else
               freq[w] = 1;
        }

        Console.WriteLine("Word Frequency");
        foreach (var item in freq)
        {
            Console.WriteLine(item.Key + " " + item.Value);
        }

        //4.Employess earning above salary
        Dictionary<string, int> salaries = new Dictionary<string, int>()
        {
            {"AMit", 25000 },
            {"Riya", 45000 },
            {"Karan", 30000 },
            {"NEha", 60000 }
        };
        double avgsal = salaries.Values.Average();
        Console.WriteLine("Emplyees earining above avg salary:");
        foreach (var emp in salaries)
        {
            if (emp.Value > avgsal)
                Console.WriteLine(emp.Key + " " + emp.Value);
        }
        //5.check if key exists & retrieve
        Console.WriteLine("ENter a StudentID to search");
        int id = Convert.ToInt32((string)Console.ReadLine());
        if (students.TryGetValue(id, out string name))
            Console.WriteLine("Student Found" + name);
        else
            Console.WriteLine("student Id not found.");




        


       
    }
    



}
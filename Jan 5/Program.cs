//using System;
//using System.Windows.Markup;
//class Program
//{
//    static void Work()
//    {
//        //1.list of integers,add 10 nos,print all even nos
//        List<int> numbers = new List<int>() { 3, 8, 12, 5, 9, 26, 67, 56, 97, 45 };
//        Console.WriteLine("even nos:");
//        foreach (int n in numbers)
//            if (n %2 ==0)
//                Console.WriteLine(n);

//        //2.remove all odd nos and print updated list
//        numbers.RemoveAll(n  => n %2 == 0);
//        Console.WriteLine("\nList after removing odd nos:");
//        numbers.ForEach(Console.WriteLine);

//        //3.Find sum and average
//        int sum = numbers.Sum();
//        double avg = numbers.Average();
//        Console.WriteLine("Sum = {sum}, Average = {avg}");

//        //4.Reverse list manually (no reverse())
//        List<int> reversed = new List<int>();
//        for (int i  = numbers.Count - 1; i >= 0; i--)
//            reversed.Add(numbers[i]);
//        Console.WriteLine("Reversed list:");
//        reversed.ForEach(Console.WriteLine);

//        //5.2nd largest element without sorting
//        int largest = int.MinValue, secondLargest = int.MinValue;
//        foreach (int n in numbers)
//        {
//            if (n > largest)
//            {
//                secondLargest = largest;

//            }
//            else if (n > secondLargest && n != largest){
//                secondLargest = n;
//            }
//        }
//        Console.WriteLine("Second largest = {secondLargest}");

//        //Dictionary

//        //1.studentId student name dictionary
//        Dictionary<int, string> students = new Dictionary<int, string>()
//        {
//            {101, "Riya" },
//            {102, "Arjun" },
//            {103, "Neha" },
//            {104, "Rahul" },
//            { 105, "Sara"}
//        };
//        Console.WriteLine("Student with ID 103:" + students[103]);

//        //2.product names & prices,total cost
//        Dictionary<string, int> products = new Dictionary<string, int>
//        {
//            {"Pen", 10 },
//            {"Book", 80 },
//            {"Bag", 1200 }
//        };
//        int totalCost = products.Values.Sum();
//        Console.WriteLine("\nTotal Cost = " + totalCost);

//        //3.count frequency of each word in a sentence
//        string sentence = "cat dog ball sheep dog cat";
//        string[] words = sentence.Split(' ');
//        Dictionary<string, int> freq = new Dictionary<string, int>();

//        foreach (string w in words)
//        {
//            if (freq.ContainsKey(w))
//                freq[w]++;
//            else
//               freq[w] = 1;
//        }

//Console.WriteLine("Word Frequency");
//foreach (var item in freq)
//{
//    Console.WriteLine(item.Key + " " + item.Value);
//}

//        //4.Employess earning above salary
//        Dictionary<string, int> salaries = new Dictionary<string, int>()
//        {
//            {"AMit", 25000 },
//            {"Riya", 45000 },
//            {"Karan", 30000 },
//            {"NEha", 60000 }
//        };
//        double avgsal = salaries.Values.Average();
//        Console.WriteLine("Emplyees earining above avg salary:");
//        foreach (var emp in salaries)
//        {
//            if (emp.Value > avgsal)
//                Console.WriteLine(emp.Key + " " + emp.Value);
//        }
//        //5.check if key exists & retrieve
//        Console.WriteLine("ENter a StudentID to search");
//        int id = Convert.ToInt32((string)Console.ReadLine());
//        if (students.TryGetValue(id, out string name))
//            Console.WriteLine("Student Found" + name);
//        else
//            Console.WriteLine("student Id not found.");








//    }



//using System;
//using System.Threading;

//class Program
//{
//    static void Main()
//    {
//        Console.WriteLine("task 1 statrted");
//        Thread.Sleep(3000);
//        Console.WriteLine("task 1 finished");

//        Console.WriteLine("task 2 started");
//        Console.WriteLine("task 2 finished");
//    }
//    static async Task Main()
//    {
//        Console.WriteLine("Task 1 started");
//        await Task.Delay(3000); // nOn blocikg delay
//        Console.WriteLine("task 1 finished");

//        Console.WriteLine("task 2 started");
//        Console.WriteLine("task 2 fininshed");

//    }
//}
//using System;
//using System.Threading.Tasks;

//class Program
//{
//    //static async Task Main()
//    //{
//    //    Console.WriteLine("Main started");
//    //    await PrintMessageAsync(); //waiting for async method
//    //    Console.WriteLine("Main finished");

//    //}
//    //static async  Task PrintMessageAsync()
//    //{
//    //    await Task.Delay(2000);
//    //    Console.WriteLine("hello after delay");
//    //}
//    //static async Task PrintMessageAsync()
//    //{
//    //    await Task.Delay(2000);
//    //    Console.WriteLine("Hello after Delay");
//    //}
//    //static async Task Main()
//    //{
//    //    Console.WriteLine("Main started");
//    //    //await PrintMessageAsync();
//    //    //await PrintMessageAsync();
//    //    //Task t1 = PrintMessageAsync();
//    //    //Task t2 = PrintMessageAsync();



//    //    //await Task.WhenAll(t1, t2);
//    //    Console.WriteLine("Main finished"); //fire and forget, the pma function is called n runnjing in background but main function didint wait for it.
//    //}
//    static async Task Task1()
//    {
//        await Task.Delay(1000);
//        throw new Exception("Task1 failed.");
//    }
//    static async Task Task2()
//    {
//        await Task.Delay(1000);
//        throw new Exception("Task2 failed");
//    }



//    static async Task Main()
//    {
//        try
//        {
//            await Task.WhenAll(Task1(), Task2());
//        }
//        catch (Exception ex)
//        {
//            Console.WriteLine(ex.Message);
//        }
//    }
//}
using System;
using System.Xml;
using ConsoleApp1;

namespace ConsoleApp1
{

    class Program
    {
        static void Main()
        {
            //ConsoleApp1.student s1 = new ConsoleApp1.Student();
            Student s1 = new Student();
            s1.Id = 1;
            s1.Name = "Rahul";
            s1.Display();
        }
        static void Main()
        {
            Student s1 = new Student();
            s1.Study();
            s1.Speak();
        }
        static void Main()
        {
            Manager m = new Manager();
            m.Id = 101;
            m.Name = "Rahul";
            m.Department = "IT";

            m.DisplayDetails();
            m.ShowDepartment();
        }
        static void Main()
        {
            Car c = new Car();
            c.Start();
            c.PlayMusic();
            Console.WriteLine();
            Bike b = new Bike();
            b.Start();
            b.KickStart();
        }
    }
}

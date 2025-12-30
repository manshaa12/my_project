using System;

class exercises30
{
    static void Main()
    {
        //1.to create a list, add 10 mos and print numbers divisible by 3
        List<int> numbers = new List<int>() { 3, 5, 9, 10, 12, 13, 15, 17, 18, 20 };
        Console.WriteLine("Nos diviisible by 3:");
        foreach (int n in numbers)
        {
            if (n % 3 == 0)
                Console.WriteLine(n);
        }

        //2.remove a duplicate values and display updated list
        List<int> listwithDuplicates = new List<int>() { 2, 4, 5, 5, 6, 7, 8, 8 };
        List<int> uniqueList = new List<int>();
        foreach (int n in listwithDuplicates)
        {
            if (!uniqueList.Contains(n))
                uniqueList.Add(n);
        }
        Console.WriteLine("List after removing duplicates:");
        foreach (int n in uniqueList)
            Console.WriteLine(n);

        //3.largest and smaleest without max and min
        List<int> ele = new List<int>() { 2, 4, 5, 6, 8, 18 };
        int smallest = ele[0];
        int largest = ele[0];

        foreach (int e in ele)
        {
            if (e < smallest)
                smallest = e;
            if (e > largest)
                largest = e;
           
        }
        Console.WriteLine("smallest = {smallest} ,largest = { largest}");

        //4.Dictionary with id & price - total value
        Dictionary<int, int> products = new Dictionary<int, int>()
        {
            {1, 100 },
            {2, 200 },
            {3, 300 },
            {4,400 }
        };
        int totalPrice = 0;
        foreach (var item in products)
            totalPrice += item.Value;
        Console.WriteLine("Total price of all products = {totalPrice}");

        //5.highest marks
        Dictionary<string, int> studentMarks = new Dictionary<string, int>()
        {
            {"Riya", 88 },
            {"Amit", 92 },
            {"John", 76 },
            {"Neha", 95 }
        };
        string topper = "";
        int highestMarks = 0;
        foreach(var s in studentMarks)
        {
            if(s.Value > highestMarks)
            {
                highestMarks = s.Value;
                topper = s.Key;

            }
                


        }
        Console.WriteLine("Topper = {topper}, Marks = {highestMarks}");

        //6.count frequnecy of each character in string
        string text = "programming";
        Dictionary<char, int> freq = new Dictionary<char, int>();
        foreach (char ch in text)
        {
            if (freq.ContainsKey(ch))
                freq[ch]++;
            else
                freq.Add(ch, 1);
        }
        Console.WriteLine("Character Frequency:");
        foreach (var item in freq)
        {
            Console.WriteLine(item.Key + " = " + item.Value);
        }


    }


}





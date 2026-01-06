using System;
using System.Collections.Generic;
using System.Text;

namespace Linq_Practice
{
    class linq_ex
    {
        static void Main()
        {
            string[] names = { "Anil", "Sharma", "Abdullah", "Imran", "Siva", "Naresh", "Suresh", "Suman" };
            //1.select & print all names
            var result = from n in names
                         select n;
            foreach (var name in names)
                Console.WriteLine(name);

            //2.Print only the names that starts withe 'A'
            var result1 = names.Where(n => n.StartsWith("A"));
            foreach (var name in result1)
                Console.WriteLine(name);

            //3.print names that have length greater than 5
            var result2 = names.Where(n => n.Length > 5);

            foreach (var name in result2)
                Console.WriteLine(name);

            //4.convert all names to uppercase using LINQ
            var result3 = names.Select(n => n.ToUpper());

            foreach (var name in result3)
                Console.WriteLine(name);

            //5.Sort the names in ascending order
            var result4 = names.OrderBy(n => n);
            foreach (var name in result4)
                Console.WriteLine(name);

            //6. Sort the names in descending order
            var result5 = names.OrderByDescending(n => n);

            foreach (var name in result5)
                Console.WriteLine(name);

            //7.Find the firat name that starts with the letter 'S'
            var result6 = names.FirstOrDefault(n => n.StartsWith("S"));
            Console.WriteLine(result6);

            //8.check if any name contains the substring "an"
            bool exists = names.Any(n => n.Contains("an", StringComparison.OrdinalIgnoreCase));
            Console.WriteLine(exists);

            //9.exactly 4 chars
            int count = names.Count(n => n.Length == 4);
            Console.WriteLine("Number of names with exactly 4 characters:" + count);

        }
    }
}

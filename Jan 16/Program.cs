// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");
using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ConsoleApp5;

class Program
{
    static void Main()
    {
      using (var context = new NorthwinddbContext())
        {
            var customers = context.Customers
                      .Where(c => c.Country == "Germany")
                      .ToList(); //EF will write the query

            foreach (var c in customers)
            {
                Console.WriteLine(c.CompanyName);
            }
        }
    }

}
   
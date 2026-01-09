using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
    class Employee
    {
        public int EmpId;
        public string  EmpName;

        public void Display()
        {

            Console.WriteLine($"EmpId: {EmpId}, EmpName : {EmpName}");
        }
    }
}

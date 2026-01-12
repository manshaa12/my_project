using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    class Employee
    {
        public int Id;
        public string Name;

        public void DisplayDetails()
        {
            Console.WriteLine("Employee Id:" + Id);
            Console.WriteLine("Employee Name:" + Name);
        }
    }
    class Manager : Employee
    {
        public string Department;

        public void ShowDepartment()
        {
            Console.WriteLine("Department: " + Department);
        }
    }
}

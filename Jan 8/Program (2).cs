// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");

using System;

namespace ConsoleApp4
{
    class Program
    {
        static void Main(string[] args)
        {
            BinarySearchTree bst = new BinarySearchTree();

            bst.Insert(10);
            bst.Insert(5);
            bst.Insert(15);

            Console.WriteLine(bst.Search(5));   // true
            Console.WriteLine(bst.Search(20));  // false
        }
    }
}

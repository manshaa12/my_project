using System;

public class Class2
{
    public static void Main()
    {
        //print all numbers from 1 to 10
        for (int i = 1; i <= 10; i++)
            Console.WriteLine(i);


        //check whether a number is even or odd
        int n = 7;
        if (n % 2 == 0)
            Console.WriteLine("Even");
        else
            Console.WriteLine("Odd");


        //check whether a number is positive negative or zero
        int p = -5;
        if (p > 0)
            Console.WriteLine("Positive");
        else if (p < 0)
            Console.WriteLine("Negative");
        else
            Console.WriteLine("Zero");


        //check whether a student has passed (pass >= 40)
        int marks = 55;
        if (marks >= 40)
            Console.WriteLine("Pass");
        else
            Console.WriteLine("Fail");


        //print multiplication table of a number
        int num = 5;
        for (int i = 1; i <= 10; i++)
            Console.WriteLine($"{num} * {i} = {num * i}");


        //count numbers in array greater than 50
        int[] arr = { 10, 55, 60, 45, 90, 30 };
        int count = 0;

        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] > 50)
                count++;
        }
        Console.WriteLine("Numbers greater than 50 = " + count);


        //write a function to add two numbers
        int a = 10;
        int b = 20;
        int sum = a + b;
        Console.WriteLine("Sum = " + sum);


        //write a function to find maximum of two numbers
        int x = 15;
        int y = 25;

        if (x > y)
            Console.WriteLine("Max = " + x);
        else
            Console.WriteLine("Max = " + y);


        //linear search in an array
        int[] arr2 = { 5, 10, 15, 20, 25 };
        int key = 15;
        bool found = false;

        for (int i = 0; i < arr2.Length; i++)
        {
            if (arr2[i] == key)
            {
                found = true;
                break;
            }
        }

        if (found)
            Console.WriteLine("Element Found (Linear Search)");
        else
            Console.WriteLine("Element Not Found (Linear Search)");


        //binary search in sorted array
        int[] arr3 = { 5, 10, 15, 20, 25 };
        int left = 0, right = arr3.Length - 1;
        int search = 20;
        bool present = false;

        while (left <= right)
        {
            int mid = (left + right) / 2;

            if (arr3[mid] == search)
            {
                present = true;
                break;
            }
            else if (search < arr3[mid])
                right = mid - 1;
            else
                left = mid + 1;
        }

        if (present)
            Console.WriteLine("Element Found (Binary Search)");
        else
            Console.WriteLine("Element Not Found (Binary Search)");
    }
}



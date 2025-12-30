using System;

class Program
{
   static void Main()
   {
       //1.check pallindrome
       int num = 1221;
       int temp = num, rev = 0;

       while (temp > 0)
       {
           int digit = temp % 10;
           rev = rev * 10 + digit;
           temp = temp / 10;

       }
       if (rev == num)
           Console.WriteLine("Palindrome Number");
       else
           Console.WriteLine("Not a palindrome.");

       //2.count vowels and consonants 
       string s = "ishaa";
       int vowles = 0, consonants = 0;

       s = s.ToLower();
       for (int i = 0; i < s.Length; i++)
       {
           if ("aeiou".Contains(s[i]))
               vowles++;
           else if (s[i] >= 'a' && s[i] <= 'z')
               consonants++;
       }
       Console.WriteLine("Vowels = " + vowels);
       Console.WriteLine("Consonants = " + consonants);

       //3.frequency of each element in array
       int[] arr - { 1,2,3,3,4,5,6,6,7,7,7,8};
       bool[] visited = new bool[arr.Length];
       for (int i = 0; i < arr.Length; i++)
       {
           if (visited[i] = true)
               continue;

           int count = 1;


         for (int j = int + 1; j < arr.Length; j++)
         {
               if (arr[i] == arr[j])
               {
                   visited[j] = true;
                   count++;
               }
         }
           Console.WriteLine(arr[i] + "->" + count);
       }
       //.remove duplicate from array
       int[] arr = { 1, 2, 3, 4, 5, 5, 6, 7, 7, 8 };
       int n = arr.Length;

       int[] temp = new int[n];
       int j = 0;
       for (int i = 0; i < n; i++)
       {
           bool isDuplicate = false;

           for (int k = 0; k < j; k++)
           {
               if (arr[i] == temp[k])
               {
                   isDuplicate = true;
                   break;
               }
           }
           if (!isDuplicate)
           {
               temp[j] = arr[i];
               j++;
           }
           
//        }
       Console.WriteLine("Array after removing duplicates:");
       for (int i = 0; i < j, i++)
           Console.WriteLine(temp[i] + " ");
       Console.WriteLine();

       //5.2nd largest element in an array without sorting
       int[] arr3 = { 10, 25, 5, 40, 30 };
       int first = int.MinValue, second = int.MinValue;

       for (int i = 0; i < arr3.Length; i++)
       {
           if (arr3[i] > first)
           {
               second = first;
               first = arr3[i];

           }
           else if (arr3[i] > second && arr3[i] != first)
           {
               second = arr3[i];
           }
       }
       Console.WriteLine("Second Largest = " + second);
   }
    
    
}





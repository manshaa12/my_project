public class Class1
{
    
    public static void Main()
    {
        // 1. Check if a number is greater than 50
        int number1 = 65;
        if (number1 > 50)
            Console.WriteLine("1. Number is greater than 50");
        else
            Console.WriteLine("1. Number is not greater than 50");

        // 2. Check if age is above 60
        int age1 = 62;
        if (age1 > 60)
            Console.WriteLine("2. Person is above 60");
        else
            Console.WriteLine("2. Person is 60 or below");

        // 3. Check even or odd
        int number2 = 17;
        if (number2 % 2 == 0)
            Console.WriteLine("3. Number is Even");
        else
            Console.WriteLine("3. Number is Odd");

        // 4. Check pass or fail (Pass >= 40)
        int marks1 = 45;
        if (marks1 >= 40)
            Console.WriteLine("4. Student has Passed");
        else
            Console.WriteLine("4. Student has Failed");

        // 5. Grade assignment
        int marks2 = 72;
        if (marks2 > 80)
            Console.WriteLine("5. Distinction");
        else if (marks2 >= 60)
            Console.WriteLine("5. First Class");
        else if (marks2 >= 40)
            Console.WriteLine("5. Pass");
        else
            Console.WriteLine("5. Fail");

        // 6. Largest of three numbers
        int a = 25, b = 40, c = 30;
        if (a > b && a > c)
            Console.WriteLine("6. A is the largest");
        else if (b > c)
            Console.WriteLine("6. B is the largest");
        else
            Console.WriteLine("6. C is the largest");

        // 7. Login validation
        string username = "admin";
        string password = "1234";

        if (username == "admin")
        {
            if (password == "1234")
                Console.WriteLine("7. Login Successful");
            else
                Console.WriteLine("7. Incorrect Password");
        }
        else
        {
            Console.WriteLine("7. Invalid Username");
        }

        // 8. Loan eligibility check
        int age2 = 25;
        int salary = 35000;

        if (age2 >= 21 && salary >= 30000)
            Console.WriteLine("8. Loan Eligible");
        else
            Console.WriteLine("8. Loan Not Eligible");
    }


}



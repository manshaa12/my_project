using System;
using System.Reactive.Linq;

class exercises
{
    static void Main()
    {
        Console.WriteLine("===== Task 1: Interval Tick Every 2 Seconds =====");

        var tickStream = Observable.Interval(TimeSpan.FromSeconds(2));

        var tickSubscription = tickStream.Subscribe(x =>
        {
            Console.WriteLine($"Tick {x}");
        });


        Console.WriteLine("\n===== Task 2: Multiply Each Number by 5 =====");

        var numberStream = Observable.Range(1, 5);

        var multipliedStream = numberStream.Select(x => x * 5);

        multipliedStream.Subscribe(x =>
        {
            Console.WriteLine(x);
        });


        Console.WriteLine("\n===== Task 3: Count Values from 1 to 20 =====");

        var countStream = Observable.Range(1, 20);

        countStream.Count().Subscribe(count =>
        {
            Console.WriteLine("Total values emitted = " + count);
        });


        Console.WriteLine("\n===== Task 4: Names Starting With 'A' =====");

        string[] names = { "Amit", "Bob", "Anita", "Chris", "Arjun", "David" };

        var nameStream = names.ToObservable();

        var filteredStream = nameStream.Where(name => name.StartsWith("A"));

        filteredStream.Subscribe(name =>
        {
            Console.WriteLine(name);
        });


        Console.WriteLine("\nProgram is running... press Enter to exit.");
        Console.ReadLine();

        tickSubscription.Dispose();
    }
}
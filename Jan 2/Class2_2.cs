using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
class Class2_2
{
    //1.Async method wairs 2 secs and print message
    static async Task Main()
    {
        await SayMessage();
    }
    static async Task SayMessage()
    {
        await Task.Delay(2000);
        Console.WriteLine("Task completed");
    }

    //2.Asycn method return integer after delay
    static async Task Main()
    {
        int result = await getNumber();
        Console.WriteLine("Returned value = " + result);


    }
    static async Task<int> getNumber()
    {
        await Task.Delay(1000);
        return 25;
    }

    //3.call async method twice sequentially
    static async Task Main()
    {
        var start = DateTime.Now;
        await DoWork();
        await DoWork();

        Console.WriteLine("Total Time = " + (DateTime.Now - start).TotalSeconds + "s");
    }
    static async Task DoWork()
    {
        await Task.Delay(1000);
        Console.WriteLine("Task Finished");
    }
    //4.call same sync method twice in parallel
    static async Task Main()
    {
        var start = DateTime.Now;
        Task t1 = DoWork();
        Task t2 = DoWork();

        Console.WriteLine("Total Time = " + (DateTime.Now - start).TotalSeconds + "s");
    }
    static async Task DoWork()
    {
        await Task.Delay(1000);
        Console.WriteLine("Task Finished");
    }

    //5.Async method throws exception , handle with try - catch
    static async Task Main()
    {
        try
        {
            await riskyTask();

        }
        catch (Exception ex)
        {
            Console.WriteLine("Caught exception" + ex.Message);
        }
    }
    static async Task riskyTask()
    {
        await Task.Delay(1000);
        throw new Exception("SOmething went wrong");
    }

    //6.Two async methods run independently
    static async Task Main()
    {
        Task t1 = TaskA();
        Task t2 = TaskB();
        await Task.WhenAll(t1, t2);
        Console.WriteLine("Both tasks are completed");
    }
    static async Task TaskA()
    {
        await Task.Delay(1000);
        Console.WriteLine("Task A finished.");
    }
    static async Task TaskB()
    {
        await Task.Delay(2000);
        Console.WriteLine("Task A finished.");
    }

}
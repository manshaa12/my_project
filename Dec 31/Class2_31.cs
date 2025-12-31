using System;
using System.Threading;

class Class2_31
{
    static bool stop = false, pause = false;
    static void Main()
    {
        //1.Managing thread life cycle
        Thread worker = new Thread(() =>
        {
            Console.WriteLine("Worker thread started");
            Thread.Sleep(2000);
            Console.WriteLine("Worker thread finished");
        });
        Console.WriteLine("Main : starting worker thread");

        worker.Start();
        worker.Join();
        Console.WriteLine("Main : worker thread completed");


        //2.starting ,pausing , and stopping threads
        Thread t = new Thread(() =>
        {
            int i = 1;
            while (!stop)
            {
                if (!pause)
                    Console.WriteLine("Work" + i++);
                Thread.Sleep(500);

            }
        });
        t.Start();
        Console.WriteLine("P = Pause | R = Resume | S = Stop");
        while (true)
        {
            char k = Console.ReadKey(true).KeyChar;
            if (k == 'p') pause = true;
            else if (k == 'r') pause = false;
            else if (k == 's') { stop = true; break; }
        }
        t.Join();




        //3.using threadsate property
        Thread t = new Thread(() =>
        {
            Console.WriteLine("Thread running..");
            Thread.Sleep(2000);
            Console.WriteLine("Thread exiting..");

        });
        Console.WriteLine("State before Start:" + t.ThreadState);

        t.Start();
        Thread.Sleep(500);
        Console.WriteLine("State after start:" + t.ThreadState);

        t.Join();
        Console.WriteLine("State after completion:" + t.ThreadState);
    
    }
}

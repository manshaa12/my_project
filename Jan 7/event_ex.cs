using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2
{
    //event data class
    public class ProcessEventArgs : EventArgs
    {
        public string Message { get; set; }
    }

    //2 publisher class
    public class Process
    {
        //declaring an event
        public event EventHandler<ProcessEventArgs> ProcessCompleted;

        public void Start()
        {
            Console.WriteLine("Process started...");

            //simulate work
            System.Threading.Thread.Sleep(1000);

            //raising the event
            OnProcessCompleted("the process finished successfully!");
        }
        //method whose job is to raise the event
        protected virtual void OnProcessCompleted(string msg)
        {
            ProcessCompleted?.Invoke(
                this,
                new ProcessEventArgs {  Message = msg }
                );
        }
    }
    //subscriber class
    public class event_ex
    {
        static void Main()
        {
            Process p = new Process();
            //subscribing to the event
            p.ProcessCompleted += P_ProcessCompleted;
            p.Start();
            Console.ReadLine();
        }
        //handling the event
        private static void P_ProcessCompleted(object sender,ProcessEventArgs e)
        {
            Console.WriteLine("Evnet recieved.");
            Console.WriteLine(e.Message);

        }

    }
}

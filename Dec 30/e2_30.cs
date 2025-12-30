using System;

class e2_30
{

    static void Main()
    {
        //1.create a stack,push 5 nos,print
        Stack<int> stack = new Stack<int>();
        stack.Push(10);
        stack.Push(20);
        stack.Push(30);
        stack.Push(40);
        stack.Push(50);

        foreach (int n in stack)
            Console.WriteLine(n);


        //2.pop the top element and display the rest

        stack.Pop();

        Console.WriteLine("stack after Pop:");
        foreach (int n in stack)
            Console.WriteLine(n);

        //3.peek the top element
        int top = stack.Peek();
        Console.WriteLine("top element = {top}");


        //4.check empty before pop
        if (stack.Count > 0)
        {
            stack.Pop();
            Console.WriteLine("Pop done ");

        }
        else
        {
            Console.WriteLine("stack is empty");


        }

        //5.reverse a string
        string text = "Hello world";
        Stack<char> schar = new Stack<char>();
        foreach (char c in text)
            schar.Push(c);
        string reversed = "";
        while (schar.Count > 0)
        {
            reversed += schar.Pop();

        }
        Console.Write("reversed string :{reversed}");

        //6.create a queue,enqueue 5 nos ,print
        Queue<int> queue = new Queue<int>();
        queue.Enqueue(5);
        queue.Enqueue(10);
        queue.Enqueue(20);
        queue.Enqueue(30);
        queue.Enqueue(50);
        foreach (int n in queue)
            Console.WriteLine(n);

        //7.dequeue 2 elements and print remaining
        queue.Dequeue();
        queue.Dequeue();
        foreach (int n in queue)
        {
            Console.WriteLine(n);
        }

        //8.Peek the front element without removing
        int front = queue.Peek();
        Console.WriteLine("Front element = {front}");

        //9. check empty before dequeue
        if (queue.Count > 0)
        {
            queue.Dequeue();
            Console.WriteLine("Dequeue successful");

        }
        else
        {
            Console.WriteLine("Queue is empty");
        }

        //10.simulate printer queue
        Queue<string> pqueue = new Queue<string>();
        pqueue.Enqueue("doc1.pdf");
        pqueue.Enqueue("doc2.pdf");
        pqueue.Enqueue("class.xlsx");

        while (pqueue.Count > 0)
        {

            string doc = pqueue.Dequeue();
            Console.WriteLine("processing: " + doc);
        }
    }

}





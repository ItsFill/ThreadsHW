using System;
using System.Threading;
using System.Linq;
using System.Collections.Generic;


public class Example1
{
    public void countOfNumber(int start, int end)
    {
        for (int i = start; i <= end; i++)
        {
            Console.WriteLine(i);
        }
    }
}


class Program
{
    static int min;
    static int max;
    static double avg;
    
    static void Main(string[] args)
    {
        Example1 exam1 = new Example1();
        int start;
        int end;
        
        Console.Write("Enter from wich number start: ");
        start = int.Parse(Console.ReadLine());
        Console.Write("Enter from wich number end: ");
        end = int.Parse(Console.ReadLine());

        Console.WriteLine("Input count of treads: ");
        int threadsCount = int.Parse(Console.ReadLine());
        
        for (int i = 0; i < threadsCount; i++)
        {
            int threadNum = i + 1; 
    
            Thread t = new Thread(() => {
                Console.WriteLine($"--- Thread {threadNum} started ---");
                exam1.countOfNumber(start, end);
            });
    
            t.Start();
        }
        
        Thread Example1 = new Thread(() => exam1.countOfNumber(start, end));
        Example1.Start();

        List<int> nums = new List<int>(10000);
        Random rnd = new Random();
        
        for (int i = 0; i < nums.Capacity; i++)
        {
            nums.Add(rnd.Next(-1000, 1000));
        }
        
        Thread thread1E2 = new Thread(() => min = nums.Min());
        Thread thread2E2 = new Thread(() => max = nums.Max());
        Thread thread3E2 = new Thread(() => avg = nums.Average());
        
        thread1E2.Start();
        thread2E2.Start();
        thread3E2.Start();
        
        thread1E2.Join();
        thread2E2.Join();
        thread3E2.Join();
        
        Console.WriteLine($"Min: {min}");
        Console.WriteLine($"Max: {max}");
        Console.WriteLine($"Avg: {avg}");
        
    }
}
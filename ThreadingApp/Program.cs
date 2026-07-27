using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== THREADING VS ASYNC/AWAIT LAB ===\n");

        RunThreadingSimulation();

        Console.WriteLine("\n-----------------------------------\n");

        RunAsyncAwaitSimulation().Wait();

        Console.WriteLine("\nLab completed. Press any key to exit.");
        Console.ReadKey();
    }

    // THREADING (Blocking)
    static void RunThreadingSimulation()
    {
        Console.WriteLine("Threading Simulation Started");

        Stopwatch stopwatch = Stopwatch.StartNew();
        Thread[] threads = new Thread[5];

        for (int i = 0; i < 5; i++)
        {
            int taskId = i + 1;
            threads[i] = new Thread(() => SimulateWork(taskId));
            threads[i].Start();
        }

        foreach (var thread in threads)
            thread.Join();

        stopwatch.Stop();
        Console.WriteLine($"Threading completed in {stopwatch.ElapsedMilliseconds} ms");
    }

    static void SimulateWork(int taskId)
    {
        Console.WriteLine($"[Thread {Thread.CurrentThread.ManagedThreadId}] Task {taskId} started");
        Thread.Sleep(2000);
        Console.WriteLine($"[Thread {Thread.CurrentThread.ManagedThreadId}] Task {taskId} finished");
    }

    // ASYNC/AWAIT (Non-blocking)
    static async Task RunAsyncAwaitSimulation()
    {
        Console.WriteLine("Async/Await Simulation Started");

        Stopwatch stopwatch = Stopwatch.StartNew();
        Task[] tasks = new Task[5];

        for (int i = 0; i < 5; i++)
        {
            int taskId = i + 1;
            tasks[i] = SimulateWorkAsync(taskId);
        }

        await Task.WhenAll(tasks);

        stopwatch.Stop();
        Console.WriteLine($"Async/Await completed in {stopwatch.ElapsedMilliseconds} ms");
    }

    static async Task SimulateWorkAsync(int taskId)
    {
        Console.WriteLine($"[Task {taskId}] started on Thread {Thread.CurrentThread.ManagedThreadId}");
        await Task.Delay(2000); // Non-blocking I/O
        Console.WriteLine($"[Task {taskId}] finished on Thread {Thread.CurrentThread.ManagedThreadId}");
    }
}
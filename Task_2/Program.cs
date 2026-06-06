using System;
using System.Threading;
using System.Threading.Tasks;

public static class Server
{
    private static int _count = 0;
    private static readonly ReaderWriterLockSlim _lock = new();

    public static int GetCount() 
    {
        _lock.EnterReadLock();
        try 
        {
            return _count;
        }
        finally {
            _lock.ExitReadLock();
        }
    }

    public static void AddToCount(int value) {
        _lock.EnterWriteLock();
        try 
        {
            _count += value;
        }
        finally 
        {
            _lock.ExitWriteLock();
        }
    }
}

class Program
{
    static async Task Main() 
    {
        var random = new Random();
        var tasks = new Task[20];
        //запускаем читателей/писателей хаотично
        for (int i = 0; i < tasks.Length; i++) 
        {
            int id = i;
            tasks[i] = Task.Run(async () => 
            {
                if (random.Next(3) > 0) 
                {
                    Console.WriteLine($"{DateTime.Now:HH:mm:ss.fff} "
                                     +$"| Reader {id} | GetCount = {Server.GetCount()}");
                }
                else 
                {
                    int val = random.Next(1, 10);
                    Server.AddToCount(val);
                    Console.WriteLine($"{DateTime.Now:HH:mm:ss.fff} "
                                     +$"| Writer {id} | AddToCount({val})");
                }
            });
        }
        await Task.WhenAll(tasks);
        Console.WriteLine($"\nFinal count: {Server.GetCount()}");
    }
}
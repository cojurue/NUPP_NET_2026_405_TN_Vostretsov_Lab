namespace VetClinic.Common.Services;

// ЛР №2: Приклади використання примітивів синхронізації (lock, SemaphoreSlim, AutoResetEvent)
public static class SyncPrimitivesDemo
{
    // 1. lock — захист спільного лічильника від стану гонки (race condition)
    public static int RunLockDemo(int iterations = 1000)
    {
        int sharedCounter = 0;
        object lockObj = new();

        Parallel.For(0, iterations, _ =>
        {
            lock (lockObj)
            {
                sharedCounter++;
            }
        });

        return sharedCounter;
    }

    // 2. SemaphoreSlim — обмеження кількості одночасних потоків у критичній секції
    public static async Task<int> RunSemaphoreDemoAsync(int totalTasks = 8, int maxConcurrent = 2)
    {
        using var semaphore = new SemaphoreSlim(maxConcurrent, maxConcurrent);
        int currentInside = 0;
        int peakInside = 0;
        object peakLock = new();

        var tasks = Enumerable.Range(1, totalTasks).Select(async _ =>
        {
            await semaphore.WaitAsync();
            try
            {
                int now = Interlocked.Increment(ref currentInside);
                lock (peakLock)
                {
                    if (now > peakInside)
                        peakInside = now;
                }

                await Task.Delay(25);
            }
            finally
            {
                Interlocked.Decrement(ref currentInside);
                semaphore.Release();
            }
        });

        await Task.WhenAll(tasks);
        return peakInside;
    }

    // 3. AutoResetEvent — сигналізація між робочим і основним потоками
    public static string RunAutoResetEventDemo()
    {
        using var signal = new AutoResetEvent(false);
        string result = string.Empty;

        var worker = new Thread(() =>
        {
            Thread.Sleep(50);
            result = "Сигнал отримано від фонового потоку";
            signal.Set();
        });

        worker.Start();
        signal.WaitOne(TimeSpan.FromSeconds(2));
        worker.Join();

        return result;
    }
}

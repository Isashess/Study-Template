using System.Diagnostics;
using Study.LabWork2.Abstractions.Feature.Task1.SubTask1.DtoModels;

namespace Study.LabWork2.Feature.Task1.SubTask1;

internal static class PrimeCounterRunner
{
    public static PrimeCountResultDto CountPrimes(
        int start,
        int end,
        int threadCount,
        string synchronizationType,
        Action<Action> runSynchronized)
    {
        if (end < start)
            throw new ArgumentException("Конец диапазона не может быть меньше начала.", nameof(end));

        if (threadCount <= 0)
            throw new ArgumentOutOfRangeException(nameof(threadCount), "Количество потоков должно быть положительным.");

        int numbersCount = end - start + 1;
        int actualThreadCount = Math.Min(threadCount, numbersCount);
        var partitions = CreatePartitions(start, end, actualThreadCount);
        var foundPrimes = new List<int>();
        var threads = new Thread[actualThreadCount];
        int primeCount = 0;

        var stopwatch = Stopwatch.StartNew();

        for (int i = 0; i < actualThreadCount; i++)
        {
            (int partitionStart, int partitionEnd) = partitions[i];

            threads[i] = new Thread(() =>
            {
                for (int number = partitionStart; number <= partitionEnd; number++)
                {
                    Console.WriteLine($"[{synchronizationType}] Поток {Thread.CurrentThread.ManagedThreadId} проверяет число {number}");

                    if (!IsPrime(number))
                        continue;

                    runSynchronized(() =>
                    {
                        primeCount++;
                        foundPrimes.Add(number);
                        Console.WriteLine($"[{synchronizationType}] Поток {Thread.CurrentThread.ManagedThreadId} нашел простое число {number}");
                    });
                }
            });
        }

        foreach (Thread thread in threads)
            thread.Start();

        foreach (Thread thread in threads)
            thread.Join();

        stopwatch.Stop();

        return new PrimeCountResultDto
        {
            PrimeCount = primeCount,
            ExecutionTime = stopwatch.Elapsed,
            ThreadCount = actualThreadCount,
            SynchronizationType = synchronizationType,
            FoundPrimes = foundPrimes.Order().ToList(),
        };
    }

    private static (int Start, int End)[] CreatePartitions(int start, int end, int threadCount)
    {
        int numbersCount = end - start + 1;
        int baseSize = numbersCount / threadCount;
        int extraNumbers = numbersCount % threadCount;
        int currentStart = start;
        var partitions = new (int Start, int End)[threadCount];

        for (int i = 0; i < threadCount; i++)
        {
            int size = baseSize + (i < extraNumbers ? 1 : 0);
            int currentEnd = currentStart + size - 1;
            partitions[i] = (currentStart, currentEnd);
            currentStart = currentEnd + 1;
        }

        return partitions;
    }

    private static bool IsPrime(int number)
    {
        if (number < 2)
            return false;

        if (number == 2)
            return true;

        if (number % 2 == 0)
            return false;

        int limit = (int)Math.Sqrt(number);
        for (int divisor = 3; divisor <= limit; divisor += 2)
        {
            if (number % divisor == 0)
                return false;
        }

        return true;
    }
}

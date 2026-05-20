using Study.LabWork2.Abstractions.Feature.Task1.SubTask1;
using Study.LabWork2.Feature.Task1.SubTask1;
using Study.LabWork2.Feature.Task1.SubTask2;

namespace Study.LabWork2;

public static class Program
{
    public static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("Лабораторная работа 2");
        Console.WriteLine("1 - Задание 1.1: подсчет простых чисел");
        Console.WriteLine("2 - Задание 1.2: обработка наборов чисел");
        Console.Write("Выберите пункт: ");

        string choice = Console.ReadLine() ?? string.Empty;

        switch (choice)
        {
            case "1":
                RunPrimeCounters();
                break;
            case "2":
                RunNumberSetProcessor();
                break;
            default:
                Console.WriteLine("Неизвестный пункт меню.");
                break;
        }
    }

    private static void RunPrimeCounters()
    {
        const int start = 1;
        const int end = 10_000;
        const int threadCount = 4;

        IPrimeCounter[] counters =
        [
            new MonitorService(),
            new MutexService(),
            new SemaphoreService(),
        ];

        foreach (IPrimeCounter counter in counters)
        {
            Console.WriteLine();
            Console.WriteLine($"Запуск версии: {counter.GetVersionName()}");
            var result = counter.CountPrimes(start, end, threadCount);
            Console.WriteLine(result);
        }
    }

    private static void RunNumberSetProcessor()
    {
        var processor = new NumberSetProcessor();
        processor.Process();
        var result = processor.GetResult();

        foreach (var entry in result.Results)
            Console.WriteLine(entry);

        Console.WriteLine($"Общий итог: {result.TotalSum}");
        Console.WriteLine($"Обработано наборов: {result.ProcessedSetsCount}");
        Console.WriteLine($"Время выполнения: {result.ExecutionTime.TotalMilliseconds:F2} мс");
    }
}

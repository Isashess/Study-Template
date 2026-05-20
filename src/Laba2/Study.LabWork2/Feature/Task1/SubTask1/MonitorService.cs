using Study.LabWork2.Abstractions.Feature.Task1.SubTask1;
using Study.LabWork2.Abstractions.Feature.Task1.SubTask1.DtoModels;

namespace Study.LabWork2.Feature.Task1.SubTask1;

/// <summary>
/// Версия 1. Использует Monitor (lock) для синхронизации
/// </summary>
public sealed class MonitorService : IPrimeCounter
{
    public PrimeCountResultDto CountPrimes(int start, int end, int threadCount)
    {
        var locker = new object();

        return PrimeCounterRunner.CountPrimes(
            start,
            end,
            threadCount,
            GetVersionName(),
            action =>
            {
                lock (locker)
                {
                    action();
                }
            });
    }

    public string GetVersionName() => "Monitor (lock)";
}

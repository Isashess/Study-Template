namespace Study.LabWork2.UnitTests.Feature.Task1.SubTask1;

using Study.LabWork2.Feature.Task1.SubTask1;

[TestFixture]
public sealed class MonitorServiceTests
{
    [Test]
    public void CountPrimes_ReturnsExpectedResult()
    {
        var service = new MonitorService();

        var result = service.CountPrimes(1, 100, 4);

        Assert.That(result.PrimeCount, Is.EqualTo(25));
        Assert.That(result.FoundPrimes, Has.Count.EqualTo(25));
        Assert.That(result.FoundPrimes, Is.Ordered);
        Assert.That(result.ThreadCount, Is.EqualTo(4));
        Assert.That(result.SynchronizationType, Is.EqualTo("Monitor (lock)"));
    }
}

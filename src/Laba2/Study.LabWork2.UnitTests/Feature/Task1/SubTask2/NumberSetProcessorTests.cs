namespace Study.LabWork2.UnitTests.Feature.Task1.SubTask2;

using Study.LabWork2.Feature.Task1.SubTask2;

[TestFixture]
public sealed class NumberSetProcessorTests
{
    [Test]
    public void Process_ProducesResultForAllStoredSets()
    {
        var processor = new NumberSetProcessor();

        processor.Process();
        var result = processor.GetResult();

        Assert.That(result.ProcessedSetsCount, Is.EqualTo(15));
        Assert.That(result.Results, Has.Count.EqualTo(15));
        Assert.That(result.Results.Select(entry => entry.SetNumber), Is.EqualTo(Enumerable.Range(1, 15)));
        Assert.That(result.Results, Has.All.Property(nameof(Abstractions.Feature.Task1.SubTask2.DtoModels.ResultEntryDto.Sum)).GreaterThan(0));
        Assert.That(result.TotalSum, Is.EqualTo(result.Results.Sum(entry => entry.Sum)));
    }
}

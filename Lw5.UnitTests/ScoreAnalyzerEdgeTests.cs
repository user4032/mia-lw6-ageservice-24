using Lw5.ConsoleApp.Services;
using Xunit;
namespace Lw5.UnitTests;
public class ScoreAnalyzerEdgeTests
{
    [Theory]
    [InlineData(double.NaN)] [InlineData(double.PositiveInfinity)] [InlineData(double.NegativeInfinity)]
    public void InvalidScore_AverageAndMedian_Throw(double score)
    {
        var service = new ScoreAnalyzer();
        Assert.Throws<ArgumentOutOfRangeException>(() => service.GetAverage([score]));
        Assert.Throws<ArgumentOutOfRangeException>(() => service.GetMedian([score]));
    }
    [Theory]
    [InlineData(-1)] [InlineData(101)] [InlineData(double.NaN)]
    public void InvalidThreshold_PassAndReport_Throw(double threshold)
    {
        var service = new ScoreAnalyzer();
        Assert.Throws<ArgumentOutOfRangeException>(() => service.IsPassed([70], threshold));
        Assert.Throws<ArgumentOutOfRangeException>(() => service.FormatReport("Denys", [70], threshold));
    }
    [Theory]
    [InlineData(null)] [InlineData("")] [InlineData("  ")]
    public void InvalidName_Report_Throws(string? name)
    {
        var service = new ScoreAnalyzer();
        Assert.Throws<ArgumentException>(() => service.FormatReport(name!, [70]));
    }
    [Fact]
    public void Median_NullOrEmpty_Throws()
    {
        var service = new ScoreAnalyzer();
        Assert.Throws<ArgumentNullException>(() => service.GetMedian(null!));
        Assert.Throws<ArgumentException>(() => service.GetMedian([]));
    }
    [Fact]
    public void LimitsAndRounding_AverageMedianAndPass_AreCorrect()
    {
        var service = new ScoreAnalyzer();
        double[] scores = [100, 0];
        var median = service.GetMedian(scores);
        Assert.Equal(50, median);
        Assert.Equal(new double[] {100, 0}, scores);
        Assert.Equal(66.67, service.GetAverage([100,100,0]));
        Assert.True(service.IsPassed([60]));
        Assert.False(service.IsPassed([59.99]));
        Assert.Contains("FAILED", service.FormatReport("Denys", [0]));
    }
}

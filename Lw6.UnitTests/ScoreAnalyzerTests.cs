using System.Collections;
using Lw6.ConsoleApp.Services;
using Xunit;

namespace Lw6.UnitTests;

public class ScoreAnalyzerTests
{
    public static IEnumerable<object[]> ThresholdCases =>
        new List<object[]>
        {
            new object[] { new double[] { 60.0, 60.0 }, 60.0, true },
            new object[] { new double[] { 59.0, 60.0 }, 60.0, false },
            new object[] { new double[] { 85.0, 90.0 }, 85.0, true }
        };

    [Fact]
    public void GetAverage_ValidScores_ReturnsExpectedAverageAndReferenceChecks()
    {
        var analyzer1 = new ScoreAnalyzer();
        var analyzer2 = analyzer1;
        var analyzer3 = new ScoreAnalyzer();
        double[] scores = [80.0, 90.0, 100.0];

        var average = analyzer1.GetAverage(scores);

        Assert.Equal(90.0, average);
        Assert.NotEqual(0.0, average);
        Assert.NotNull(scores);
        Assert.Same(analyzer1, analyzer2);
        Assert.NotSame(analyzer1, analyzer3);
        Assert.InRange(average, 60.0, 100.0);
        Assert.NotInRange(average, 0.0, 59.99);
    }

    [Fact]
    public void GetAverage_InvalidInputs_ThrowsExpectedExceptions()
    {
        var analyzer = new ScoreAnalyzer();
        IEnumerable<double>? nullScores = null;

        Assert.Null(nullScores);
        Assert.Throws<ArgumentNullException>(() => analyzer.GetAverage(nullScores!));
        Assert.Throws<ArgumentException>(() => analyzer.GetAverage([]));
        Assert.Throws<ArgumentOutOfRangeException>(() => analyzer.GetAverage([-5.0, 90.0]));
        Assert.Throws<ArgumentOutOfRangeException>(() => analyzer.GetAverage([80.0, 105.0]));
    }

    [Theory]
    [InlineData(new double[] { 70.0, 80.0 }, 60.0, true)]
    [InlineData(new double[] { 40.0, 50.0 }, 60.0, false)]
    public void IsPassed_InlineDataScenarios_ReturnsBooleanCondition(double[] scores, double threshold, bool expected)
    {
        var analyzer = new ScoreAnalyzer();
        var result = analyzer.IsPassed(scores, threshold);

        if (expected)
            Assert.True(result);
        else
            Assert.False(result);
    }

    [Theory]
    [MemberData(nameof(ThresholdCases))]
    public void IsPassed_MemberDataScenarios_MatchesExpected(double[] scores, double threshold, bool expected)
    {
        var analyzer = new ScoreAnalyzer();
        var actual = analyzer.IsPassed(scores, threshold);
        Assert.Equal(expected, actual);
    }

    [Theory]
    [ClassData(typeof(ScoreDataGenerator))]
    public void GetAverage_ClassDataScenarios_ReturnsExpectedAverage(double[] scores, double expectedAverage)
    {
        var analyzer = new ScoreAnalyzer();
        Assert.Equal(expectedAverage, analyzer.GetAverage(scores));
    }

    [Fact]
    public void GetMedian_OddAndEvenCollections_ReturnsCorrectMedian()
    {
        var analyzer = new ScoreAnalyzer();
        Assert.Equal(80.0, analyzer.GetMedian([100.0, 60.0, 80.0]));
        Assert.Equal(85.0, analyzer.GetMedian([70.0, 80.0, 90.0, 100.0]));
    }

    [Fact]
    public void FormatReport_ValidStudent_MatchesStringAssertions()
    {
        var analyzer = new ScoreAnalyzer();
        var report = analyzer.FormatReport("  Denys Ozhyhkovskyi  ", [80.0, 90.0, 100.0]);

        Assert.StartsWith("Student: Denys Ozhyhkovskyi", report);
        Assert.Contains("Avg: 90.00", report);
        Assert.Matches(@"^Student: .+ \| Avg: \d+\.\d{2} \| Status: (PASSED|FAILED)$", report);
    }
}

public class ScoreDataGenerator : IEnumerable<object[]>
{
    public IEnumerator<object[]> GetEnumerator()
    {
        yield return new object[] { new double[] { 100.0, 100.0 }, 100.0 };
        yield return new object[] { new double[] { 75.0, 85.0, 95.0 }, 85.0 };
        yield return new object[] { new double[] { 60.0, 70.0 }, 65.0 };
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

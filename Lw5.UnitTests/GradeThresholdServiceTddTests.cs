using Lw5.ConsoleApp.Services;
using Xunit;

namespace Lw5.UnitTests;

public class GradeThresholdServiceTddTests
{
    [Fact]
    public void CalculateWeightedScore_ValidInputs_ReturnsExpectedWeightedScore()
    {
        var service = new GradeThresholdService();

        var score = service.CalculateWeightedScore(80.0, 90.0);

        Assert.Equal(86.0, score);
    }

    [Theory]
    [InlineData(95.0, "A")]
    [InlineData(85.0, "B")]
    [InlineData(76.0, "C")]
    [InlineData(66.0, "D")]
    [InlineData(60.0, "E")]
    [InlineData(45.0, "FX")]
    public void ToEctsGrade_ValidScores_ReturnsExpectedLetter(double totalScore, string expectedGrade)
    {
        var service = new GradeThresholdService();
        Assert.Equal(expectedGrade, service.ToEctsGrade(totalScore));
    }

    [Theory]
    [InlineData(-1.0, 80.0, 0.4)]
    [InlineData(80.0, 101.0, 0.4)]
    [InlineData(80.0, 90.0, 1.5)]
    public void CalculateWeightedScore_OutOfRangeArguments_ThrowsArgumentOutOfRangeException(
        double coursework, double exam, double weight)
    {
        var service = new GradeThresholdService();
        Assert.Throws<ArgumentOutOfRangeException>(() => service.CalculateWeightedScore(coursework, exam, weight));
    }
}

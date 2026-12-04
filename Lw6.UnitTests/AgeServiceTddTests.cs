using Lw6.ConsoleApp.Services;
using Xunit;
namespace Lw6.UnitTests;
public class AgeServiceTddTests
{
    [Theory]
    [InlineData(0, false)]
    [InlineData(17, false)]
    [InlineData(18, true)]
    [InlineData(120, true)]
    public void IsAdult_BoundaryAge_ReturnsExpected(int age, bool expected)
    {
        var service = new AgeService();
        var result = service.IsAdult(age);
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(20, 40)]
    [InlineData(59, 1)]
    [InlineData(60, 0)]
    [InlineData(80, 0)]
    public void YearsToRetirement_ValidAge_ReturnsNonNegativeYears(int age, int expected)
    {
        var service = new AgeService();
        var result = service.YearsToRetirement(age);
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(121)]
    public void InvalidAge_BothMethods_ThrowArgumentOutOfRangeException(int age)
    {
        var service = new AgeService();
        Assert.Throws<ArgumentOutOfRangeException>(() => service.IsAdult(age));
        Assert.Throws<ArgumentOutOfRangeException>(() => service.YearsToRetirement(age));
    }
    [Theory]
    [InlineData(17)]
    [InlineData(121)]
    public void YearsToRetirement_InvalidRetirementAge_Throws(int retirementAge)
    {
        var service = new AgeService();
        Assert.Throws<ArgumentOutOfRangeException>(() => service.YearsToRetirement(30, retirementAge));
    }
    [Fact]
    public void YearsToRetirement_CustomThreshold_ReturnsExpected()
    {
        var service = new AgeService();
        var years = service.YearsToRetirement(60, 65);
        Assert.Equal(5, years);
    }
}

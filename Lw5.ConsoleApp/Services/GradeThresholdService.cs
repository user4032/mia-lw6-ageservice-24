namespace Lw5.ConsoleApp.Services;

public class GradeThresholdService
{
    private const double DefaultCourseworkWeight = 0.4;

    public double CalculateWeightedScore(double coursework, double exam, double courseworkWeight = DefaultCourseworkWeight)
    {
        ValidateScore(coursework, nameof(coursework));
        ValidateScore(exam, nameof(exam));
        if (double.IsNaN(courseworkWeight) || courseworkWeight is < 0.0 or > 1.0)
            throw new ArgumentOutOfRangeException(nameof(courseworkWeight), "Вага має бути в межах [0..1].");

        double examWeight = 1.0 - courseworkWeight;
        return Math.Round(coursework * courseworkWeight + exam * examWeight, 2);
    }

    public string ToEctsGrade(double totalScore)
    {
        ValidateScore(totalScore, nameof(totalScore));
        return totalScore switch
        {
            >= 90.0 => "A",
            >= 82.0 => "B",
            >= 74.0 => "C",
            >= 64.0 => "D",
            >= 60.0 => "E",
            _ => "FX"
        };
    }

    private static void ValidateScore(double value, string paramName)
    {
        if (double.IsNaN(value) || value is < 0.0 or > 100.0)
            throw new ArgumentOutOfRangeException(paramName, "Бал має бути в межах [0..100].");
    }
}

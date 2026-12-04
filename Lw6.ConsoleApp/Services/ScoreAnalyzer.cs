using System.Globalization;

namespace Lw6.ConsoleApp.Services;

public class ScoreAnalyzer
{
    private const double MinScore = 0.0;
    private const double MaxScore = 100.0;
    private const double DefaultPassThreshold = 60.0;

    public double GetAverage(IEnumerable<double> scores)
    {
        ArgumentNullException.ThrowIfNull(scores);
        var list = scores.ToList();
        if (list.Count == 0)
            throw new ArgumentException("Список балів не може бути порожнім.", nameof(scores));

        ValidateScoresRange(list);
        return Math.Round(list.Average(), 2);
    }

    public bool IsPassed(IEnumerable<double> scores, double passThreshold = DefaultPassThreshold)
    {
        ValidateThreshold(passThreshold);
        return GetAverage(scores) >= passThreshold;
    }

    public double GetMedian(IEnumerable<double> scores)
    {
        ArgumentNullException.ThrowIfNull(scores);
        var sorted = scores.OrderBy(s => s).ToList();
        if (sorted.Count == 0)
            throw new ArgumentException("Список балів не може бути порожнім.", nameof(scores));

        ValidateScoresRange(sorted);
        int mid = sorted.Count / 2;
        double median = sorted.Count % 2 == 0
            ? (sorted[mid - 1] + sorted[mid]) / 2.0
            : sorted[mid];

        return Math.Round(median, 2);
    }

    public string FormatReport(string studentName, IEnumerable<double> scores, double passThreshold = DefaultPassThreshold)
    {
        if (string.IsNullOrWhiteSpace(studentName))
            throw new ArgumentException("Ім'я студента обов'язкове.", nameof(studentName));

        ValidateThreshold(passThreshold);
        double avg = GetAverage(scores);
        string status = avg >= passThreshold ? "PASSED" : "FAILED";
        return $"Student: {studentName.Trim()} | Avg: {avg.ToString("0.00", CultureInfo.InvariantCulture)} | Status: {status}";
    }

    private static void ValidateScoresRange(IEnumerable<double> scores)
    {
        foreach (var score in scores)
        {
            if (double.IsNaN(score) || score is < MinScore or > MaxScore)
                throw new ArgumentOutOfRangeException(nameof(scores), $"Бал {score} виходить за межі [0..100].");
        }
    }

    private static void ValidateThreshold(double threshold)
    {
        if (double.IsNaN(threshold) || threshold is < MinScore or > MaxScore)
            throw new ArgumentOutOfRangeException(nameof(threshold), "Поріг складання має бути в межах [0..100].");
    }
}

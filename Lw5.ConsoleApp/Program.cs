using Lw5.ConsoleApp.Services;

var analyzer = new ScoreAnalyzer();
Console.WriteLine(analyzer.FormatReport("Ожиховський Денис", [85.0, 92.0, 88.0]));

var gradeService = new GradeThresholdService();
double total = gradeService.CalculateWeightedScore(80.0, 90.0);
Console.WriteLine($"Weighted Score: {total}, ECTS: {gradeService.ToEctsGrade(total)}");

var ageService = new AgeService();
Console.WriteLine($"Age 20: adult = {ageService.IsAdult(20)}, years to educational retirement threshold = {ageService.YearsToRetirement(20)}");

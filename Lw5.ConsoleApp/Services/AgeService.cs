namespace Lw5.ConsoleApp.Services;

public class AgeService
{
    public const int AdultAge = 18;
    public const int DefaultRetirementAge = 60;
    private const int MaximumAge = 120;

    public bool IsAdult(int age)
    {
        ValidateAge(age);
        return age >= AdultAge;
    }

    public int YearsToRetirement(int age, int retirementAge = DefaultRetirementAge)
    {
        ValidateAge(age);
        if (retirementAge < AdultAge || retirementAge > MaximumAge)
            throw new ArgumentOutOfRangeException(nameof(retirementAge));
        return Math.Max(0, retirementAge - age);
    }

    private static void ValidateAge(int age)
    {
        if (age < 0 || age > MaximumAge)
            throw new ArgumentOutOfRangeException(nameof(age), "Вік має бути в межах [0..120].");
    }
}

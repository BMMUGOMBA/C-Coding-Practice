// 7. Check Whether a Year Is a Leap Year
// Task: Decide whether a year is a leap year.
//   - Divisible by 4, except centuries, unless divisible by 400

namespace Practice.E07_LeapYear;

public static class Calendar
{
    public static bool IsLeap(int year) => year % 4 ==0 && (year %100 != 0 || year % 400 == 0);
}

public static class Demo
{
    public static void Run()
    {
        Check.Equal(true, Calendar.IsLeap(2024), "2024");
        Check.Equal(false, Calendar.IsLeap(1900), "1900");
        Check.Equal(true, Calendar.IsLeap(2000), "2000");
        Check.Equal(false, Calendar.IsLeap(2026), "2026");
    }
}
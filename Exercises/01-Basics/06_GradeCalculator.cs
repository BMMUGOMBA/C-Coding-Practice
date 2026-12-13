// 6. Build a Grade Calculator
// Task: Turn a score from 0 to 100 into a letter grade.
//   - 80+ A, 70-79 B, 60-69 C, 50-59 D, below 50 F
//   - Reject scores outside 0 to 100

namespace Practice.E06_GradeCalculator;

public static class Grades
{
    public static char Letter(int score) => score switch
    {
        < 0 or > 100 => throw new ArgumentOutOfRangeException(nameof(score)),
        >= 80 => 'A',
        >= 70 => 'B',
        >= 60 => 'C',
        >= 50 => 'D',
        _ => 'F'
    };
}

public static class Demo
{
    public static void Run()
    {
        Check.Equal('A', Grades.Letter(80), "80");
        Check.Equal('B', Grades.Letter(79), "79");
        Check.Equal('F', Grades.Letter(0), "0");
        Check.Throws<ArgumentOutOfRangeException>(() => Grades.Letter(101), "101");
    }
}
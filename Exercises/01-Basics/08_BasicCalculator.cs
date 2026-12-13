// 8. Build a Basic Calculator
// Task: Apply +, -, * or / to two numbers.
//   - Division by zero and unknown operators raise clear errors

namespace Practice.E08_BasicCalculator;

public static class Calculator
{
    public static decimal Apply(decimal a, char op, decimal b) => op switch
    {
        '+' => a + b,
        '-' => a - b,
        '*' => a * b,
        '/' when b == 0 => throw new DivideByZeroException(),
        '/' => a / b,
        _ => throw new ArgumentException($"Unknown operator '{op}'", nameof(op))
    };
}

public static class Demo
{
    public static void Run()
    {
        Check.Equal(7m, Calculator.Apply(3, '+', 4), "3+4");
        Check.Equal(2.5m, Calculator.Apply(5, '/', 2), "5/2");
        Check.Throws<DivideByZeroException>(() => Calculator.Apply(1, '/', 0), "1/0");
        Check.Throws<ArgumentException>(() => Calculator.Apply(1, '^', 2), "unknown");
    }
}
// 9. Calculate the Sum from 1 to N
// Task: Add the whole numbers from 1 to N.
//   - N of zero gives 0; negative N is rejected
//   - No overflow for large N

namespace Practice.E09_SumToN;

public static class Series
{
    public static long SumLoop(int n)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(n);
        long sum = 0;
        for (var i = 1; i <= n; i++) sum +=i;
        return sum;
    }

    public static long Sum(int n)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(n);
        return (long)n * (n + 1L) / 2;
    }
}

public static class Demo
{
    public static void Run()
    {
        Check.Equal(55L, Series.SumLoop(10), "loop 10");
        Check.Equal(55L, Series.Sum(10), "formula 10");
        Check.Equal(5000050000L, Series.Sum(100_000), "formula 100000");
    }
}


// 3. Calculate Simple Interest
// Task: Calculate the simple interest on a principal.
//   - Interest = principal x annual rate (percent) x years / 100
//   - No negative inputs; result rounded to 2 decimals

namespace Practice.E03_SimpleInterest;

public static class Interest
{
    public static decimal Simple (decimal principal, decimal ratePercent, decimal years)
    {
        if(principal < 0 || ratePercent < 0 || years < 0)
            throw new ArgumentException("Input cannot be negative");

        return  Math.Round(principal * ratePercent * years /100m, 2, MidpointRounding.AwayFromZero);
    }
    
}

public static class Demo
{
    public static void Run()
    {
        Check.Equal(150m, Interest.Simple(1000,5,3), "1000 at 5% for 3 years");
        Check.Throws<ArgumentException>(() => Interest.Simple(-1,5,1), "Negative Principal");
    }
}
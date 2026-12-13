// 2. Convert Celsius to Fahrenheit
// Task: Convert a temperature from Celsius to Fahrenheit.
//   - Formula F = C x 9 / 5 + 32
//   - Reject values below absolute zero (-273.15)

namespace Practice.E02_CelsiusToFahrenheit;

public class Temperature
{
    public static double ToFahrenheit(double celsius)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(celsius, -273.15);

        return celsius * 9.0 / 5.0 + 32;
    }
}

public static class Demo
{
    public static void Run()
    {
        Check.Equal(32.0, Temperature.ToFahrenheit(0), "0");

        Check.Equal(212.0, Temperature.ToFahrenheit(100), "100");

        Check.Equal(-40.0, Temperature.ToFahrenheit(-40), "-40");

        Check.Equal(
            true,
            Math.Abs(Temperature.ToFahrenheit(-273.15) - (-459.67)) < 0.000001,
            "absolute zero"
        );

        Check.Throws<ArgumentOutOfRangeException>(
            () => Temperature.ToFahrenheit(-300), 
            "below absolute zero");
    }
}
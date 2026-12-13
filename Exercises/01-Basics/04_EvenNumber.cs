// 4. Check Whether a Number Is Even
// Task: Return true when a whole number is even.
//   - Works for zero and negative numbers

namespace Practice.E04_EvenNumber;

public static class Numbers
{
    public static bool IsEven(int n) => n % 2 ==0;
}

public static class Demo
{
    public static void Run()
    {
        Check.Equal(true, Numbers.IsEven(0),"0");
        Check.Equal(false, Numbers.IsEven(-3),"-3");
        Check.Equal(true, Numbers.IsEven(14),"14");
    }
}
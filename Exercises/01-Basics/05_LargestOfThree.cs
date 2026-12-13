// 5. Find the Largest of Three Numbers
// Task: Return the largest of three integers.
//   - Handle equal and negative values

namespace Practice.E05_LargestOfThree;

public static class Numbers
{
    public static int Largest(int a, int b, int c) => Math.Max(a,Math.Max(a,b));

}

public static class Demo
{
    public static void Run()
    {
        Check.Equal(9, Numbers.Largest(3,9,4), "3, 9, 4");
        Check.Equal(-1, Numbers.Largest(-5,-1,-9), "All negative");
        Check.Equal(7, Numbers.Largest(7,7,2), "tie");
    }
}
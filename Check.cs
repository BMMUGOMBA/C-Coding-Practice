namespace Practice;

/// <summary>A very small assertion helper, so that no test package is needed.</summary>
public static class Check
{
    public static void Equal<T>(T expected, T actual, string label)
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
            throw new CheckFailed($"{label}: expected {expected}, got {actual}");
        Print(label, actual);
    }

    public static void Seq<T>(IEnumerable<T> expected, IEnumerable<T> actual, string label)
    {
        var (e, a) = (expected.ToList(), actual.ToList());
        if (!e.SequenceEqual(a))
            throw new CheckFailed($"{label}: expected [{string.Join(", ", e)}], got [{string.Join(", ", a)}]");
        Print(label, $"[{string.Join(", ", a)}]");
    }

    public static void True(bool condition, string label)
    {
        if (!condition) throw new CheckFailed(label);
        Print(label, "yes");
    }

    public static TException Throws<TException>(Action action, string label) where TException : Exception
    {
        try { action(); }
        catch (TException ex) { Print(label, ex.GetType().Name); return ex; }
        throw new CheckFailed($"{label}: expected {typeof(TException).Name}");
    }

    public static async Task ThrowsAsync<TException>(Func<Task> action, string label) where TException : Exception
    {
        try { await action(); }
        catch (TException ex) { Print(label, ex.GetType().Name); return; }
        throw new CheckFailed($"{label}: expected {typeof(TException).Name}");
    }

    public static bool Verbose { get; set; }
    private static void Print(string label, object? value)
    {
        if (Verbose) Console.WriteLine($"      {label} = {value ?? "null"}");
    }
}

public sealed class CheckFailed(string message) : Exception(message);

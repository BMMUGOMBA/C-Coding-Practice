using Practice;

// dotnet run            runs every exercise
// dotnet run -- 17      runs exercise 17 and shows its values
// dotnet run -- 26 35   runs exercises 26 to 35
var numbers = args.Select(int.Parse).ToArray();
var (from, to) = numbers.Length switch
{
    0 => (1, int.MaxValue),
    1 => (numbers[0], numbers[0]),
    _ => (numbers[0], numbers[1])
};
Check.Verbose = numbers.Length > 0;

int passed = 0, failed = 0;
foreach (var (number, title, run) in Catalogue.All.Where(x => x.Number >= from && x.Number <= to))
{
    Console.WriteLine($"{number,3}. {title}");
    try { await run(); passed++; }
    catch (Exception ex) { failed++; Console.WriteLine($"      FAILED: {ex.Message}"); }
}
Console.WriteLine($"\n{passed} passed, {failed} failed");
return failed == 0 && passed > 0 ? 0 : 1;

#:property TargetFramework=net11.0
#:property PublishAot=true
#:property OptimizationPreference=Speed
#:property InvariantGlobalization=true

using System.Diagnostics;
using System.Globalization;
using System.Text;
#pragma warning disable CS0649 // Field is never assigned to, and will always have its default value

namespace Aoc;

internal union Result(long, string);

internal abstract class AocBase
{
    public static int Execute(string[] filePaths, AocArgs aocArgs, Func<string, Result>  partOne, Func<string, Result> partTwo)
    {
        Console.WriteLine(aocArgs.Title);
        Console.WriteLine(aocArgs.AdventOfCode);

        Result resultPartOne = null!;
        Result resultPartTwo = null!;
            
        foreach (var file in filePaths)
        {
            Console.WriteLine($"\nFile: {file}\n");
            var input = File.ReadAllText($"{file}");
            var stopwatch = Stopwatch.StartNew();

            resultPartOne = partOne(input);
            PrintResult("1", GetResult(resultPartOne), stopwatch);

            resultPartTwo = partTwo(input);
            PrintResult("2", GetResult(resultPartTwo), stopwatch);
        }

        return Compare(resultPartOne, aocArgs.ExpectedPartOne) && Compare(resultPartTwo, aocArgs.ExpectedPartTwo) ? 0 : 1;
    }

    private static string GetResult(Result result)
    {
        return result switch
        {
            long l => l.ToString(),
            string s => s,
            _ => throw new UnreachableException()
        };
    }

    private static bool Compare(Result a, Result b)
    {
        return a.GetType() == b.GetType() && b.Value?.ToString() == a.Value?.ToString();
    }
    
    private static void PrintResult(string partNo, string result, Stopwatch sw)
    {
        sw.Stop();
        var stringBuilder = new StringBuilder();
        stringBuilder.Append($"Part {partNo} ");
        stringBuilder.Append($"Result: {result} ");
        stringBuilder.Append(CultureInfo.InvariantCulture, $"in {sw.Elapsed.TotalMilliseconds}ms");
        if (partNo == "1")
            stringBuilder.Append('\\');
        Console.WriteLine(stringBuilder.ToString());
        sw.Restart();
    }
}

internal record AocArgs
{
    internal string Title = null!;
    internal string AdventOfCode = null!;
    internal Result ExpectedPartOne;
    internal Result ExpectedPartTwo;
}
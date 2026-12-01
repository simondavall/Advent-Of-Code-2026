#!/user/bin/env -S dotnet --
#:include ../AocBase.cs
#:project ../AocHelper/AocHelper.csproj

using System.Runtime.InteropServices;
using AocHelper;

namespace Aoc.Day01;

internal abstract class Solution : AocBase
{
    private static readonly AocArgs AocArgs = new()
    {
        Title = "\n## Day 1: Dusty Shed ##",
        AdventOfCode = "https://adventofcode.com/2026/day/1",
        ExpectedPartOne = 182499840,
        ExpectedPartTwo = 138043584
    };

    private static int Main(string[] args)
    {
        if (args.Length == 0) {
            Console.Write("No input files specified in command line");
            return 1;
        }

        return Execute(args, AocArgs, PartOne, PartTwo);
    }

    private static Result PartOne(string input)
    {
        var codes = input.Split('\n', StringSplitOptions.RemoveEmptyEntries).ToIntArray();

        var dict = new Dictionary<int, int>();
        foreach (var code in codes) {
            ref var count = ref CollectionsMarshal.GetValueRefOrAddDefault(dict, code, out _);
            count++;
        }

        (int code, int count) first = default;
        (int code, int count) second = default;
        (int code, int count) third = default;
        
        foreach (var (code, count) in dict) {
            if (count < third.count)
                continue;
            
            if (count > first.count) {
                third = second;
                second = first;
                first = (code, count);
            }
            else if (count > second.count) {
                third = second;
                second = (code, count);
            }
            else if (count > third.count) {
                third = (code, count);
            }
        }
        
        return first.code * second.code * third.code;
    }

    private static Result PartTwo(string input)
    {
        var codes = input.Split('\n', StringSplitOptions.RemoveEmptyEntries).ToIntArray();

        var dict = new Dictionary<int, int>();
        foreach (var code in codes) {
            ref var count = ref CollectionsMarshal.GetValueRefOrAddDefault(dict, code, out _);
            count++;
        }

        (int code, int count) first = (int.MaxValue, int.MaxValue);
        (int code, int count) second = (int.MaxValue, int.MaxValue);
        (int code, int count) third = (int.MaxValue, int.MaxValue);
        
        foreach (var (code, count) in dict) {
            if (count > third.count)
                continue;
            
            if (count < first.count) {
                third = second;
                second = first;
                first = (code, count);
            }
            else if (count < second.count) {
                third = second;
                second = (code, count);
            }
            else if (count < third.count) {
                third = (code, count);
            }
        }
        
        return first.code * second.code * third.code;
    }
}
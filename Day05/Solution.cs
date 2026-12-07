#!/user/bin/env -S dotnet --
#:include ../AocBase.cs
#:project ../AocHelper/AocHelper.csproj

using System.Diagnostics;

namespace Aoc.Day05;

internal abstract class Solution : AocBase
{
    private static readonly AocArgs AocArgs = new()
    {
        Title = "\n## Day 5: Rhythmic Factory ##",
        AdventOfCode = "https://adventofcode.com/2026/day/5",
        ExpectedPartOne = 17893,
        ExpectedPartTwo = 45651060
    };

    private static int Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.Write("No input files specified in command line");
            return 1;
        }
        
        return Execute(args, AocArgs, PartOne, PartTwo);    
    }

    private static Result PartOne(string input)
    {
        const int buttonsPressed = 3;
        _visited = [];
        _cachedCalcValues = [];
        var buttons = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        HashSet<int> values = [0];
        var q = new PriorityQueue<(string button, int value), int>();
        foreach (var button in buttons) {
            q.Enqueue((button, 0), 0);
        }

        while (q.Count > 0) {
            if (!q.TryDequeue(out var current, out var level))
                throw new UnreachableException();
            
            if (level == buttonsPressed) {
                values.Add(current.value);
                continue;
            }

            var newValue = Calc(current.value, current.button);
            foreach (var button in buttons) {
                q.Enqueue((button, newValue), level + 1);
            }
        }
        
        return values.Sum();
    }

        
    private static Result PartTwo(string input)
    {
        _visited = [];
        _cachedCalcValues = [];
        var buttons = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        HashSet<int> values = [];
        var currentLevel = 0;
        var newValuesAdded = false;
        
        var q = new PriorityQueue<(string button, int value), int>();
        foreach (var button in buttons)
            q.Enqueue((button, 0), 0);

        while (q.Count > 0) {
            if (!q.TryDequeue(out var current, out var level))
                throw new UnreachableException();

            // check to see if any new values were added on the last level
            // if not we have reached the max number of values
            if (level != currentLevel) {
                if (!newValuesAdded)
                    break;
                currentLevel = level;
                newValuesAdded = false;
            }
            
            if (values.Add(current.value))
                newValuesAdded = true;

            if (!_visited.Add((current.value, current.button)))
                continue;
            
            var newValue = Calc(current.value, current.button);
            foreach (var button in buttons)
                q.Enqueue((button, newValue), level + 1);
        }
        
        return values.Sum();
    }
    
    private static HashSet<(int currentValue, string button)> _visited = [];
    private static Dictionary<(int value, string button), int> _cachedCalcValues = [];
    
    private static int Calc(int currentValue, string button)
    {
        if (_cachedCalcValues.ContainsKey((currentValue, button)))
            return _cachedCalcValues[(currentValue, button)];
        
        var retValue = 0;
        switch (button.Length) {
            case 3:
                var directValue = button[1] - 48;
                retValue = currentValue * 10 + directValue;
                break;
            case 4:
                var multValue = button[2] - 48;
                retValue = button[1] switch {
                    '*' => currentValue * multValue,
                    '/' => currentValue / multValue,
                    _ => throw new UnreachableException($"Unknown button value {button[2]}. Should be / ot *")
                };
                break;
            case 5:
                if (button == "[oct]") {
                    var octal = Convert.ToString(currentValue, 8);
                    retValue = int.Parse(octal);
                }
                break;
            case 6:
                if (button == "[bksp]") {
                    retValue = currentValue / 10;
                }
                else if (button[2] == '-') {
                    var char1 = button[1];
                    var char2 = button[4];
                    var str = currentValue.ToString();
                    var str2 = str.Replace(char1, char2);
                    retValue = int.Parse(str2);
                }
                else {
                    throw new UnreachableException("Unknown button value. Should be [bksp] or [A->B]");
                }

                break;
                
            default:
                throw new UnreachableException("Something went wrong");
        }

        if (retValue > 9999)
            retValue = currentValue;
        
        _cachedCalcValues.Add((currentValue, button), retValue);
        return retValue;
    }
}
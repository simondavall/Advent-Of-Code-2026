#!/user/bin/env -S dotnet --
#:include ../AocBase.cs
#:project ../AocHelper/AocHelper.csproj

using System.Text;

namespace Aoc.Day08;

internal abstract class Solution : AocBase
{
    private static readonly AocArgs AocArgs = new() {
        Title = "\n## Day 8: Word Pass ##",
        AdventOfCode = "https://adventofcode.com/2026/day/8",
        ExpectedPartOne = "ckscvtksgnvtkwks",
        ExpectedPartTwo = "kwcgnvvcsgnvtkwc"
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
        string[] lines = input.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        string seed = lines[0][6 ..];
        int passwordStart = int.Parse(lines[1][16 ..]) - 1;
        int passwordLength = int.Parse(lines[2][17 ..]);

        StringBuilder extendedString = new(seed);

        int n = 1;
        while (extendedString.Length < passwordLength + passwordStart) {
            for (int i = 2 * (n - 1); i >= n - 1; i--) {
                extendedString.Append(extendedString[i]);
            }
            n++;
        }

        string password = extendedString.ToString()[passwordStart..(passwordStart + passwordLength)];
        return password;
    }
    
    private static Result PartTwo(string input)
    {
        string[] lines = input.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        string seed = lines[0][6 ..];
        long passwordStartIndex = int.Parse(lines[1][16 ..]) - 1;
        long passwordLength = int.Parse(lines[2][17 ..]);

        passwordStartIndex += 100_000_000_000_000;
        
        long iterations = 0;
        long stringSize = seed.Length;
        long requiredLength = passwordStartIndex + passwordLength;
        bool passwordIsReversed = false;
        
        while (true) {
            while (stringSize < requiredLength) {
                iterations++;
                stringSize += iterations;
            }

            long remainingChars = stringSize - (passwordStartIndex + passwordLength);
            passwordStartIndex = iterations - 1 + remainingChars;
            passwordIsReversed = !passwordIsReversed;

            if (iterations < 200)
                break;
            
            requiredLength = passwordStartIndex + passwordLength;
            iterations = 0;
            stringSize = seed.Length;
        }
        
        StringBuilder extendedString = new(seed);
        int n = 1;
        while (extendedString.Length < passwordStartIndex + passwordLength) {
            for (int i = 2 * (n - 1); i >= n - 1; i--) {
                extendedString.Append(extendedString[i]);
            }
            n++;
        }

        return passwordIsReversed 
            ? new string(extendedString.ToString()[(int)passwordStartIndex..(int)(passwordStartIndex + passwordLength)].Reverse().ToArray()) 
            : extendedString.ToString()[(int)passwordStartIndex..(int)(passwordStartIndex + passwordLength)];
    }
}
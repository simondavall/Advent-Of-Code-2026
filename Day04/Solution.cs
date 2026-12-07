#!/user/bin/env -S dotnet --
#:include ../AocBase.cs
#:project ../AocHelper/AocHelper.csproj

using System.Diagnostics;

namespace Aoc.Day04;

internal abstract class Solution : AocBase
{
    private static readonly AocArgs AocArgs = new() {
        Title = "\n## Day 0: Change the title ##",
        AdventOfCode = "https://adventofcode.com/2026/day/0",
        ExpectedPartOne = 7909,
        ExpectedPartTwo = 1989
    };

    private static int Main(string[] args)
    {
        if (args.Length == 0) {
            Console.Write("No input files specified in command line");
            return 1;
        }

        return Execute(args, AocArgs, PartOne, PartTwo);
    }

    private static readonly char[] Colours = ['r', 'o', 'y', 'g', 'b', 'v'];

    private static Result PartOne(string input)
    {
        long tally = 0;
        var barcodes = input.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        
        foreach (var barcode in barcodes)
            tally += FindShortestInstructionSet(barcode.ToCharArray());
        
        return tally;
    }

    private static Result PartTwo(string input)
    {
        var barcode = input.Where(x => x != '\n').ToArray();
        return FindShortestInstructionSet(barcode);
    }

    private static int FindShortestInstructionSet(char[] barcode)
    {
        var barcodeLength = barcode.Length;
        var currentCharIndex = 0;
        var instructionSet = new List<char>();

        for (var step = 1; step <= barcodeLength; step++) {
            restartColours: 
            foreach (var colour in Colours) {
                if (barcode[currentCharIndex] != colour && barcode[currentCharIndex] != '?')
                    continue;

                if (!CheckCharIsValidAtIntervals(currentCharIndex, colour, step, barcode))
                    continue;
                
                // Found colour that is valid at intervals of 'step'
                instructionSet.Add(colour);

                if (instructionSet.Count == step && CheckPartialInstructionSet(instructionSet.ToArray(), step, barcode))
                    return step;

                // Move to next character in barcode and retry all colours.
                currentCharIndex++;
                goto restartColours;
            }
            
            instructionSet.Clear();
            currentCharIndex = 0;
        }

        throw new UnreachableException("Reaching this code means no result found");
    }

    private static bool CheckCharIsValidAtIntervals(int cur, char c, int step, char[] barcode)
    {
        while (true) {
            if (barcode[cur] != c && barcode[cur] != '?') return false;

            cur += step;

            if (cur >= barcode.Length) return true;
        }
    }
    
    private static bool CheckPartialInstructionSet(char[] instructionSet, int length, char[] barcode)
    {
        var instructions = new char[barcode.Length + length];
        var barcodeLength = barcode.Length;
        var iterations = 0;
        while (iterations * length < barcodeLength) {
            for (var i = 0; i < length; i++) {
                var index = iterations * length + i;
                instructions[index] = instructionSet[i];
            }
            iterations++;
        }

        for (var i = 0; i < barcodeLength; i++)
            if (instructions[i] != barcode[i] && barcode[i] != '?')
                return false;

        return true;
    }
}
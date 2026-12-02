#!/user/bin/env -S dotnet --
#:include ../AocBase.cs
#:project ../AocHelper/AocHelper.csproj

using System.Diagnostics;

namespace Aoc.Day02;

internal abstract class Solution : AocBase
{
    private static readonly AocArgs AocArgs = new() {
        Title = "\n## Day 2: Fulminating Farmland ##",
        AdventOfCode = "https://adventofcode.com/2026/day/2",
        ExpectedPartOne = 3798,
        ExpectedPartTwo = 6313
    };

    private static int Main(string[] args)
    {
        if (args.Length != 0) 
            return Execute(args, AocArgs, PartOne, PartTwo);
        
        Console.Write("No input files specified in command line");
        return 1;
    }

    private static Result PartOne(string input)
    {
        const string waypoints = "roygbv";
        var currentPointer = 0;
        long distance = 0;
        foreach (var ch in input) {
            currentPointer = (currentPointer + 1) % waypoints.Length;
            distance++;

            while (waypoints[currentPointer] != ch) {
                currentPointer = (currentPointer + 1) % waypoints.Length;
                distance++;
            }
        }

        return distance;
    }

    private static Result PartTwo(string input)
    {
        //Debugger.Activate();

        const string waypoints = "roygbvroygbv";
        const int waypointsCount = 6;

        var program = input.ToList();

        var currentPointer = 0;
        long distance = 0;
        var iterations = program.Count;
        var currentChar = '\0';
        while (iterations-- > 0) {
            if (program.IndexOf(currentChar) == -1)
                currentChar = GetNextWaypoint(program, waypoints, currentPointer);
            program.Remove(currentChar);
            
            currentPointer = (currentPointer + 1) % waypointsCount;
            distance++;

            while (waypoints[currentPointer] != currentChar) {
                currentPointer = (currentPointer + 1) % waypointsCount;
                distance++;
            }
        }

        return distance;
    }

    private static char GetNextWaypoint(List<char> program, string waypoints, int currentPointer)
    {
        var maxDist = 0;
        var nextWayPoint = program[0];

        foreach (var ch in program)
        {
            var idx = waypoints.IndexOf(ch, currentPointer + 1);
            if (idx == -1)
                throw new UnreachableException($"Invalid input: '{ch}'");
            
            var dist = idx - currentPointer;
            if (dist <= maxDist) 
                continue;
            
            maxDist = dist;
            nextWayPoint = ch;
        }
        
        return nextWayPoint;
    }
}
#!/user/bin/env -S dotnet --
#:include ../AocBase.cs
#:project ../AocHelper/AocHelper.csproj

using System.Diagnostics;

namespace Aoc.Day02;

internal abstract class Solution : AocBase
{
    private static readonly AocArgs AocArgs = new()
    {
        Title = "\n## Day 2: Fulminating Farmland ##",
        AdventOfCode = "https://adventofcode.com/2026/day/2",
        ExpectedPartOne = 3798,
        ExpectedPartTwo = 6313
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
        // Console.WriteLine($"PID: {Environment.ProcessId}");
        // while (!Debugger.IsAttached)
        //     Thread.Sleep(100);

        const string waypoints = "roygbvroygbv";
        const int waypointsCount = 6;

        var program = new List<char>(input);
        
        var currentPointer = 0;
        long distance = 0;
        while (program.Count > 0) {
            var ch = GetNextWaypoint(program, waypoints, currentPointer);
            currentPointer = (currentPointer + 1) % waypointsCount;
            distance++;
            
            while (waypoints[currentPointer] != ch) {
                currentPointer = (currentPointer + 1) % waypointsCount;
                distance++;
            }
        }
        
        return distance;
    }

    private static char GetNextWaypoint(List<char> program, string waypoints, int currentPointer)
    {
        var maxDist = 0;
        var maxDistIndex = 0;
        var nextWayPoint = program[0];
        
        for (var i = 0; i < program.Count; i++) {
            var ch = program[i];
            
            var idx = waypoints.IndexOf(ch, currentPointer + 1);
            if (idx == -1)
                throw new UnreachableException($"Invalid input: '{ch}'");
            var dist = idx - currentPointer;
            if (dist > maxDist) {
                maxDist = dist;
                maxDistIndex = i;
                nextWayPoint = ch;
            } 
        }
        program.RemoveAt(maxDistIndex);
        return nextWayPoint;
    }
}
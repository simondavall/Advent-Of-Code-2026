#!/usr/bin/env -S dotnet --

using System.Diagnostics;
using System.Reflection;

namespace Aoc;

internal static class Aoc
{
    /// <summary>
    /// Discovers all of the days' solutions from the referenced projects. Activates the Main
    /// method of each and returns a result.
    /// Main project must be public (wasn't able to discover internal Main methods)
    /// Does make the assumption that the only other referenced assemblies are System assemblies.
    /// </summary>
    /// <exception cref="Exception"></exception>
    internal static async Task Main()
    {
        var stopwatch = Stopwatch.StartNew();
        var count = 0;
        List<int> failed = [];

        var baseWorkingDirectory = Directory.GetCurrentDirectory();
        
        foreach (var day in Enumerable.Range(1, 25).ToString("Day00"))
        {
            if (!Directory.Exists($@"{baseWorkingDirectory}\{day}\out"))
                continue;
            
            Console.WriteLine(day);
            
            var startInfo = new ProcessStartInfo
            {
                FileName = @".\out\Solution.exe",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            };
            
            startInfo.ArgumentList.Add($@".\input.txt");
            
            Directory.SetCurrentDirectory($@"{baseWorkingDirectory}\{day}");
            
            using var process = Process.Start(startInfo)!;

            var outputTask = await process.StandardOutput.ReadToEndAsync();
            
            var errorTask = await process.StandardError.ReadToEndAsync();

            await process.WaitForExitAsync();

            int exitCode = process.ExitCode;
            
            count++;
            if (exitCode != 0)
            {
                failed.Add(count);
                Console.WriteLine("Oops. Failed!!!");
                Console.WriteLine(errorTask);
            }
            else
            {
                Console.WriteLine(outputTask);
                Console.WriteLine("Great Success!!!");
            }

            Console.WriteLine();
        }

        Console.WriteLine();

        stopwatch.Stop();
        Console.WriteLine($"All solutions ran in (ms): {stopwatch.Elapsed.TotalMilliseconds}");

        if (failed.Count > 0)
            Console.Write($"Incorrect results found for {failed.Count}/{count} solutions.");
        else
            Console.Write($"{count}/{count} solutions passed successfully!.");
    }

    private static IEnumerable<string> ToString(this IEnumerable<int> list, string format)
    {
        foreach (var item in list)
            yield return item.ToString(format);
    }
}
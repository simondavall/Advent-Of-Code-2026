#!/usr/bin/env -S dotnet --

using System.Diagnostics;

namespace Aoc;

internal static class AocPublish
{
    /// <summary>
    /// Discovers all of the days' solutions from the referenced projects. Publishes each
    /// solution to an 'out' folder in each day.
    /// </summary>
    internal static async Task Main()
    {
        var baseWorkingDirectory = Directory.GetCurrentDirectory();
        var count = 0;
        
        foreach (var day in Enumerable.Range(1, 25).ToString("Day00"))
        {
            if (!Directory.Exists($@"{baseWorkingDirectory}\{day}"))
                continue;
            
            Console.WriteLine($"Publishing {day}");
            
            var startInfo = new ProcessStartInfo {
                FileName = "dotnet",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
            };

            startInfo.ArgumentList.Add("publish");
            startInfo.ArgumentList.Add($@".\Solution.cs");
            
            startInfo.ArgumentList.Add("-c");
            startInfo.ArgumentList.Add("Release");
            startInfo.ArgumentList.Add("-o");
            startInfo.ArgumentList.Add("out");

            startInfo.ArgumentList.Add("-p");
            startInfo.ArgumentList.Add("DebugType=None");
            startInfo.ArgumentList.Add("-p");
            startInfo.ArgumentList.Add("DebugSymbols=false");
            startInfo.ArgumentList.Add("-p");
            startInfo.ArgumentList.Add("CopyOutputSymbolsToPublishDirectory=false");
                
            Directory.SetCurrentDirectory($@"{baseWorkingDirectory}\{day}");
            
            using var process = Process.Start(startInfo)!;
            await process.WaitForExitAsync();
            
            var output = await process.StandardOutput.ReadToEndAsync();
            Console.WriteLine("Output");
            Console.WriteLine(output);
            
            var exitCode = process.ExitCode;
            if (exitCode != 0) {
                Console.WriteLine($"Exit code: {exitCode}");
                var error = await process.StandardError.ReadToEndAsync();
                Console.WriteLine(error);
            }

            count++;
        }
        
        Console.WriteLine($"\nPublished {count} solutions");
    }

    private static IEnumerable<string> ToString(this IEnumerable<int> list, string format)
    {
        foreach (var item in list)
            yield return item.ToString(format);
    }
}
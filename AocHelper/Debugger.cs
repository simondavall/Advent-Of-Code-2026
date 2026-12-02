using Debug = System.Diagnostics;

namespace AocHelper;

public static class Debugger
{
    public static void Activate()
    {
        Console.WriteLine($"PID: {Environment.ProcessId}");
        while (!Debug.Debugger.IsAttached)
            Thread.Sleep(100);
    }
}
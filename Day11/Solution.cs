#!/user/bin/env -S dotnet --
#:include ../AocBase.cs
#:project ../AocHelper/AocHelper.csproj
#:package Microsoft.Extensions.ObjectPool@11.0.1

using ArrayPool = System.Buffers.ArrayPool<(long, long)>;
using System.Diagnostics;
using AocHelper;
using Microsoft.Extensions.ObjectPool;

namespace Aoc.Day11;

internal abstract class Solution : AocBase
{
    private static readonly AocArgs AocArgs = new()
    {
        Title = "\n## Day 11: Sprawling Warehouse ##",
        AdventOfCode = "https://adventofcode.com/2026/day/11",
        ExpectedPartOne = 0,
        ExpectedPartTwo = 0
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

    private readonly record struct Instruction(Logic instruction, Logic condition);

    private readonly record struct Logic(char op, long value);
    
    private static Result PartOne(string input)
    {
        var instructions = ParseInput(input);

        long acc = 2026;

        foreach (Instruction ins in instructions)
            acc = PerformInstructionWithCheck(ins, acc);
        
        return acc;
    }

    
     private static readonly DefaultObjectPool<HashSet<(long, long)>>  Pool = new (new HashSetPoolPolicy<(long, long)>(), maximumRetained: 100);

    private static Result PartTwo(string input)
    {
        //AocHelper.Debugger.Activate();
        var instructions = ParseInput(input);
        
        (long start, long end)[] accumulator = [(2026, 2026)];
        
        var count = 0;
        var instrArray = instructions.Reverse().ToArray();
        var hashSize = 0;
        int arraySize = 1;
        HashSet<(long, long)> newAccs = [];
        
        foreach (Instruction ins in instrArray) {
            Console.WriteLine($"\nInstruction {++count} out of {instructions.Length} current item count {accumulator.Length}");
            Console.WriteLine($"Instruction: {ins.instruction}, Conditional: {ins.condition}");

            if (ins.condition.op == '\0') {
                if (ins.instruction.op == '+') {
                    Console.WriteLine($"Short circuit to next instruction");
                    for (var i = 0; i < accumulator.Length; i++) {
                        accumulator[i].start -= ins.instruction.value;
                        accumulator[i].end -= ins.instruction.value;
                        //Console.WriteLine($"new accumulator value: {accumulator[i]}");
                    }

                    continue;
                } else {
                    Console.WriteLine($"Short circuit to next instruction");
                    for (var i = 0; i < accumulator.Length; i++) {
                        // instr.value - acc.end, instr.value - acc.start
                        var start = accumulator[i].start;
                        accumulator[i].start = ins.instruction.value - accumulator[i].end;
                        accumulator[i].end = ins.instruction.value - start;
                        //Console.WriteLine($"new accumulator value: {accumulator[i]}");
                    }

                    continue;
                }
            }

            Console.WriteLine("Performing Instructions");
            foreach ((long start, long end) acc in accumulator[..arraySize].AsSpan()) {
                
                var instr = ins.instruction;
                (long start, long end) newAcc = ins.instruction.op switch {
                    '-' => (instr.value - acc.end, instr.value - acc.start),
                    '+' => (acc.start - instr.value, acc.end - instr.value),
                    _ => throw new UnreachableException($"Unknown operator for PerformInstruction: {instr.op}")
                };

                var cond = ins.condition;
                if (cond.op == '\0') {
                    newAccs.Add(newAcc);
                    hashSize++;
                } else {
                    switch (cond.op) {
                        case '>':
                            if (newAcc.start > cond.value) {
                                if (newAccs.Add(newAcc))
                                    hashSize++;
                            } else if (newAcc.end < cond.value) {
                                // nothing
                            } else {
                                if (newAccs.Add((cond.value, newAcc.end)))
                                    hashSize++;
                            }
                            break;
                        case '<':
                            if (newAcc.end < cond.value) {
                                if (newAccs.Add(newAcc))
                                    hashSize++;
                            }  else if (newAcc.start > cond.value) {
                                
                            } else {
                                if(newAccs.Add((newAcc.start, cond.value)))
                                    hashSize++;
                            }

                            break;
                        default:
                            throw new UnreachableException();
                    }

                    switch (cond.op) {
                        case '>':
                            if (acc.end <= cond.value) {
                                if(newAccs.Add(acc))
                                    hashSize++;
                            } else if (acc.start > cond.value) {
                                
                            } else {
                                if(newAccs.Add((acc.start, cond.value)))
                                    hashSize++;
                            }

                            break;
                        case '<':
                            if (acc.start >= cond.value) {
                                if(newAccs.Add(acc))
                                    hashSize++;
                            } else if (acc.start < cond.value) {
                                
                            } else {
                                if(newAccs.Add((cond.value, acc.end)))
                                    hashSize++;
                            }

                            break;
                        default:
                            throw new UnreachableException();
                    }
                }
            }

            CollectIfMemoryPressureHigh(0.75);
                
            Console.WriteLine("Finished Performing Instructions");
            accumulator = new (long start, long end)[hashSize];
            newAccs.CopyTo(accumulator);
            //VarDump.Dump(accumulator[..hashSize].ToArray());
            newAccs.Clear();                              
            (accumulator, arraySize) = ReconcileRanges(accumulator, hashSize);
            hashSize = 0;
            //VarDump.Dump(accumulator[..arraySize].ToArray());
        }

        long locationIds = 0;
        for (var i = 0; i < arraySize; i++) {
            locationIds += accumulator[i].end - accumulator[i].start + 1;
        }
        
        return locationIds;
    }

    public static bool CollectIfMemoryPressureHigh(double threshold = 0.80)
    {
        var info = GC.GetGCMemoryInfo();

        if (info.TotalAvailableMemoryBytes <= 0)
            return false;

        double memoryUsage =
            (double)info.MemoryLoadBytes /
            info.TotalAvailableMemoryBytes;

        if (memoryUsage < threshold)
            return false;

        Console.WriteLine("Garbage Collecting");
        GC.Collect(
            GC.MaxGeneration,
            GCCollectionMode.Aggressive,
            blocking: true,
            compacting: true);

        Console.WriteLine("Finished Garbage Collecting");
        
        return true;
    }
    
    private static ((long start, long end)[] array, int length) ReconcileRanges((long start, long end)[] ranges, int arraySize)
    {
        if (arraySize < 2)
            return (ranges, arraySize);
        Console.WriteLine($"Sorting array with size:{arraySize}");
        Array.Sort(ranges, 0, arraySize);

        Console.WriteLine($"Creating new array:{arraySize}");
        var newRanges = new (long, long)[arraySize];

        Console.WriteLine($"Reconciling ranges");
        var i = 0;
        int check = 0;
        int newRangeIndex = 0;
        while (i < arraySize - 1) {
            var j = 1;
            check++;
            while (j < arraySize && ranges[i].end + 1 >= ranges[i + j].start) {
                ranges[i] = (ranges[i].start, Math.Max(ranges[i].end, ranges[i + j].end));
                j++;
            }

            check += j - 1;
            newRanges[newRangeIndex++] = ranges[i];
            i += j;
        }

        while (check < arraySize) {
            newRanges[newRangeIndex++] = ranges[check++];
        }
        
        return (newRanges, newRangeIndex);
    }
    
    
    private static long PerformInstructionWithCheck(Instruction instruction, long acc)
    {
        var cond = instruction.condition;
        acc = cond.op switch {
            '>' => acc > cond.value ? PerformInstruction(instruction, acc) : acc,
            '<' => acc < cond.value ? PerformInstruction(instruction, acc) : acc,
            _ => PerformInstruction(instruction, acc)
        };
        return acc;
    }
    
    private static long PerformInstruction(Instruction instruction, long acc)
    {
        //Console.Write($"Perform with start {acc} and result ");
        var instr = instruction.instruction;
        acc = instr.op switch {
            '-' => instr.value - acc,
            '+' => acc + instr.value,
            _ => throw new UnreachableException($"Unknown operator for PerformInstruction: {instr.op}")
        };
        //Console.Write(acc);
        return acc;
    }
    
    private static (long, long)? VerifyReverseInstruction(Instruction instruction, (long start, long end) value)
    {
        var cond = instruction.condition;

        switch (cond.op) {
            case '>':
                if (value.start > cond.value)
                    return value;
                if (value.end < cond.value)
                    return null;
                return (cond.value, value.end);
            case '<':
                if (value.end < cond.value)
                    return value;
                if (value.start > cond.value)
                    return null;
                return (value.start, cond.value);
        }

        throw new UnreachableException();
    }
    
    private static (long, long)? VerifyReverseInstructionNoOp(Instruction instruction, (long start, long end) value)
    {
        var cond = instruction.condition;

        switch (cond.op) {
            case '>':
                if (value.end <= cond.value)
                    return value;
                if (value.start > cond.value)
                    return null;
                return (value.start, cond.value);
            case '<':
                if (value.start >= cond.value)
                    return value;
                if (value.start < cond.value)
                    return null;
                return (cond.value, value.end);
        }

        throw new UnreachableException();
    }
    
    private static ((long, long)[], int)  PerformReverseInstruction(Instruction instruction, (long start, long end) acc)
    {
        (long start, long end)[] results = System.Buffers.ArrayPool<(long, long)>.Shared.Rent(2);
        var instr = instruction.instruction;
        var newAcc = instr.op switch {
            '-' => (instr.value - acc.end, instr.value - acc.start),
            '+' => (acc.start - instr.value, acc.end - instr.value),
            _ => throw new UnreachableException($"Unknown operator for PerformInstruction: {instr.op}")
        };
        results[0] = newAcc;
        if (instruction.condition.op == '\0')
            return  (results, 1);
        
        var arraySize = 0;
        (long, long)? result = VerifyReverseInstruction(instruction, newAcc);
        if (result is not null)
            results[arraySize++] = result.Value;
        result = VerifyReverseInstructionNoOp(instruction, acc);
        if (result is not null)
            results[arraySize++] = result.Value;

        return (results, arraySize);
    }
    
    
    private static Instruction[] ParseInput(string input)
    {
        var lines = input.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        List<Instruction> instructions = [];
        foreach (string line in lines) {
            string[] instructionPair = line.Split(" if acc ", StringSplitOptions.RemoveEmptyEntries);
            char condOp = '\0';
            long condValue = 0;
            if (instructionPair.Length == 2)
                (condOp, condValue) = (instructionPair[1][0], instructionPair[1][2..].ToLong());

            long instrValue;
            char instrOp;
            int idx = instructionPair[0].IndexOf('+');
            if (idx > -1) {
                var negativeSplit = instructionPair[0].Split(" + ", StringSplitOptions.RemoveEmptyEntries);
                instrValue = negativeSplit[1].ToLong();
                instrOp = '+';
            }
            else {
                var positiveSplit = instructionPair[0][6..].Split(" - ", StringSplitOptions.RemoveEmptyEntries);
                instrValue = positiveSplit[0].ToLong();
                instrOp = '-';
            }

            var instruction = new Logic(instrOp, instrValue);
            var conditional = new Logic(condOp, condValue);
            instructions.Add(new Instruction(instruction, conditional));
        }

        return instructions.ToArray();
    }
}
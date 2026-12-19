#!/user/bin/env -S dotnet --
#:include ../AocBase.cs
#:project ../AocHelper/AocHelper.csproj
#:package Microsoft.Extensions.ObjectPool@11.0.1

using System.Diagnostics;
using AocHelper;
// ReSharper disable InconsistentNaming

namespace Aoc.Day11;

internal abstract class Solution : AocBase
{
    private static readonly AocArgs AocArgs = new() {
        Title = "\n## Day 11: Sprawling Warehouse ##",
        AdventOfCode = "https://adventofcode.com/2026/day/11",
        ExpectedPartOne = 8705065,
        ExpectedPartTwo = 232182170296546
    };

    private static int Main(string[] args)
    {
        if (args.Length == 0) {
            Console.Write("No input files specified in command line");
            return 1;
        }

        return Execute(args, AocArgs, PartOne, PartTwo);
    }

    private readonly record struct Instruction(Logic instruction, Logic condition);

    private readonly record struct Logic(char op, long value);
    
    public readonly record struct Range(long start, long end) : IComparable<Range>
    {
        public int CompareTo(Range other)
        {
            int result = start.CompareTo(other.start);
            return result != 0 ? result : end.CompareTo(other.end);
        }
    }
    
    private static Result PartOne(string input)
    {
        var instructions = ParseInput(input);

        long acc = 2026;

        foreach (Instruction ins in instructions)
            acc = PerformInstructionWithCheck(ins, acc);

        return acc;
    }
    
    private static Result PartTwo(string input)
    {
        var instructions = ParseInput(input);

        Range[] accumulator = [new (2026, 2026)];
        var arraySize = 1;

        var instrArray = instructions.Reverse().ToArray();
        
        List<Range> newAccs = [];

        foreach (Instruction ins in instrArray) {
            if (ins.condition.op == '\0') {
                if (ins.instruction.op == '+') {
                    for (var i = 0; i < accumulator.Length; i++)
                        accumulator[i] = new(accumulator[i].start - ins.instruction.value, accumulator[i].end - ins.instruction.value);
                    continue;
                }
                
                for (var i = 0; i < accumulator.Length; i++)
                    accumulator[i] = new(ins.instruction.value - accumulator[i].end, ins.instruction.value - accumulator[i].start);
                continue;
            }
            
            foreach (Range acc in accumulator[..arraySize].AsSpan()) {
                var instr = ins.instruction;
                Range newAcc = ins.instruction.op switch {
                    '-' => new Range(instr.value - acc.end, instr.value - acc.start),
                    '+' => new Range(acc.start - instr.value, acc.end - instr.value),
                    _ => throw new UnreachableException($"Unknown operator for PerformInstruction: {instr.op}")
                };

                var cond = ins.condition;
                if (cond.op == '\0') {
                    newAccs.Add(newAcc);
                } else {
                    switch (cond.op) {
                        case '>':
                            if (newAcc.start > cond.value)
                                newAccs.Add(newAcc);
                            else if (newAcc.end <= cond.value) { } // pass through
                            else
                                newAccs.Add(new Range(cond.value + 1, newAcc.end));
                            break;
                        case '<':
                            if (newAcc.end < cond.value)
                                newAccs.Add(newAcc);
                            else if (newAcc.start >= cond.value) { } // pass through 
                            else
                                newAccs.Add(newAcc with { end = cond.value - 1 });
                            break;
                        default:
                            throw new UnreachableException();
                    }

                    switch (cond.op) {
                        case '>':
                            if (acc.end <= cond.value) {
                                newAccs.Add(acc);
                            } else if (acc.start > cond.value) { // pass through
                            } else {
                                newAccs.Add(acc with { end = cond.value });
                            }
                            break;
                        case '<':
                            if (acc.start >= cond.value) {
                                newAccs.Add(acc);
                            } else if (acc.end < cond.value) { // pass through
                            } else {
                                newAccs.Add(new Range(cond.value, acc.end));
                            }
                            break;
                        default:
                            throw new UnreachableException();
                    }
                }
            }
            
            (accumulator, arraySize) = ReconcileRanges(newAccs);
            newAccs.Clear();
        }
        
        long locationIds = 0;
        
        foreach (var t in accumulator[..arraySize]) {
            locationIds += t.end - t.start + 1;
        }

        return locationIds;
    }
    
    private static (Range[], int arraySize) ReconcileRanges(List<Range> ranges)
    {
        var arraySize = ranges.Count;
        if (arraySize < 2)
            return (ranges.ToArray(), arraySize);

        ranges.Sort();

        var newRanges = new Range[arraySize];
        
        var i = 0;
        int check = 0;
        int newRangeIndex = 0;

        while (i < arraySize - 1) {
            var j = 1;
            check++;
            while (i + j < arraySize && ranges[i].end + 1 >= ranges[i + j].start) {
                var newEnd = Math.Max(ranges[i].end, ranges[i + j].end);
                ranges[i] = new Range(ranges[i].start, newEnd);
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
        var instr = instruction.instruction;
        acc = instr.op switch {
            '-' => instr.value - acc,
            '+' => acc + instr.value,
            _ => throw new UnreachableException($"Unknown operator for PerformInstruction: {instr.op}")
        };
        return acc;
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
            } else {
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
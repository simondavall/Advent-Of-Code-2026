# Advent-Of-Code-2026
Complete solutions for Advent Of Code 2026 written using C# with .net11.0

### Execute an individual day with JIT compilation ###

Each solution is written as a file-based C# app, and can be executed independently.
For example to execute Day01 against the sample.txt and input.txt files:

```bash
cd .\Day01
dotnet run .\Solution.cs sample.txt input.txt 
```
This will execute using JIT, which will have more overhead than Native AOT compilation.

### Compile to Native AOT ###
To compile all projects, execute:

```bash
dotnet run NativeAotPublish.cs
```

in the root directory.
This produces a Native AOT compilation of each day's solution in an 'out' folder for each day. This executes significantly faster than the JIT equivalent.

To compile specific days' solutions, add the days as params to the command.
For example, to compile days 2 and 3 use:

```bash
dotnet run NativeAotPublish.cs Day02 Day03
```
This will only compile/recompile Day02 and Day03

### Execute an individual day with Native AOT compilation ###

See `Compile to Native AOT`
To execute the Native AOT solution for a single day, navigate to the day's folder and run the following:

For Windows:
```bash
cd Day01
.\out\Solution.exe sample.txt input.txt
```
For Linux:
```bash
cd Day01
.out\Solution sample.txt input.txt
```

List the files that you want to execute the solution for. Only use input.txt to find the solution for that file only.

### Execute every solution ###

Make sure all solutions are compiled to Native AOT. See `Compile to Native AOT`

To run all solutions execute the following from the root directory:

```bash
dotnet run .\Aoc.cs
```

**Note:** All txt files used for input have '\n' as line endings, not '\r\n'. If you have different the solutions will not work, and code changes for file parsing will need to be changed.

# All results with execution timings #

## Day 1: Dusty Shed ##
https://adventofcode.com/2026/day/1

File: .\input.txt

Part 1 Result: 182499840 in 0.283ms\
Part 2 Result: 138043584 in 0.1339ms

Great Success!!!

## Day 2: Fulminating Farmland ##
https://adventofcode.com/2026/day/2

File: .\input.txt

Part 1 Result: 3798 in 0.0229ms\
Part 2 Result: 6313 in 0.1156ms

Great Success!!!

All solutions ran in (ms): 53.2866
2/2 solutions passed successfully!.
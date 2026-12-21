# Advent-Of-Code-2026
Complete solutions for Advent Of Code 2026 written using C# with .net11.0

<img src="./Assets/Aoc2026.png" alt="The machines buttons!!" width="600" />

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

Part 1 Result: 182499840 in 0.295ms\
Part 2 Result: 138043584 in 0.1339ms

Great Success!!!


## Day 2: Fulminating Farmland ##
https://adventofcode.com/2026/day/2

File: .\input.txt

Part 1 Result: 3798 in 0.024ms\
Part 2 Result: 6313 in 0.117ms

Great Success!!!


## Day 3: Foggy Forest ##
https://adventofcode.com/2026/day/3

File: .\input.txt

Part 1 Result: 270 in 0.2852ms\
Part 2 Result: 821 in 43.367ms

Great Success!!!


## Day 0: Change the title ##
https://adventofcode.com/2026/day/0

File: .\input.txt

Part 1 Result: 7909 in 1.2522ms\
Part 2 Result: 1989 in 0.6819ms

Great Success!!!


## Day 5: Rhythmic Factory ##
https://adventofcode.com/2026/day/5

File: .\input.txt

Part 1 Result: 17893 in 0.5788ms\
Part 2 Result: 45651060 in 120.045ms

Great Success!!!


## Day 6: Obscured Airfield ##
https://adventofcode.com/2026/day/6

File: .\input.txt

Part 1 Result: 922 in 1.733ms\
Part 2 Result: 33,42 in 51.7103ms

Great Success!!!


## Day 7: Lava Flows ##
https://adventofcode.com/2026/day/7

File: .\input.txt

Part 1 Result: 17803,19883 in 0.9268ms\
Part 2 Result: 15163,11709 in 10.9758ms

Great Success!!!


## Day 8: Word Pass ##
https://adventofcode.com/2026/day/8

File: .\input.txt

Part 1 Result: ckscvtksgnvtkwks in 0.0266ms\
Part 2 Result: kwcgnvvcsgnvtkwc in 4.4054ms

Great Success!!!


## Day 9: Peaceful Parlor ##
https://adventofcode.com/2026/day/9

File: .\input.txt

Part 1 Result: 8048844179 in 13.0322ms\
Part 2 Result: 8753653269 in 1426.7702ms

Great Success!!!


## Day 10: Icy Expanse ##
https://adventofcode.com/2026/day/10

File: .\input.txt

Part 1 Result: 46953553920 in 0.3935ms\
Part 2 Result: 1083440000 in 464.394ms

Great Success!!!


## Day 11: Sprawling Warehouse ##
https://adventofcode.com/2026/day/11

File: .\input.txt

Part 1 Result: 8705065 in 0.2235ms\
Part 2 Result: 232182170296546 in 39.6196ms

Great Success!!!


## Day 12: Unfathomable Workshop ##
https://adventofcode.com/2026/day/12

File: .\input.txt

Part 1 Result: 886941768387302 in 41.8687ms\
Part 2 Result: No Part 2 in 0.0022ms

Great Success!!!

All solutions ran in (ms): 2412.5679
12/12 solutions passed successfully!.
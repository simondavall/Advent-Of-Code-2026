# Advent of Code 2026 #

Shout out: [KixiK](https://github.com/KixiKcodes) for Part 2 solution.

Part 2 alluded me. I tried resolving the unknowns by using several methods to compare instructions and finding aliases, substituting these into the existing instructions in a reductive loop. I got to 389 variables resolved before giving up. I was inspired by KixiK's (https://github.com/KixiKcodes/AdventOfCode2026) use of Gaussian Elimination which I have used in previous AOCs but just didn't see it this time. Kixik explains nicely in this video.
https://www.youtube.com/watch?v=_6sZ71Jd3JA 

## Day 7: Lava Flows ##
https://adventofcode.com/2026/day/7

File: sample.txt

Part 1 Result: 10185,13797 in 0.1861ms\
Part 2 Result: No solution in 0.0049ms

File: input.txt

Part 1 Result: 10185,13797 in 0.7131ms\
Part 2 Result: 15163,11709 in 11.9367ms


My original attempt to find the 389 variable took around 500ms and as you can see this GJE approach at 11ms is significantly faster (and produces a result ;-)
# Advent Of Code 2026

My solutions for the [Advent of Code 2026](https://adventofcode.com/2026), using .NET 11 and C# 15.

### A few rules and goals I set for myself:
- All solutions are self-contained, meaning:
    - Each solution has exactly one code file
    - No external dependencies / NuGet packages
    - No shared libraries or extensions
- Use top-level statements only and reduce file length
    - All code files are less than 150 lines
    - All while still maintaining a decent level of readability
- Find reasonably efficient algorithms
    - Each solution should complete in less than one second
    - The required memory should be less than 1 GB

### A few things I learned / tried out with this project:
- A [SHA-256 based Git repository](https://git-scm.com/docs/hash-function-transition) to check compatibility with my Git tools
- [File-based apps](https://learn.microsoft.com/en-us/dotnet/core/sdk/file-based-apps) to skip using solution and project files entirely
- The new [union types](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/union) for more concise [type definitions](https://github.com/sebastianlay/AdventOfCode2026/blob/main/AdventOfCode2026/Day05/Day05Part01.cs#L47)
- [List patterns](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/patterns#list-patterns) inside a switch expression for [readable parsing code](https://github.com/sebastianlay/AdventOfCode2026/blob/main/AdventOfCode2026/Day07/Day07Part02.cs#L19)

### Other years I solved the puzzles:
- My solution for the [previous year](https://github.com/sebastianlay/AdventOfCode2025)

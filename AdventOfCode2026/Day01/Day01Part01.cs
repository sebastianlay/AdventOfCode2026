#!/usr/bin/env dotnet

var result = File.ReadLines("input")
  .CountBy(int.Parse)
  .OrderByDescending(x => x.Value)
  .Take(3)
  .Aggregate(1, (x,y) => x * y.Key);

Console.WriteLine(result);

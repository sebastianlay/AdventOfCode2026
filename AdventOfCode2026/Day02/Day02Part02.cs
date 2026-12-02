#!/usr/bin/env dotnet

var program = File.ReadLines("input").First();
var ordered = program.OrderBy("rvbgyo".IndexOf);
var rewritten = string.Concat(ordered);
var generator = Enumerable.Repeat("roygbv", rewritten.Length);
var pattern = string.Concat(generator);
var distance = rewritten.Aggregate(0, (position, waypoint) => pattern.IndexOf(waypoint, position + 1));

Console.WriteLine(distance);

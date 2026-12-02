#!/usr/bin/env dotnet

var program = File.ReadLines("input").First();
var generator = Enumerable.Repeat("roygbv", program.Length);
var pattern = string.Concat(generator);
var distance = program.Aggregate(0, (position, waypoint) => pattern.IndexOf(waypoint, position + 1));

Console.WriteLine(distance);

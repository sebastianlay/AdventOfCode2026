#!/usr/bin/env dotnet

var map = File.ReadAllLines("input");
var result = 0;

for (var y = 0; y < map.Length - 1; y++)
  for (var x = map[y].IndexOf('#'); x >= 0; x = map[y].IndexOf('#', x + 1))
    for (var size = 1; x + size < map[0].Length && y + size < map.Length; size++)
      result += map[y][x + size] == '#' && map[y + size][x] == '#' && map[y + size][x + size] == '#' ? 1 : 0;

Console.WriteLine(result);

#!/usr/bin/env dotnet

var input = File.ReadAllLines("input");
var seed = input[0].Split(' ').Last();
var start = int.Parse(input[1].Split(' ').Last());
var length = int.Parse(input[2].Split(' ').Last());
var n = 1;

while (seed.Length < start + length)
{
  var next = new string(seed.Substring(n - 1, n).Reverse().ToArray());
  seed += next;
  n++;
}

var result = seed.Substring(start - 1, length);
Console.WriteLine(result);

#!/usr/bin/env dotnet

var map = File.ReadAllLines("input");
var result = GetUpperLefts(map)
  .Sum(upperLeft => GetUpperRights(map, upperLeft)
    .Count(upperRight => IsSquare(map, upperLeft, upperRight)));

Console.WriteLine(result);
return;

static IEnumerable<Point> GetUpperLefts(string[] map)
{
  for (var y = 0; y < map.Length - 1; y++)
    for (var x = map[y].IndexOf('#'); x >= 0; x = map[y].IndexOf('#', x + 1))
      yield return new Point(x, y);
}

static IEnumerable<Point> GetUpperRights(string[] map, Point upperLeft)
{
  for (var y = upperLeft.Y; y <= upperLeft.Y + upperLeft.X && y < map.Length; y++)
    for (var x = map[y].IndexOf('#', upperLeft.X + 1); x >= 0 && y + x - upperLeft.X < map.Length; x = map[y].IndexOf('#', x + 1))
      yield return new Point(x, y);
}

static bool IsSquare(string[] map, Point upperLeft, Point upperRight)
  => HasLowerRight(map, upperLeft, upperRight) && HasLowerLeft(map, upperLeft, upperRight);

static bool HasLowerRight(string[] map, Point upperLeft, Point upperRight)
  => IsValid(map, upperRight.X - (upperRight.Y - upperLeft.Y), upperRight.Y + (upperRight.X - upperLeft.X));

static bool HasLowerLeft(string[] map, Point upperLeft, Point upperRight)
  => IsValid(map, upperLeft.X - (upperRight.Y - upperLeft.Y), upperLeft.Y + (upperRight.X - upperLeft.X));

static bool IsValid(string[] map, int x, int y)
  => x >= 0 && x < map[0].Length && y >= 0 && y < map.Length && map[y][x] == '#';

internal readonly record struct Point(int X, int Y);

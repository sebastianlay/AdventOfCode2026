#!/usr/bin/env dotnet

using Graph = System.Collections.ObjectModel.ReadOnlyDictionary<ushort, System.Collections.Generic.HashSet<ushort>>;
using Coordinates = System.Collections.Generic.Dictionary<ushort, Coordinate>;
using Orientation = System.Func<Coordinate, Coordinate>;

var references = new Coordinates
{
  { 1, new Coordinate(47, 30) },
  { 2, new Coordinate(29, 59) },
  { 3, new Coordinate(56, 35) }
};
var input = File.ReadAllLines("input");
var graph = ParseGraph(input);
var (computed, target) = GetCoordinates(graph, [.. references.Keys], 2026);
var result = GetResult(references, computed, target);

Console.WriteLine(result);
return;

static Graph ParseGraph(string[] input)
{
  var graph = new Dictionary<ushort, HashSet<ushort>>(input.Length);
  foreach (var line in input)
  {
    var split = line.Split('-', ',');
    var key = ushort.Parse(split[0]);
    var values = split[1..].Select(ushort.Parse);

    foreach (var value in values)
    {
      Connect(key, value);
      Connect(value, key);
    }
  }

  return graph.AsReadOnly();

  void Connect(ushort from, ushort to)
  {
    if (!graph.TryGetValue(from, out var set))
      graph[from] = set = [];

    set.Add(to);
  }
}

static (Coordinates computed, Coordinate target) GetCoordinates(Graph graph, HashSet<ushort> references, ushort unknown)
{
  var computed = new Coordinates(references.Count);
  var target = new Coordinate(-1, -1);
  var size = (int)Math.Sqrt(graph.Count);
  var grid = new ushort[size, size];
  var placed = new HashSet<ushort>(graph.Count);

  for (var y = 0; y < size; y++)
  {
    for (var x = 0; x < size; x++)
    {
      var nodes = (x, y) switch
      {
        (  0,   0) => graph.Keys,
        (> 0, > 0) => graph[grid[x - 1, y]].Intersect(graph[grid[x, y - 1]]),
        (> 0,   _) => graph[grid[x - 1, y]],
        (  _, > 0) => graph[grid[x, y - 1]],
        (  _  , _) => []
      };

      var degree = 4 - (x == 0 || x == size - 1 ? 1 : 0) - (y == 0 || y == size - 1 ? 1 : 0);
      var value = nodes.First(node => !placed.Contains(node) && graph[node].Count == degree);

      grid[x, y] = value;
      placed.Add(value);

      if (references.Contains(value))
        computed[value] = new Coordinate(x, y);
      else if (value == unknown)
        target = new Coordinate(x, y);
    }
  }

  return (computed, target);
}

static Coordinate GetResult(Coordinates references, Coordinates computed, Coordinate target)
{
  var orientations = GetOrientations();
  var operations = orientations.Select(GetOperation);
  var operation = operations.Single(MatchesAllReferences);

  return Apply(operation, target);

  static Orientation[] GetOrientations()
    => [
      c => new Coordinate(c.X, c.Y),
      c => new Coordinate(-c.X, c.Y),
      c => new Coordinate(c.X, -c.Y),
      c => new Coordinate(-c.X, -c.Y),
      c => new Coordinate(c.Y, c.X),
      c => new Coordinate(-c.Y, c.X),
      c => new Coordinate(c.Y, -c.X),
      c => new Coordinate(-c.Y, -c.X)
    ];

  Operation GetOperation(Orientation orientation)
    => new(orientation, references[computed.First().Key] - orientation(computed.First().Value));

  bool MatchesAllReferences(Operation operation)
    => computed.All(known => Apply(operation, known.Value) == references[known.Key]);

  static Coordinate Apply(Operation operation, Coordinate position)
    => position * operation.Orientation + operation.Shift;
}

internal readonly record struct Coordinate(int X, int Y)
{
  public static Shift operator -(Coordinate to, Coordinate from)
    => new(to.X - from.X, to.Y - from.Y);

  public static Coordinate operator +(Coordinate position, Shift shift)
    => new(position.X + shift.X, position.Y + shift.Y);

  public static Coordinate operator *(Coordinate position, Orientation orientation)
    => orientation(position);

  public override string ToString()
    => $"{X},{Y}";
}

internal readonly record struct Shift(int X, int Y);
internal readonly record struct Operation(Orientation Orientation, Shift Shift);

#!/usr/bin/env dotnet

using Graph = System.Collections.ObjectModel.ReadOnlyDictionary<ushort, System.Collections.Generic.HashSet<ushort>>;

var input = File.ReadAllLines("input");
var graph = ParseGraph(input);
var result = GetResult(graph);

Console.WriteLine(result);
return;

static Graph ParseGraph(string[] input)
{
  var connections = new Dictionary<ushort, HashSet<ushort>>(input.Length);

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

  return connections.AsReadOnly();

  void Connect(ushort from, ushort to)
  {
    if (!connections.TryGetValue(from, out var set))
      connections[from] = set = [];

    set.Add(to);
  }
}

static ushort GetResult(Graph graph)
{
  var candidates = graph
    .Where(node => node.Value.Count == 4)
    .Select(node => node.Key)
    .ToHashSet();

  while (candidates.Count > 1)
  {
    candidates = candidates
      .Where(candidate => graph[candidate].All(candidates.Contains))
      .ToHashSet();
  }

  return candidates.Single();
}

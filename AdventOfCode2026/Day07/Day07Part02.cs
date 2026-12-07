#!/usr/bin/env dotnet

const double epsilon = 1e-9;

var input = File.ReadLines("input");
var instructions = input.Select(ParseInstruction).ToList();
var columns = GetColumns(instructions);
var matrix = instructions.Select(GetRow).ToArray();
Reduce();
var result = GetResult("X");

Console.WriteLine(result);
return;

static Instruction ParseInstruction(string input)
{
  return input.Split(' ', ',') switch
  {
    [var key, "is", "at", var x, var y] => new Exact(key, Position.From(x, y)),
    [var key, "is", var x, var y, "from", var from] => new Relative(key, Position.From(x, y), from),
    [var key, "is", "between", var first, "and", var second] => new Between(key, first, second),
    _ => throw new ArgumentException("invalid instruction", nameof(input))
  };
}

static Dictionary<string, int> GetColumns(List<Instruction> instructions)
{
  var names = new Dictionary<string, int>();
  foreach (var instruction in instructions)
  {
    switch (instruction)
    {
      case Exact exact:
        names.TryAdd(exact.Key, names.Count);
        break;
      case Relative relative:
        names.TryAdd(relative.Key, names.Count);
        names.TryAdd(relative.From, names.Count);
        break;
      case Between between:
        names.TryAdd(between.Key, names.Count);
        names.TryAdd(between.First, names.Count);
        names.TryAdd(between.Second, names.Count);
        break;
    }
  }

  return names;
}

double[] GetRow(Instruction instruction)
{
  var row = new double[columns.Count + 2];
  switch (instruction)
  {
    case Exact exact:
      row[columns[exact.Key]] = 1;
      row[^2] = exact.Position.X;
      row[^1] = exact.Position.Y;
      break;
    case Relative relative:
      row[columns[relative.Key]] = 1;
      row[columns[relative.From]] = -1;
      row[^2] = relative.Shift.X;
      row[^1] = relative.Shift.Y;
      break;
    case Between between:
      row[columns[between.Key]] = 2;
      row[columns[between.First]] = -1;
      row[columns[between.Second]] = -1;
      break;
  }

  return row;
}

void SwapRows(int a, int b)
{
  (matrix[a], matrix[b]) = (matrix[b], matrix[a]);
}

void ScaleRow(int row, double factor)
{
  for (var i = 0; i < matrix[row].Length; i++)
    matrix[row][i] *= factor;
}

void SubtractRow(int target, int source, double factor)
{
  for (var i = 0; i < matrix[target].Length; i++)
    matrix[target][i] -= matrix[source][i] * factor;
}

void Reduce()
{
  var pivot = 0;
  for (var column = 0; column < columns.Count && pivot < matrix.Length; column++)
  {
    var max = Enumerable
      .Range(pivot, matrix.Length - pivot)
      .MaxBy(row => Math.Abs(matrix[row][column]));

    if (Math.Abs(matrix[max][column]) < epsilon)
      continue;

    SwapRows(pivot, max);
    ScaleRow(pivot, 1d / matrix[pivot][column]);

    for (var i = 0; i < matrix.Length; i++)
      if (i != pivot && matrix[i][column] != 0)
        SubtractRow(i, pivot, matrix[i][column]);

    pivot++;
  }
}

Position GetResult(string name)
{
  var column = columns[name];
  var pivot = Enumerable
    .Range(0, matrix.Length)
    .Single(row => Math.Abs(matrix[row][column]) > epsilon);

  var x = (int)Math.Round(matrix[pivot][^2]);
  var y = (int)Math.Round(matrix[pivot][^1]);

  return new Position(x, y);
}

internal readonly union Instruction(Exact, Relative, Between);
internal readonly record struct Exact(string Key, Position Position);
internal readonly record struct Relative(string Key, Position Shift, string From);
internal readonly record struct Between(string Key, string First, string Second);
internal readonly record struct Position(int X, int Y)
{
  public static Position From(string x, string y) => new(int.Parse(x), int.Parse(y));

  public override string ToString() => $"{X},{Y}";
}

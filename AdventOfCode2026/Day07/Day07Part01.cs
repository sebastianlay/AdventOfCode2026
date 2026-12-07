#!/usr/bin/env dotnet

var input = File.ReadLines("input");
var parsed = input.Select(ParseInstruction);
var instructions = parsed.ToLookup(i => i.Key, i => i.Instruction);
var result = GetResult("SHOVEL");

Console.WriteLine(result);
return;

static (string Key, Instruction Instruction) ParseInstruction(string input)
{
  return input.Split(' ', ',') switch
  {
    [var key, "is", "at", var x, var y] => (key, new Exact(Position.From(x, y))),
    [var key, "is", var x, var y, "from", var from] => (key, new Relative(Position.From(x, y), from)),
    [var key, "is", "between", var first, "and", var second] => (key, new Between(first, second)),
    _ => throw new ArgumentException("invalid instruction", nameof(input))
  };
}

Position GetResult(string key)
{
  return instructions[key].First() switch
  {
    Exact exact => exact.Position,
    Relative relative => GetResult(relative.From) + relative.Shift,
    Between between => GetResult(between.First) / GetResult(between.Second),
  };
}

internal readonly union Instruction(Exact, Relative, Between);
internal readonly record struct Exact(Position Position);
internal readonly record struct Relative(Position Shift, string From);
internal readonly record struct Between(string First, string Second);
internal readonly record struct Position(int X, int Y)
{
  public static Position From(string x, string y)
    => new(int.Parse(x), int.Parse(y));

  public static Position operator +(Position position, Position shift)
    => new(position.X + shift.X, position.Y + shift.Y);

  public static Position operator /(Position from, Position to)
    => new((from.X + to.X) >>> 1, (from.Y + to.Y) >>> 1);

  public override string ToString()
    => $"{X},{Y}";
}

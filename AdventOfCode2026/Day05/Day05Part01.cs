#!/usr/bin/env dotnet

var input = File.ReadLines("input").First();
var buttons = input.Split(' ').Select(ParseButton).ToArray();
var combinations = GetCombinations(buttons);
var result = combinations.Select(PressButtons).Distinct().Sum();

Console.WriteLine(result);
return;

static Button ParseButton(string input)
{
  if (input.Length == 3)
    return new Enter(byte.Parse(input[1..2]));

  return input[1] switch
  {
    '*' => new Multiply(byte.Parse(input[2..3])),
    '/' => new Divide(byte.Parse(input[2..3])),
    'o' => new Oct(),
    'b' => new Delete(),
     _  => new Replace(input[1], input[4])
  };
}

static IEnumerable<Button[]> GetCombinations(Button[] buttons)
{
  foreach (var a in buttons)
    foreach (var b in buttons)
      foreach (var c in buttons)
        yield return [a, b, c];
}

static int PressButtons(Button[] buttons)
{
  return buttons.Aggregate(0, (result, button) => button switch
  {
    Enter enter => result * 10 + enter.Value,
    Multiply multiply => result * multiply.Value,
    Divide divide => result / divide.Value,
    Replace replace => int.Parse($"{result}".Replace(replace.Source, replace.Target)),
    Oct => int.Parse(Convert.ToString(result, 8)),
    Delete => result / 10
  });
}

internal readonly union Button(Enter, Multiply, Divide, Replace, Oct, Delete);
internal readonly record struct Enter(byte Value);
internal readonly record struct Multiply(byte Value);
internal readonly record struct Divide(byte Value);
internal readonly record struct Replace(char Source, char Target);
internal readonly record struct Oct;
internal readonly record struct Delete;

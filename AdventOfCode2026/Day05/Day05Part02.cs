#!/usr/bin/env dotnet

var input = File.ReadLines("input").First();
var buttons = input.Split(' ').Select(ParseButton).ToArray();
var result = GetReachable(buttons).Sum();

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

static IEnumerable<int> GetReachable(Button[] buttons)
{
  var reachable = new bool[10_000];
  UpdateReachable(buttons, reachable, 0);

  return reachable.Select((b, i) => b ? i : 0);
}

static void UpdateReachable(Button[] buttons, bool[] reachable, int start)
{
  foreach (var button in buttons)
  {
    var result = PressButton(button, start);
    if (result >= reachable.Length || reachable[result])
      continue;

    reachable[result] = true;
    UpdateReachable(buttons, reachable, result);
  }
}

static int PressButton(Button button, int result)
{
  return button switch
  {
    Enter enter => result * 10 + enter.Value,
    Multiply multiply => result * multiply.Value,
    Divide divide => result / divide.Value,
    Replace replace => int.Parse($"{result}".Replace(replace.Source, replace.Target)),
    Oct => int.Parse(Convert.ToString(result, 8)),
    Delete => result / 10
  };
}

internal readonly union Button(Enter, Multiply, Divide, Replace, Oct, Delete);
internal readonly record struct Enter(byte Value);
internal readonly record struct Multiply(byte Value);
internal readonly record struct Divide(byte Value);
internal readonly record struct Replace(char Source, char Target);
internal readonly record struct Oct;
internal readonly record struct Delete;

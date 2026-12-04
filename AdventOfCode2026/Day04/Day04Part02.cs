#!/usr/bin/env dotnet

var barcodes = File.ReadLines("input");
var barcode = string.Concat(barcodes);
var result = GetMinimumInstructions(barcode);

Console.WriteLine(result);
return;

static int GetMinimumInstructions(string barcode)
{
  for (var length = 1; length < barcode.Length; length++)
    if (IsValid(barcode, length))
      return length;
  
  return barcode.Length;
}

static bool IsValid(string barcode, int length)
{
  var pattern = new char?[length];
  foreach(var (index, character) in barcode.Index())
  {
    if (character == '?')
      continue;
    
    var slot = index % length;
    
    if (pattern[slot] is null)
      pattern[slot] = character;
    else if (pattern[slot] != character)
      return false;
  }
  
  return true;
}

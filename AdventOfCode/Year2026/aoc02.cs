#!/usr/bin/env dotnet

using System.Text;

Console.WriteLine("2026 - Day02 Start");
long answer = 0;

string input = new AoC().testInput;
string pattern = "roygbv";
Console.WriteLine($"Input read: {input}");
int loopPointer = 1;
int inputPointer = 0;
while (loopPointer <= pattern.Length && inputPointer < input.Length)
{
    // reset pointer if we reach the end of the pattern
    if (loopPointer == pattern.Length) { loopPointer = 0; }
    //Console.WriteLine($"Pointer: {loopPointer}, InputPointer: {inputPointer}, Pattern: {pattern[loopPointer]}");
    // match found? then move to the next input character
    if (pattern[loopPointer] == input[inputPointer]) { inputPointer++; }
    loopPointer++;
    answer++; // always add another step to the answer 
}

Console.WriteLine($"Answer 1 : {answer}");

// part 2: Sort the input and find the longest sequence of the same color
// rvbgyo is the targetted output combination 
string maxPattern = "rvbgyo";
StringBuilder sb = new StringBuilder(input.Length);
for (int i = 0; i < maxPattern.Length; i++)
{
    for (int j = 0; j < input.Length; j++)
    {
        if (input[j] == maxPattern[i])
        {
            sb.Append(input[j]);
        }
    }
}
input = sb.ToString();
loopPointer = 1;
inputPointer = 0;
answer = 0;
while (loopPointer <= pattern.Length && inputPointer < input.Length)
{
    // reset pointer if we reach the end of the pattern
    if (loopPointer == pattern.Length) { loopPointer = 0; }
    //Console.WriteLine($"Pointer: {loopPointer}, InputPointer: {inputPointer}, Pattern: {pattern[loopPointer]}");

    if (pattern[loopPointer] == input[inputPointer]) { inputPointer++; }
    loopPointer++;
    answer++;
}

Console.WriteLine($"Answer 2 : {answer}");


Console.WriteLine("2026 - Day 02 End");
public class AoC
{
    public string testInput = @"rybryb";


    public string input = @"";
}
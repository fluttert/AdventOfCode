#!/usr/bin/env dotnet

Console.WriteLine("2026 - Day01 Start");
int[] input = Array.ConvertAll(new AoC().input.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries), int.Parse);
Console.WriteLine($"Lines parsed: {input.Length}");

Dictionary<int, int> frequency = new();
foreach (int i in input)
{
    if (frequency.ContainsKey(i) == false)
    {
        frequency.Add(i, 0);
    }
    frequency[i]++;

}

Dictionary<int, int> frequencyHigh = frequency.OrderByDescending(x => x.Value)
                .Take(3)
                .ToDictionary(x => x.Key, x => x.Value);


long answer = 1;
foreach (var kvp in frequencyHigh)
{
    Console.WriteLine($"Value: {kvp.Key}, Count: {kvp.Value}");
    answer *= (long)kvp.Key;
}
Console.WriteLine($"Answer 1 : {answer}");

Dictionary<int, int> frequencyLow = frequency.OrderBy(x => x.Value)
                .Take(3)
                .ToDictionary(x => x.Key, x => x.Value);


answer = 1;
foreach (var kvp in frequencyLow)
{
    Console.WriteLine($"Value: {kvp.Key}, Count: {kvp.Value}");
    answer *= (long)kvp.Key;
}
Console.WriteLine($"Answer 2: {answer}");


Console.WriteLine("2026 - Day 01 End");
public class AoC
{
    public string testInput = @"57
57
55
57
76
78
57
45
43
78
43
76
43
78
57
45
57
76
43
43
76";


    public string input = @"
";
}
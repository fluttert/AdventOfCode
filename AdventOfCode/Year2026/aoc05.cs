#!/usr/bin/env dotnet

using System.Diagnostics;

Console.WriteLine("2026 - Day05 Start");
var sw = Stopwatch.StartNew();
long answer = 0;

string[] input = new AoC().input.Split([' ', '[', ']'], StringSplitOptions.RemoveEmptyEntries);
HashSet<int> numbers = new();
Queue<List<string>> q = new();
FancyMicrowave fm = new FancyMicrowave();
for (int i = 0; i < input.Length; i++)
{
    q.Enqueue(new List<string> { input[i] });
}

while (q.Count > 0)
{
    var current = q.Dequeue();
    //Console.WriteLine($"current: {string.Join(',', current)}");

    // calculate the result of the current sequence
    int res = fm.calculate(current);
    numbers.Add(res);

    // don't add sequences that have 3 items already OR currently do nothing
    if (current.Count == 3 || res == 0) { continue; }

    // add new sequences to the queue
    for (int i = 0; i < input.Length; i++)
    {
        // create a new sequence by adding the current input to the current sequence
        var next = new List<string>(current) { input[i] };
        q.Enqueue(next);
    }
}

answer = numbers.Sum();

Console.WriteLine($"Answer 1 : {answer} in {sw.ElapsedMilliseconds} ms");
sw.Restart();
numbers = new();
q = new();
for (int i = 0; i < input.Length; i++)
{
    q.Enqueue(new List<string> { input[i] });
}

while (q.Count > 0)
{
    var current = q.Dequeue();
    //Console.WriteLine($"current: {string.Join(',', current)}");

    // calculate the result of the current sequence
    int res = fm.calculate(current);


    // no more then 4 digits, and if number already was hit, we dont need it again
    if (numbers.Contains(res) || res>9999) { continue; }
    numbers.Add(res);

    // add new sequences to the queue
    for (int i = 0; i < input.Length; i++)
    {
        // create a new sequence by adding the current input to the current sequence
        var next = new List<string>(current) { input[i] };
        q.Enqueue(next);
    }
}

answer = numbers.Sum();

Console.WriteLine($"Answer 2 : {answer} in {sw.ElapsedMilliseconds} ms");


Console.WriteLine("2026 - Day 05 End");

public class FancyMicrowave
{
    public int calculate(List<string> input)
    {
        int result = 0;
        for (int i = 0; i < input.Count; i++)
        {
            string instruction = input[i];
            if (instruction == "bksp") { result /= 10; continue; }
            if (instruction == "oct")
            {
                string s = Convert.ToString(result, 8);
                result = int.Parse(s);
                continue;

            }
            if (instruction.StartsWith('*')) { result *= int.Parse(instruction[1..]); continue; }
            if (instruction.StartsWith('/')) { result /= int.Parse(instruction[1..]); continue; }
            if (instruction.Contains('>'))
            {
                string s = "" + result;
                s = s.Replace(instruction[0], instruction[^1]);
                result = int.Parse(s);
                continue;
            }

            // else just add the number to the end of the current string
            result = result * 10 + int.Parse(instruction);

        }
        // Console.WriteLine($"calculate({string.Join(',', input)}) = {result}");
        return result;
    }
}

public class AoC
{

    public string tinput = @"[9] [*9] [/2] [1->9] [oct] [bksp]";


    public string input = @"";
}
using System;
using System.Collections.Generic;
using System.Linq;

namespace AdventOfCode.Year2023;

public class Day09 : IAoC
{
    // Puzzle can be found on: https://adventofcode.com/2023/day/9
    public string SolvePart1(string input)
    {
        string[] lines = input.Split(Environment.NewLine);
        long sumOfExtrapolatedNumbers = 0;
        for (int i = 0; i < lines.Length; i++)
        {
            List<int> line = Array.ConvertAll(lines[i].Split(' '), int.Parse).ToList();
            int nextNumber = 0;
            while (line.Distinct().Count() > 1) {     
                nextNumber += line[^1];             // save last number
                List<int> updatedLine = new();            
                for (int j = 1; j < line.Count(); j++) {
                    // derive numbers
                    updatedLine.Add(line[j] - line[j-1]);
                }
                line = updatedLine;
            }
            nextNumber += line[^1];
            sumOfExtrapolatedNumbers += nextNumber;
        }

        return "" + sumOfExtrapolatedNumbers;
    }

    public string SolvePart2(string input)
    {
        string[] lines = input.Split(Environment.NewLine);
        long sumOfExtrapolatedNumbers = 0;
        for (int i = 0; i < lines.Length; i++)
        {
            List<int> line = Array.ConvertAll(lines[i].Split(' '), int.Parse).ToList();
            List<int> rollUp = new();
            while (line.Distinct().Count() > 1)
            {
                rollUp.Add(line[0]);            // save first number
                List<int> updatedLine = new();// create new list
                for (int j = 1; j < line.Count(); j++)
                {   // derive numbers
                    updatedLine.Add(line[j] - line[j - 1]);
                }
                line = updatedLine;
            }
            int prevNumber = line[0];
            for (int j = rollUp.Count - 1; j >= 0; j--) { prevNumber = rollUp[j] - prevNumber; }
            sumOfExtrapolatedNumbers += prevNumber;
        }

        return "" + sumOfExtrapolatedNumbers;
    }

    public string GetInput()
    {
        return new Inputs.Year2023.Day09Input().Input;
//        return """
//0 3 6 9 12 15
//1 3 6 10 15 21
//10 13 16 21 30 45
//""";
    }
}
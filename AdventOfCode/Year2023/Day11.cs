using System;
using System.Collections.Generic;
using System.Linq;

namespace AdventOfCode.Year2023;

public class Day11 : IAoC
{
    private const char EmptySpace = '.';
    private const char Galaxy = '#';
    private const long ExpandFactor = 1_000_000;

    // Puzzle can be found on: https://adventofcode.com/2023/day/11
    public string SolvePart1(string input)
    {
        string[] grid = input.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
        // determine empty rows & columns
        int x = 0, y = 0;
        HashSet<int> emptyColumns = DetermineEmptyColumns(grid);
        HashSet<int> emptyRows = DetermineEmptyRows(grid);

        // create set of coordinates (updated)
        List<(int x, int y)> galaxies = new();
        for (int i = 0; i < grid.Length; i++)
        {
            y = 0;
            if (emptyRows.Contains(i)) { x++; }
            for (int j = 0; j < grid[i].Length; j++)
            {
                if (emptyColumns.Contains(j)) { y++; }
                if (grid[i][j] is Galaxy)
                {
                    galaxies.Add((x, y));
                }
                y++;
            }
            x++;
        }

        // do manhattan distance between all stars
        long distance = 0;
        for (int i = 0; i < galaxies.Count; i++)
        {
            for (int j = i + 1; j < galaxies.Count; j++)
            {
                distance += Math.Abs(galaxies[i].x - galaxies[j].x) + Math.Abs(galaxies[i].y - galaxies[j].y);
            }
        }
        return "" + distance;
    }

    public string SolvePart2(string input)
    {
        string[] grid = input.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
        // determine empty rows & columns
        long x = 0, y = 0;
        HashSet<int> emptyColumns = DetermineEmptyColumns(grid);
        HashSet<int> emptyRows = DetermineEmptyRows(grid);

        // create set of coordinates (updated)
        List<(long x, long y)> galaxies = new();
        for (int i = 0; i < grid.Length; i++)
        {
            y = 0;
            if (emptyRows.Contains(i)) { x += ExpandFactor -1; }
            for (int j = 0; j < grid[i].Length; j++)
            {
                if (emptyColumns.Contains(j)) { y+= ExpandFactor-1; ; }
                if (grid[i][j] is Galaxy)
                {
                    galaxies.Add((x, y));
                }
                y++;
            }
            x++;
        }

        // do manhattan distance between all stars
        long distance = 0;
        for (int i = 0; i < galaxies.Count; i++)
        {
            for (int j = i + 1; j < galaxies.Count; j++)
            {
                distance += Math.Abs(galaxies[i].x - galaxies[j].x) + Math.Abs(galaxies[i].y - galaxies[j].y);
            }
        }
        return "" + distance;
    }

    public string GetInput()
    {
        return new Inputs.Year2023.Day11Input().Input;
//        return """
//...#......
//.......#..
//#.........
//..........
//......#...
//.#........
//.........#
//..........
//.......#..
//#...#.....
//""";
    }

    public HashSet<int> DetermineEmptyRows(string[] grid)
    {
        HashSet<int> result = new();
        for (int i = 0; i < grid.Length; i++)
        {
            if (grid[i].Distinct().All(x => x is EmptySpace)) { result.Add(i); }
        }
        return result;
    }

    public HashSet<int> DetermineEmptyColumns(string[] grid)
    {
        HashSet<int> emptyColumns = new();
        for (int i = 0; i < grid[0].Length; i++)
        {
            bool allEmpty = true;
            for (int j = 0; j < grid.Length; j++)
            {
                if (grid[j][i] is not EmptySpace)
                {
                    allEmpty = false;
                    break;
                }
            }
            if (allEmpty) { emptyColumns.Add(i); }
        }
        return emptyColumns;
    }
}
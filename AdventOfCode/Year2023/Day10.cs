using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace AdventOfCode.Year2023;

public class Day10 : IAoC
{
    public const char START = 'S';

    // Puzzle can be found on: https://adventofcode.com/2023/day/10
    public string SolvePart1(string input)
    {
        string[] grid = input.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
        HashSet<(int x, int y)> pipe = new();   // all pipe pieces
        (int x, int y) piece = determineStart(grid);       // start piece
        pipe.Add(piece);
        piece = determineNextPipePiece(piece, grid);
        while (pipe.Contains(piece) is false)
        {
            pipe.Add(piece);
            // follow the pipe
            piece = followPipe(piece, pipe, grid);
        }
        int pipeLength = (pipe.Count / 2);
        return ""+ pipeLength;
    }

    public string SolvePart2(string input)
    {
        string[] grid = input.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
        // determine pipe
        HashSet<(int x, int y)> pipe = new();   // all pipe pieces
        (int x, int y) piece = determineStart(grid);       // start piece
        pipe.Add(piece);
        piece = determineNextPipePiece(piece, grid);        // Start does not have a direction
        while (pipe.Contains(piece) is false)
        {
            pipe.Add(piece);
            // follow the pipe
            piece = followPipe(piece, pipe, grid);
        }

        // if you take a diagonal line from (0,0) to (X.length, Y.Length) 
        // then you know all points enclosed only have walls left of it IF it has an odd number
        // .||.|III|  (I = enclosed)
        int enclosedTiles = 0;
        HashSet<char> walls = new HashSet<char>() {'|','L','J', 'S'};   // S is in my input an J
        for (int i = 0; i < grid.Length; i++) {
            for (int j = 0; j < grid[i].Length; j++) {
                if (pipe.Contains((i, j))) { continue; }
                int pipeSymbols = 0;
                for (int k = j-1; k >= 0; k--) {
                    if (pipe.Contains((i, k)) && walls.Contains(grid[i][k])) { pipeSymbols++; }
                }
                if (pipeSymbols % 2 is not 0) { 
                    enclosedTiles++;
                    Console.WriteLine($"({i},{j}) is enclosed");
                }
            }
        }

        return "" + enclosedTiles;
        
    }

    public string GetInput()
    {
        return new Inputs.Year2023.Day10Input().Input;
//        return """
//...........
//.S-------7.
//.|F-----7|.
//.||.....||.
//.||.....||.
//.|L-7.F-J|.
//.|..|.|..|.
//.L--J.L--J.
//...........

//""";
    }

    public (int x, int y) followPipe((int x, int y) piece, HashSet<(int x, int y)> pipe, string[] grid)
    {
        char curPiece = grid[piece.x][piece.y];
        if (curPiece == '|') { return pipe.Contains((piece.x + 1, piece.y)) ? (piece.x - 1, piece.y) : (piece.x + 1, piece.y); }
        if (curPiece == '-') { return pipe.Contains((piece.x, piece.y + 1)) ? (piece.x, piece.y - 1) : (piece.x, piece.y + 1); }
        if (curPiece == 'F') { return pipe.Contains((piece.x, piece.y + 1)) ? (piece.x + 1, piece.y) : (piece.x, piece.y + 1); }
        if (curPiece == 'L') { return pipe.Contains((piece.x, piece.y + 1)) ? (piece.x - 1, piece.y) : (piece.x, piece.y + 1); }
        if (curPiece == '7') { return pipe.Contains((piece.x, piece.y - 1)) ? (piece.x + 1, piece.y) : (piece.x, piece.y - 1); }
        if (curPiece == 'J') { return pipe.Contains((piece.x, piece.y - 1)) ? (piece.x - 1, piece.y) : (piece.x, piece.y - 1); }
        return piece;
    }

    public (int x, int y) determineNextPipePiece((int x, int y) currentPiece, string[] grid)
    {
        int curX = currentPiece.x, curY = currentPiece.y;
        if (curX - 1 >= 0 && ((grid[curX - 1][curY] == '|' || grid[curX - 1][curY] == 'F') || grid[curX - 1][curY] == '7')) { return (curX - 1, curY); }
        if (curX + 1 < grid.Length && ((grid[curX + 1][curY] == '|' || grid[curX + 1][curY] == 'L') || grid[curX + 1][curY] == 'J')) { return (curX + 1, curY); }
        if (curY - 1 >= 0 && ((grid[curX][curY - 1] == '-' || grid[curX][curY - 1] == 'F') || grid[curX][curY - 1] == 'L')) { return (curX, curY - 1); }
        if (curY + 1 < grid[0].Length && ((grid[curX + 1][curY] == '-' || grid[curX][curY + 1] == '7') || grid[curX][curY + 1] == 'J')) { return (curX, curY + 1); }
        throw new InvalidOperationException($"Invalid pipe, current piece: {grid[curX][curY]} ({curX},{curY})");
    }

    public (int x, int y) determineStart(string[] grid)
    {
        (int x, int y) startingPosition = (-1, -1);
        for (int i = 0; i < grid.Length; i++)
        {
            if (grid[i].IndexOf(START) is not -1)
            {
                startingPosition.x = i;
                startingPosition.y = grid[i].IndexOf(START);
            }
        }
        return startingPosition;
    }
}
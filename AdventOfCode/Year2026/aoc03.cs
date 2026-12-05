#!/usr/bin/env dotnet

using System.Diagnostics;

Console.WriteLine("2026 - Day03 Start");
var sw = Stopwatch.StartNew();
long answer = 0;

string[] input = new AoC().input.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

for(int i = 0; i < input.Length; i++){
    for(int j = 0; j < input[i].Length; j++)    {
        if(input[i][j] == '#'){
            // top left corner is [i][j]
            for(int k = i+1; k < input.Length; k++){
                if(input[k][j] == '#'){
                    // top right = [k][j]
                    int diff = k-i;
                    // check lower left & lower right (square has same sides)
                    if(j+diff<input[0].Length && input[i][j+diff] == '#' && input[k][j + diff] == '#')
                    {
                        answer++;
                    }
                }

            }
        }
    }
}
Console.WriteLine($"Answer 1 : {answer} in {sw.ElapsedMilliseconds} ms");
sw.Restart();

answer = 0;

for(int i = 0; i < input.Length; i++){
    for(int j = 0; j < input[i].Length; j++)    {
        if(input[i][j] == '#'){
            // top left corner is [i][j]
            for(int k = i+1; k < input.Length; k++){
                for(int l =j; l<input[i].Length; l++) {
                    // top right
                    if(input[k][l] == '#'){
                        int diffx = k-i;
                        int diffy = l-j;
                        // topleft = [i][j]
                        // topright = [k][l] == [i+diffx][j+diffy]
                        // bottomright = [k+diffy][l-diffx]
                        // bottomleft = [i+diffy][j-diffx]

                        //Console.WriteLine($"topleft: ({i},{j}) , topright: ({k},{l}) , bottomright: ({k+diffy},{l-diffx}) , bottomleft: ({i+diffy},{j-diffx}) -- diffx: {diffx} , diffy: {diffy}");

                        // check bounds
                        if(k+diffy<input.Length && l-diffx>=0 && i+diffy<input.Length && j-diffx>=0){
                            // check the actual corners
                            if(input[k+diffy][l-diffx] == '#' && input[i+diffy][j-diffx] == '#'){
                                answer++;
                            }
                        }
                    }
                }
            }
        }
    }
}
Console.WriteLine($"Answer 2 : {answer} in {sw.ElapsedMilliseconds} ms");


Console.WriteLine("2026 - Day 03 End");
public class AoC
{
    public string testinput = @"#######
#######
#######
#######
#######
#######
#######";


    public string input = @"";
}
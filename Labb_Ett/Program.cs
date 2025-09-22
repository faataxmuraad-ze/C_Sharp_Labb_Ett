using System;
using System.Collections.Generic;
using System.Numerics;
class Program
{
    static void Main()
    {
        Console.Write("Skrive number with text : (string): ");
        string input = Console.ReadLine() ?? string.Empty;


        var matches = InputNumbers(input);

        // Delsträng....
        foreach (var Delsträng in matches)
        {
            PrintHighlighted(input, Delsträng.start, Delsträng.length, ConsoleColor.Green);
        }

        // Total_Delsträng
        BigInteger total = BigInteger.Zero;
        foreach (var m in matches)
        {

            total += BigInteger.Parse(m.numberString);
        }

        Console.WriteLine();
        Console.WriteLine($"Total = {total}");
        Console.ResetColor();
    }

    // Hel Strängen
    static List<(int start, int length, string numberString)> InputNumbers(string s)
    {
        var result = new List<(int, int, string)>();

        int i = 0;
        while (i < s.Length)
        {
            if (!char.IsDigit(s[i]))
            {
                i++;
                continue;
            }

            // Hel run Numbers input [i..j)
            int j = i;
            while (j < s.Length && char.IsDigit(s[j])) j++;

            // Talet som börjar och slutar på samma siffra.....

            string segment = s.Substring(i, j - i);


            for (int a = 0; a < segment.Length; a++)
            {
                char c = segment[a];

                for (int b = a + 1; b < segment.Length; b++)
                {
                    if (segment[b] != c) continue;
                    if (b - a + 1 < 2) continue;


                    bool edgeAppearsInside = false;
                    for (int k = a + 1; k <= b - 1; k++)
                    {
                        if (segment[k] == c)
                        {
                            edgeAppearsInside = true;
                            break;
                        }
                    }
                    if (edgeAppearsInside) continue;


                    int globalStart = i + a;
                    int len = b - a + 1;
                    string numStr = s.Substring(globalStart, len);
                    result.Add((globalStart, len, numStr));
                }
            }


            i = j;
        }

        return result;
    }


    static void PrintHighlighted(string original, int start, int length, ConsoleColor color)
    {

        Console.ResetColor();
        if (start > 0) Console.Write(original.Substring(0, start));


        Console.ForegroundColor = color;
        Console.Write(original.Substring(start, length));
        Console.ResetColor();


        int after = start + length;
        if (after < original.Length) Console.Write(original.Substring(after));

        Console.WriteLine();
    }
}

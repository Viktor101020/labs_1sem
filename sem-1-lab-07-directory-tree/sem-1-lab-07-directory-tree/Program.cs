using System;
using System.IO;

internal class Program
{
    // Current line in file
    private static int _lineIndex;

    // Current nesting level
    private static int _depth;

    // File content
    private static string[] _lines = null!;

    private static void Main()
    {
        _lines = File.ReadAllLines("tree.txt");

        Console.WriteLine(_lines[0]);

        _lineIndex = 1;

        PrintTree();

        Console.ReadLine();
    }

    private static void PrintTree()
    {
        while (_lineIndex < _lines.Length)
        {
            var line = _lines[_lineIndex].Trim();

            if (line == "")
            {
                _lineIndex += 2;
                continue;
            }

            if (line == "END")
            {
                _depth--;

                _lineIndex++;

                PrintTree();
            }
            if (_lineIndex+2 < _lines.Length) 
            {
                if (line.StartsWith("BEGIN ") && _lines[_lineIndex + 1].Trim() == "END" && _lines[_lineIndex + 2].Trim().StartsWith("BEGIN "))
                {                    
                    Printvet("├─", line.Substring(6));                    
                }
                else if (line.StartsWith("BEGIN ") && _lines[_lineIndex + 1].Trim() == "END" && _lines[_lineIndex + 2].Trim() == "END")
                {
                    Printvet("└─", line.Substring(6));
                }
                else if (line.StartsWith("BEGIN "))
                {
                    Printvet("├─", line.Substring(6));                    
                }
            }
            else
            {
                if (line.StartsWith("BEGIN "))
                {
                    Printvet("└─", line.Substring(6));
                }
            }

            _lineIndex++;
        }
    }

    private static void Printvet(string vetka, string name)
    {
        Console.Write(GetIndent());
        Console.WriteLine(vetka + name);

        _depth++;

        _lineIndex++;

        PrintTree();
    }

    private static string GetIndent()
    {
        var result = "";

        for (var i = 0; i < _depth; i++)
        {
            result += "│ ";
        }

        return result;
    }
}
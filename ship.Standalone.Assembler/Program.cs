// <copyright file="Program.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Ship.Standalone.Assembler;

/// <summary>
/// Main class.
/// </summary>
internal static class Program
{
    private static void Main()
    {
        List<string> lines = [];

        while (true)
        {
            var line = Console.ReadLine();
            if (string.IsNullOrEmpty(line))
            { // empty because windows doesn't read ^D as EOF :(
                break;
            }

            lines.Add(line);
        }

        Processor.Compiler.Assembler assembler = new();

        assembler.Reset();

        if (assembler.Parse(lines.ToArray()))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("There are errors in your program:");
            Console.ResetColor();

            foreach (var error in assembler.Errors)
            {
                Console.WriteLine(error.ToString());
            }
        }

        using MemoryStream memoryStream = new(assembler.ProgramSize);
        assembler.Assemble(memoryStream);

        using FileStream stream = new("compiled.bin", FileMode.Create, FileAccess.Write);
        stream.Write(memoryStream.GetBuffer());
    }
}
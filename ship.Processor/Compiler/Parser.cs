// <copyright file="Parser.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Ship.Processor.Compiler;

using System.Globalization;
using Ship.Processor.Compiler.Decls;

/// <summary>
/// This class is responsible for parsing the text that is the program into a list of operation declarations, which are then processed by assembler passes.
/// </summary>
/// <param name="parent">The parent of the parser.</param>
/// <seealso cref="Passes.AsmPass"/>
public class Parser(Assembler parent)
{
    /// <summary>
    /// Scans the file.
    /// </summary>
    /// <param name="lines">The program, where each line is an entry in the array.</param>
    /// <returns>The list of operation declarations.</returns>
    public OperationDecl[] ScanFile(string[] lines)
    {
        var decls = new OperationDecl[lines.Length];
        for (var i = 0; i < lines.Length; i++)
        {
            try
            {
                decls[i] = this.ScanLine(lines[i], i);
            }
            catch (Exception e)
            {
                parent.Error(i, $"Plexer exception: {e.Message}");
            }
        }

        return decls;
    }

    private static ushort? ParseNumber(string arg)
    {
        if (arg.StartsWith("0x"))
        { // binary
            if (ushort.TryParse(arg[2..], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out ushort result))
            {
                return result;
            }
        }
        else if (arg.StartsWith("0b"))
        {
            if (ushort.TryParse(
                    arg[2..],
                    NumberStyles.BinaryNumber,
                    CultureInfo.InvariantCulture,
                    out var result))
            {
                return result;
            }
        }
        else if (arg.StartsWith("0o"))
        {
            try
            {
                var val = Convert.ToUInt16(arg[2..].Replace("_", string.Empty), 8);
                return val;
            }
            catch
            {
                // ignored
            }
        }
        else if (ushort.TryParse(
                     arg.Replace("_", string.Empty),
                     NumberStyles.Integer,
                     CultureInfo.InvariantCulture,
                     out var result))
        {
            return result;
        }

        return null;
    }

    private static PlusNextWordArg ScanNextWordArg(string arg)
    {
        ushort? value = null;
        string? label = null;
        Register? register = null;

        if (arg.All(char.IsAsciiLetterOrDigit) && !char.IsAsciiDigit(arg[0]) && arg.Length > 3)
        {
            label = arg;
        }

        var parseNextWordAttempt = ParseNumber(arg);
        if (parseNextWordAttempt != null)
        {
            value = parseNextWordAttempt;
        }

        register = arg.ToUpper() switch
        {
            "A" => Register.A,
            "B" => Register.B,
            "C" => Register.C,
            "X" => Register.X,
            "Y" => Register.Y,
            "Z" => Register.Z,
            "I" => Register.I,
            "J" => Register.J,
            _ => register,
        };

        return new PlusNextWordArg(value, label, register);
    }

    private OperationDecl ScanLine(string line, int lineNumber)
    {
        if (line.Contains(';'))
        { // also skip comments, except they might be at some point in the line or smth
            int commentStart = line.IndexOf(';');
            line = line[..commentStart];
        }

        line = line.Trim();

        if (line == string.Empty)
        {
            return null!;
        }

        if (line.EndsWith(':'))
        { // label
            var labelName = line[..^1];

            if (labelName.All(char.IsAsciiLetterOrDigit) && !char.IsAsciiDigit(labelName[0]) && labelName.Length > 3)
            {
                return new LabelDecl(lineNumber, labelName, null);
            }

            if (labelName.Length < 3)
            {
                parent.Error(lineNumber, $"Invalid label name: {labelName} is too short (min. 4 characters)");
            }

            parent.Error(lineNumber, $"Invalid label name: {labelName} (<-- goddamn that's an ugly ass label)");
            return null!;
        }

        var opcode = line.Length > 2 ? line[..3].Replace(" ", string.Empty) : line;
        string[] args;

        if (line.Length > 1)
        {
            line = opcode.Length == 2 ? line[2..] : line[3..];
        }

        if (line.Length != 0 && line[0] != ' ')
        {
            parent.Error(lineNumber, "Expected space after opcode");
            return null!;
        }

        if (line.Length != 0)
        {
            line = line[1..];
            args = line.Split(',');
            for (int i = 0; i < args.Length; i++)
            {
                args[i] = args[i].Trim();
            }
        }
        else
        {
            args = [];
        }

        OpcodeDecl? decl = Assembler.Opcodes.Find(op => string.Equals(op.Name, opcode, StringComparison.OrdinalIgnoreCase));

        if (decl == null)
        {
            parent.Error(lineNumber, $"Unknown opcode \"{opcode}\"");
            return null!;
        }

        if (decl.ArgCount != args.Length)
        {
            parent.Error(lineNumber, $"Unexpected number of arguments. Expected {decl.ArgCount}, got {args.Length}");
            return null!;
        }

        ArgumentDecl[] argDecls = new ArgumentDecl[args.Length];

        for (int i = 0; i < args.Length; i++)
        {
            argDecls[i] = this.ScanArgument(args[i], lineNumber, i);
            if (argDecls[i] == null!)
            {
                return null!;
            }
        }

        return new InstructionDecl(lineNumber, decl, argDecls);
    }

    private ArgumentDecl ScanArgument(string arg, int lineNumber, int position)
    {
        Register? register = null;
        ArgumentType type = ArgumentType.IHaveNoFuckingClue;
        ushort? immediateValue = null;
        string? labelID = null;
        bool isPointer = false;

        // Determining arguments that 100% don't change
        switch (arg)
        {
            case "POP" or "[SP++]" when position == 0:
                parent.Error(lineNumber, "Invalid argument position: POP can't be in B");
                return null!;
            case "PUSH" or "[--SP]" when position == 1:
                parent.Error(lineNumber, "Invalid argument position: PUSH can't be in A");
                return null!;
        }

        switch (arg.ToUpper())
        {
            case "POP" or "PUSH" or "[SP++]" or "[--SP]":
                type = ArgumentType.StackManipulation;
                goto argumentScanEnd;
            case "PEEK" or "[SP]":
                type = ArgumentType.StackPeek;
                goto argumentScanEnd;
            case "SP":
                type = ArgumentType.StackPointer;
                goto argumentScanEnd;
            case "PC":
                type = ArgumentType.ProgramCounter;
                goto argumentScanEnd;
            case "EX":
                type = ArgumentType.ExcessRegister;
                goto argumentScanEnd;
        }

        if (arg.StartsWith('[') && !arg.EndsWith(']'))
        {
            parent.Error(lineNumber, $"Invalid argument \"{arg}\": pointer should both open and close with a square bracket");
            return null!;
        }

        if (arg.StartsWith('[') && arg.EndsWith(']'))
        {
            isPointer = true;
            arg = arg[1..^1];
        }

        if (arg.All(char.IsAsciiLetterOrDigit) && !char.IsAsciiDigit(arg[0]) && arg.Length > 3)
        {
            type = isPointer ? ArgumentType.NextWordPointer : ArgumentType.NextWord;
            labelID = arg;

            goto argumentScanEnd;
        }

        ushort? parseNumberAttempt = ParseNumber(arg);
        if (parseNumberAttempt != null)
        {
            type = isPointer ? ArgumentType.NextWordPointer : ArgumentType.NextWord;
            immediateValue = parseNumberAttempt;
        }

        if (isPointer && arg.Contains('+'))
        {
            type = ArgumentType.RegisterNextWordPointer;
            var parts = arg.Split('+');
            for (var i = 0; i < parts.Length; i++)
            {
                parts[i] = parts[i].Trim();
            }

            // worst piece of code in this project
            var arg1 = ScanNextWordArg(parts[0]);
            var arg2 = ScanNextWordArg(parts[1]);
            if (arg1.Reg == null && arg2.Reg == null)
            {
                parent.Error(lineNumber, $"{arg} doesn't have any register?");
                return null!;
            }

            if (arg1.Reg != null && arg2.Reg != null)
            {
                parent.Error(lineNumber, $"{arg} can't sum an arg with an arg");
                return null!;
            }

            register = arg1.Reg ?? arg2.Reg;

            if (arg1.Value == null && arg1.Reg == null && arg1.Label != null)
            {
                labelID = arg1.Label;
            }

            if (arg2.Value == null && arg2.Reg == null && arg2.Label != null)
            {
                labelID = arg1.Label;
            }

            if (arg1 is { Value: not null, Reg: null, Label: null })
            {
                immediateValue = arg1.Value;
            }

            if (arg2 is { Value: not null, Reg: null, Label: null })
            {
                immediateValue = arg2.Value;
            }

            goto argumentScanEnd;
        }

        if (arg.StartsWith("PICK"))
        {
            type = ArgumentType.StackPick;
            arg = arg[4..];
            arg = arg.Trim();

            if (arg.All(char.IsAsciiLetterOrDigit) && !char.IsAsciiDigit(arg[0]) && arg.Length > 3)
            {
                labelID = arg;
            }

            var parseNextWordAttempt = ParseNumber(arg);
            if (parseNextWordAttempt != null)
            {
                immediateValue = parseNextWordAttempt;
            }
        }

        if (arg.Length == 1)
        {
            // Enum.TryParse doesn't work because it also interprets e.g '0' as A register (that's a BUG, not a FEATURE)
            register = arg.ToUpper() switch
            {
                "A" => Register.A,
                "B" => Register.B,
                "C" => Register.C,
                "X" => Register.X,
                "Y" => Register.Y,
                "Z" => Register.Z,
                "I" => Register.I,
                "J" => Register.J,
                _ => register,
            };

            if (register != null && isPointer)
            {
                type = ArgumentType.RegisterPointer;
            }
            else if (register != null)
            {
                type = ArgumentType.Register;
            }
        }

        argumentScanEnd:

        if (type == ArgumentType.IHaveNoFuckingClue)
        {
            parent.Error(lineNumber, $"Couldn't parse argument \"{arg}\"");
        }

        return new ArgumentDecl(type, register, position, immediateValue, labelID);
    }
}

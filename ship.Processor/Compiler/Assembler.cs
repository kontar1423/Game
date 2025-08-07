// <copyright file="Assembler.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Ship.Processor.Compiler;

using System.Diagnostics.CodeAnalysis;
using Ship.Processor.Compiler.Decls;
using Ship.Processor.Compiler.Passes;

/// <summary>
/// The assembler class is used to (duh) assemble programs.
/// </summary>
public class Assembler
{
    /// <summary>
    /// The global opcode table.
    /// </summary>
    public static readonly List<OpcodeDecl> Opcodes =
    [
        new("SET", false, ArgCount: 2, 0x1),
        new("ADD", false, ArgCount: 2, 0x2),
        new("SUB", false, ArgCount: 2, 0x3),
        new("MUL", false, ArgCount: 2, 0x4),
        new("MLI", false, ArgCount: 2, 0x5),
        new("DIV", false, ArgCount: 2, 0x6),
        new("DVI", false, ArgCount: 2, 0x7),
        new("MOD", false, ArgCount: 2, 0x8),
        new("MDI", false, ArgCount: 2, 0x9),
        new("AND", false, ArgCount: 2, 0x0a),
        new("BOR", false, ArgCount: 2, 0x0b),
        new("XOR", false, ArgCount: 2, 0x0c),
        new("SHR", false, ArgCount: 2, 0x0d),
        new("ASR", false, ArgCount: 2, 0x0e),
        new("SHL", false, ArgCount: 2, 0x0f),
        new("IFB", false, ArgCount: 2, 0x10),
        new("IFC", false, ArgCount: 2, 0x11),
        new("IFE", false, ArgCount: 2, 0x12),
        new("IFN", false, ArgCount: 2, 0x13),
        new("IFG", false, ArgCount: 2, 0x14),
        new("IFA", false, ArgCount: 2, 0x15),
        new("IFL", false, ArgCount: 2, 0x16),
        new("IFU", false, ArgCount: 2, 0x17),
        new("ADX", false, ArgCount: 2, 0x1a),
        new("SBX", false, ArgCount: 2, 0x1b),
        new("STI", false, ArgCount: 2, 0x1e),
        new("STD", false, ArgCount: 2, 0x1f),

        // Special opcodes (5 bit)
        new("JSR", true, ArgCount: 1, 0x01),
        new("INT", true, ArgCount: 1, 0x08),
        new("IAG", true, ArgCount: 1, 0x09),
        new("IAS", true, ArgCount: 1, 0x0a),
        new("RFI", true, ArgCount: 1, 0x0b),
        new("IAQ", true, ArgCount: 1, 0x0c),
        new("HWN", true, ArgCount: 1, 0x10),
        new("HWQ", true, ArgCount: 1, 0x11),
        new("HWI", true, ArgCount: 1, 0x12),
    ];

    /// <summary>
    /// Stores the labels collected during parsing.
    /// </summary>
    private readonly Dictionary<string, LabelDecl> labels = [];
    private readonly Parser parser;
    private readonly AsmPass[] passes;

    /// <summary>
    /// The operations.
    /// </summary>
    private OperationDecl[] operations = [];
    private bool hadError;

    /// <summary>
    /// Initializes a new instance of the <see cref="Assembler"/> class. <br/>
    /// There is no need to call Reset(), because the assembler is already in its default state.
    /// </summary>
    public Assembler()
    {
        this.passes =
        [
            new CollectLabelsPass(this),
            new AssemblePass(this),
        ];

        this.parser = new Parser(this);
    }

    /// <summary>
    /// Gets the size of the program, measured in bytes.
    /// </summary>
    public ushort ProgramSize { get; internal set; }

    /// <summary>
    /// Gets the errors that were raised during parsing.
    /// </summary>
    public List<ErrorDecl> Errors { get; } = [];

    /// <summary>
    /// Resets the assembler to its initial state.
    /// </summary>
    public void Reset()
    {
        this.operations = null!;
        this.Errors.Clear();
        this.labels.Clear();
        this.ProgramSize = 0;
        this.hadError = false;
    }

    /// <summary>
    /// Parses the program.
    /// </summary>
    /// <param name="input">The supplied program. Each line is an element in the array.</param>
    /// <returns>Whether the parsing was successful or not.</returns>
    public bool Parse(string[] input)
    {
        this.Reset();
        this.operations = this.parser.ScanFile(input);

        return this.hadError;
    }

    /// <summary>
    /// Assembles the final program, assuming the parsing had no errors.
    /// </summary>
    /// <param name="output">The stream where the program is written to.</param>
    /// <exception cref="ArgumentException">Thrown if the parsing had errors.</exception>
    public void Assemble(MemoryStream output)
    {
        if (this.hadError)
        {
            throw new ArgumentException("can't assemble a program with errors you moron");
        }

        ((AssemblePass)this.passes[1]).SetMemoryStream(output);

        foreach (var pass in this.passes)
        {
            pass.Assemble(ref this.operations);
        }
    }

    /// <summary>
    /// Silently logs an error in the parsing of the program.
    /// </summary>
    /// <param name="line">The line with the error.</param>
    /// <param name="message">The error message.</param>
    internal void Error(int line, string message)
    {
        this.Errors.Add(new ErrorDecl(line, message));
        this.hadError = true;
    }

    /// <summary>
    /// Adds a label to the list.
    /// </summary>
    /// <param name="name">The name of the label.</param>
    /// <param name="label">The label class itself.</param>
    internal void AddLabel(string name, LabelDecl label)
    {
        this.labels.Add(label.LabelName, new LabelDecl(label.LineNumber, label.LabelName, this.ProgramSize));
    }

    /// <summary>
    /// Checks if the labels list contains a label of the name.
    /// </summary>
    /// <param name="name">The name.</param>
    /// <returns>Whether the dictionary contains a label of the name.</returns>
    internal bool ContainsLabel(string name)
    {
        return this.labels.ContainsKey(name);
    }

    /// <summary>
    /// Tries to get the label.
    /// </summary>
    /// <param name="name">Label name.</param>
    /// <param name="label">The desired label.</param>
    /// <returns>Whether the label was found.</returns>
    internal bool TryGetLabel(string name, [NotNullWhen(true)] out LabelDecl? label)
    {
        var result = this.labels.TryGetValue(name, out var decl);

        label = decl;
        return result;
    }
}
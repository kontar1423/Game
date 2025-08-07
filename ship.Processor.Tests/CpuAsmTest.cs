// <copyright file="CpuAsmTest.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Ship.Processor.Tests;

using NUnit.Framework;
using Ship.Processor.Compiler;
using Ship.Processor.VM;

/// <summary>
/// General test involving the assembler and the virtual machine.
/// <seealso cref="SetTests"/>
/// </summary>
internal class CpuAsmTest
{
    private readonly Assembler assembler = new();

    /// <summary>
    /// Gets the processor.
    /// </summary>
    protected VMState Processor { get; } = new();

    /// <summary>
    /// Compiles the code, loads it and steps n times.
    /// </summary>
    /// <param name="code">The code file.</param>
    /// <param name="steps">The amount of steps.</param>
    protected void CompileLoadAndStep(string[] code, int steps = 1)
    {
        this.CompileAndLoad(code);
        for (var i = 0; i < steps; i++)
        {
            DCPU16.Step(this.Processor);
        }
    }

    private void CompileAndLoad(string[] code)
    {
        var parseFailure = this.assembler.Parse(code);

        Assert.That(parseFailure, Is.False, $"Compilation failed:\n{string.Join(Environment.NewLine, this.assembler.Errors)}");
        using MemoryStream ms = new();
        this.assembler.Assemble(ms);

        var input = ms.ToArray();
        var output = new ushort[input.Length / 2]; // every ushort is 2 bytes

        Buffer.BlockCopy(input, 0, output, 0, input.Length);

        DCPU16.Reset(this.Processor);
        this.Processor.Memory.Load(output);
    }
}
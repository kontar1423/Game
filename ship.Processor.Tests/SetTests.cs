// <copyright file="SetTests.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Ship.Processor.Tests;

using NUnit.Framework;

/// <summary>
/// Tests the SET command.
/// </summary>
internal class SetTests : CpuAsmTest
{
    /// <summary>
    /// Register set.
    /// </summary>
    [Test]
    public void SetRegister()
    {
        this.CompileLoadAndStep(["SET A, 0x10"]);

        Assert.That(this.Processor.Registers[0], Is.EqualTo(0x10));
    }

    /// <summary>
    /// Memory cell set.
    /// </summary>
    [Test]
    public void SetMemory()
    {
        this.CompileLoadAndStep(["SET [0x100], 0x10"]);

        Assert.That(this.Processor.Memory[0x100], Is.EqualTo(0x10));
    }

    /// <summary>
    /// Register next word set.
    /// </summary>
    [Test]
    public void SetRegisterNextWord()
    {
        this.CompileLoadAndStep(
            [
                "SET A, 0x10",
                "SET [A + 0x100], 0x10"
            ],
            2);

        Assert.That(this.Processor.Memory[0x110], Is.EqualTo(0x10));
    }

    /// <summary>
    /// Stack push.
    /// </summary>
    [Test]
    public void SetStackPush()
    {
        this.CompileLoadAndStep(["SET PUSH, 0x10"]);

        Assert.That(this.Processor.Memory[this.Processor.SP], Is.EqualTo(0x10));
    }

    /// <summary>
    /// Stack pop.
    /// </summary>
    [Test]
    public void SetStackPop()
    {
        this.CompileLoadAndStep(
            [
                "SET PUSH, 0x10",
                "SET A, POP"
            ],
            2);

        Assert.That(this.Processor.Registers[0], Is.EqualTo(0x10));
    }

    /// <summary>
    /// Stack peek.
    /// </summary>
    [Test]
    public void SetStackPeek()
    {
        this.CompileLoadAndStep(
            [
                "SET PUSH, 0x10",
                "SET A, PEEK"
            ],
            2);

        Assert.That(this.Processor.Registers[0], Is.EqualTo(0x10));
    }

    /// <summary>
    /// Stack pick set.
    /// </summary>
    [Test]
    public void SetStackPick()
    {
        this.CompileLoadAndStep(
            [
                "SET PUSH, 0x10",
                "SET PUSH, 0x5",
                "SET A, PICK 1"
            ],
            3);

        Assert.That(this.Processor.Registers[0], Is.EqualTo(0x10));
    }

    /// <summary>
    /// Stack pointer set.
    /// </summary>
    [Test]
    public void SetStackPointer()
    {
        this.CompileLoadAndStep(["SET SP, 0x100"]);

        Assert.That(this.Processor.SP, Is.EqualTo(0x100));
    }

    /// <summary>
    /// Program counter set.
    /// </summary>
    [Test]
    public void SetProgramCounter()
    {
        this.CompileLoadAndStep(["SET PC, 0x10"]);

        Assert.That(this.Processor.PC, Is.EqualTo(0x10));
    }

    /// <summary>
    /// Excess register set.
    /// </summary>
    [Test]
    public void SetExcessRegister()
    {
        this.CompileLoadAndStep(["SET EX, 0x10"]);

        Assert.That(this.Processor.EX, Is.EqualTo(0x10));
    }
}

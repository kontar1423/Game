// <copyright file="VMState.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Ship.Processor.VM;

using System.Diagnostics.CodeAnalysis;

/// <summary>
/// This data class represents the entire state of the processor.
///
/// </summary>
[SuppressMessage("ReSharper", "InconsistentNaming", Justification = "This is called because of register names. StyleCop doesn't have any way to add abbreviations, so i hope that this will do.")]
public class VMState
{
    /// <summary>
    /// Gets the "RAM" of the CPU.
    /// </summary>
    public Memory Memory { get; } = new();

    /// <summary>
    /// Gets the current operation.
    /// </summary>
    public InstructionInfo CurrentOp { get; internal set; } = new();

    /// <summary>
    /// Gets the registers. From A to Z.
    /// <seealso cref="Ship.Processor.Compiler.Register"/>
    /// </summary>
    public ushort[] Registers { get; } = new ushort[8];

    /// <summary>
    /// Gets the interrupt queue. <br/>
    /// Exceeding the length of 256 will fry the processor.
    /// </summary>
    public Queue<Action<VMState>> InterruptQueue { get; } = new();

    /// <summary>
    /// Gets the list of connected hardware.
    /// </summary>
    public List<IHardware> Hardware { get; } = [];

    /// <summary>
    /// Gets or sets the PC register.
    /// </summary>
    public ushort PC { get; set; }

    /// <summary>
    /// Gets or sets the SP register.
    /// </summary>
    public ushort SP { get; set; }

    /// <summary>
    /// Gets or sets the EX register.
    /// </summary>
    public ushort EX { get; set; }

    /// <summary>
    /// Gets or sets the IA register.
    /// </summary>
    public ushort IA { get; set; }

    /// <summary>
    /// Gets or sets the total cycles.
    /// </summary>
    public uint TotalCycles { get; set; }

    /// <summary>
    /// Gets or sets the cycles performed during one step.
    /// </summary>
    internal uint Cycles { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the CPU is fried. <br/>
    /// This can be done intentionally by executing the HCF instruction.
    /// </summary>
    internal bool Fried { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether to queue the interrupts or execute them immediately.
    /// </summary>
    internal bool QueueInterrupts { get; set; }
}
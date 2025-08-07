// <copyright file="InstructionInfo.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Ship.Processor.VM;

/// <summary>
/// Describes an instruction.
/// </summary>
/// <param name="opcode">The opcode.</param>
/// <param name="mnemonic">The mnemonic.</param>
/// <param name="a">The "A" param.</param>
/// <param name="b">The "B" param.</param>
public class InstructionInfo(ushort opcode, string mnemonic, ushort a, ushort b)
{
    /// <summary>
    /// Initializes a new instance of the <see cref="InstructionInfo"/> class.
    /// </summary>
    public InstructionInfo()
        : this(0x00, "NOP", 0, 0)
    {
    }

    /// <summary>
    /// Gets the opcode.
    /// </summary>
    public ushort Opcode { get; } = opcode;

    /// <summary>
    /// Gets the mnemonic, e.g "NOP".
    /// </summary>
    public string Mnemonic { get; } = mnemonic;

    /// <summary>
    /// Gets the "A" parameter.
    /// </summary>
    public ushort A { get; } = a;

    /// <summary>
    /// Gets the "B" parameter.
    /// </summary>
    public ushort B { get; } = b;
}

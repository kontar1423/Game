// <copyright file="ArgumentType.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Ship.Processor.Compiler.Decls;

using System.Diagnostics.CodeAnalysis;

/// <summary>
/// Defines the argument types.
/// </summary>
public enum ArgumentType : ushort
{
    /// <summary>
    /// Unknown argument type.
    /// </summary>
    [SuppressMessage("ReSharper", "InconsistentNaming", Justification = "I is for I, not for anything like Interface")]
    IHaveNoFuckingClue = 0xff,

    /// <summary>
    /// A register argument. <br/>
    /// E.g: <code>A</code>
    /// </summary>
    Register = 0x0,

    /// <summary>
    /// A pointer to a memory cell, where the address is stored in the register. <br/>
    /// E.g: <code>[A]</code>
    /// </summary>
    RegisterPointer = 0x8,

    /// <summary>
    /// A pointer to a memory cell, where the address is the sum of the value in a register and the next word. <br/>
    /// E.g: <code>[A + 0x10]</code>
    /// </summary>
    RegisterNextWordPointer = 0x10,

    /// <summary>
    /// Stack manipulation. <br/>
    /// E.g: <code>PUSH</code> <code>POP</code>
    /// </summary>
    StackManipulation = 0x18,

    /// <summary>
    /// Stack peek. Shows the latest stack value.
    /// E.g: <code>PEEK</code>
    /// </summary>
    StackPeek = 0x19,

    /// <summary>
    /// Stack pick. Shows one of the stack values.
    /// E.g: <code>PICK 2</code>
    /// </summary>
    StackPick = 0x1A,

    /// <summary>
    /// A stack pointer.
    /// E.g: <code>SP</code>
    /// </summary>
    StackPointer = 0x1b,

    /// <summary>
    /// The program counter.
    /// E.g: <code>PC</code>
    /// </summary>
    ProgramCounter = 0x1c,

    /// <summary>
    /// The excess register.
    /// E.g: <code>EX</code>
    /// </summary>
    ExcessRegister = 0x1d,

    /// <summary>
    /// A pointer to a memory cell, where the address is defined by the next word.
    /// E.g: <code>[0x10]</code>
    /// </summary>
    NextWordPointer = 0x1e,

    /// <summary>
    /// A literal value.
    /// E.g: <code>0x10</code>
    /// </summary>
    NextWord = 0x1f,
}
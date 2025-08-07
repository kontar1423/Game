// <copyright file="OpcodeDecl.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Ship.Processor.Compiler.Decls;

/// <summary>
/// Declares an opcode.
/// </summary>
/// <param name="Name">The abbreviation, something line "NOP".</param>
/// <param name="Special">Whether its special (passed as the B argument, with OP being 0x0).</param>
/// <param name="ArgCount">The amount of arguments.</param>
/// <param name="Id">The opcode's ID.</param>
public record OpcodeDecl(string Name, bool Special, int ArgCount, int Id);
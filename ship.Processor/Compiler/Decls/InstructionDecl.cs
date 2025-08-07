// <copyright file="InstructionDecl.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Ship.Processor.Compiler.Decls;

/// <summary>
/// An instruction declaration.
/// </summary>
/// <param name="LineNumber">The line number.</param>
/// <param name="Decl">The opcode.</param>
/// <param name="ArgDecls">The arguments.</param>
public record InstructionDecl(int LineNumber, OpcodeDecl Decl, ArgumentDecl[] ArgDecls) : OperationDecl(LineNumber);
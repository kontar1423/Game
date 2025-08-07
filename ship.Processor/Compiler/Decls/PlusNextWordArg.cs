// <copyright file="PlusNextWordArg.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Ship.Processor.Compiler.Decls;

using Ship.Processor.Compiler;

/// <summary>
/// "[A] or [0x100] or [A + 0x100]".
/// </summary>
/// <param name="Value">The immediate value, null if not set.</param>
/// <param name="Label">The label value, null if not set.</param>
/// <param name="Reg">The register value, null if not set.</param>
public record PlusNextWordArg(ushort? Value, string? Label, Register? Reg);

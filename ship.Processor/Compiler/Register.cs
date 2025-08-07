// <copyright file="Register.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Ship.Processor.Compiler;

using System.Diagnostics.CodeAnalysis;

/// <summary>
/// MAKE SURE TO SUBSTRACT 1!!!!!!!.
/// </summary>
[SuppressMessage("StyleCop.CSharp.DocumentationRules", "SA1602:Enumeration items should be documented", Justification = "These enums define registers. That's it.")]
public enum Register : ushort
{
    A = 0x0,
    B = 0x1,
    C = 0x2,
    X = 0x3,
    Y = 0x4,
    Z = 0x5,
    I = 0x6,
    J = 0x7,
}

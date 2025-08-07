// <copyright file="ArgumentDecl.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Ship.Processor.Compiler.Decls;

/// <summary>
/// Defines an argument declaration.
/// </summary>
/// <param name="Type">The type.</param>
/// <param name="Register">The used register. Null if registers aren't used.</param>
/// <param name="ArgumentIndex">The index of the argument.</param>
/// <param name="ImmediateValue">The immediate value. Null if immediate values aren't used.</param>
/// <param name="LabelID">The label id. Null if labels aren't used.</param>
public record ArgumentDecl(ArgumentType Type, Register? Register, int ArgumentIndex, ushort? ImmediateValue, string? LabelID)
{
    /// <summary>
    /// Gets or sets the immediate value. <br/>
    /// Explicitly defined as a property so that it can be modified at final pass to try set value to label position.
    /// </summary>
    public ushort? ImmediateValue { get; set; } = ImmediateValue;
}
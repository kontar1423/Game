// <copyright file="ErrorDecl.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Ship.Processor.Compiler.Decls;

/// <summary>
/// An error declaration.
/// </summary>
/// <param name="Line">The line of the error.</param>
/// <param name="Message">The message of the error.</param>
public record ErrorDecl(int Line, string? Message)
{
    /// <inheritdoc/>
    public override string ToString()
    {
        return $"line {this.Line}: {this.Message}";
    }
}

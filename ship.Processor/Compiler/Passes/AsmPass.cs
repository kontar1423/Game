// <copyright file="AsmPass.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Ship.Processor.Compiler.Passes;

using Ship.Processor.Compiler.Decls;

/// <summary>
/// An assembler pass (aka AsmPass) is used to perform various operations on the final assembly.
/// <seealso cref="CollectLabelsPass"/>
/// <seealso cref="AssemblePass"/>
/// </summary>
public abstract class AsmPass(Assembler parent)
{
    /// <summary>
    /// Gets the pass' parent.
    /// </summary>
    protected Assembler Parent { get; } = parent;

    /// <summary>
    /// Performs operations.
    /// </summary>
    /// <param name="operations">The parsed operations.</param>
    internal abstract void Assemble(ref OperationDecl[] operations);
}
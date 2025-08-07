// <copyright file="CollectLabelsPass.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Ship.Processor.Compiler.Passes;

using Ship.Processor.Compiler.Decls;

/// <summary>
/// This assembly pass is responsible for collecting declarations that were marked as labels.
/// </summary>
public class CollectLabelsPass(Assembler parent) : AsmPass(parent)
{
    /// <inheritdoc/>
    internal override void Assemble(ref OperationDecl[] operations)
    {
        ushort programSize = 0;

        foreach (var operation in operations)
        {
            switch (operation)
            {
                case InstructionDecl decl when operation != null!:
                    programSize += CalculateInstructionSize(decl);
                    break;
                case LabelDecl label:
                    this.Parent.AddLabel(label.LabelName, new LabelDecl(label.LineNumber, label.LabelName, programSize));
                    if (this.Parent.ContainsLabel(label.LabelName))
                    {
                        this.Parent.Error(label.LineNumber, $"Duplicate label \"{label.LabelName}\". First seen at ???");
                    }

                    break;
            }
        }

        this.Parent.ProgramSize = programSize;
    }

    /// <summary>
    /// Calculates the size of the instruction.
    /// </summary>
    /// <param name="instruction">Processed instruction.</param>
    /// <returns>The amount of machine words used by the instruction.</returns>
    private static ushort CalculateInstructionSize(InstructionDecl instruction)
    {
        return (ushort)(1 + instruction.ArgDecls.Count(decl => decl.ImmediateValue != null || decl.LabelID != null));
    }
}
// <copyright file="AssemblePass.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Ship.Processor.Compiler.Passes;

using Ship.Processor.Compiler.Decls;

/// <inheritdoc />
public class AssemblePass(Assembler parent) : AsmPass(parent)
{
    /// <summary>
    /// The memory stream to which the program will be written to.
    /// </summary>
    private MemoryStream stream = null!;

    /// <summary>
    /// Sets the memory stream to be used.
    /// </summary>
    /// <param name="memoryStream">The stream.</param>
    public void SetMemoryStream(MemoryStream memoryStream)
    {
        this.stream = memoryStream;
    }

    /// <inheritdoc/>
    internal override void Assemble(ref OperationDecl[] instructions)
    {
        using BinaryWriter w = new(this.stream);

        foreach (var operationDecl in instructions)
        {
            if (operationDecl is not InstructionDecl instr)
            {
                continue;
            }

            // Process labels
            foreach (var decl in instr.ArgDecls)
            {
                if (decl.LabelID == null!)
                {
                    continue;
                }

                if (this.Parent.TryGetLabel(decl.LabelID, out var value))
                {
                    decl.ImmediateValue = value.Position;
                }
                else
                {
                    throw new ArgumentException($"Unknown label: \"{decl.LabelID}\"");
                }
            }

            ushort instruction = 0b00000_00000_000000;
            List<ushort?> extraWrites = [];

            if (instr.Decl.Special)
            {
                instruction |= (ushort)((instr.Decl.Id & 0b11111) << 6);
                instruction |= (ushort)(GenerateArgument(instr.ArgDecls[0]) << 11);
                if (instr.ArgDecls[0].ImmediateValue != null)
                {
                    extraWrites.Add(instr.ArgDecls[0].ImmediateValue);
                }
            }
            else
            {
                instruction |= (ushort)(instr.Decl.Id & 0b111111);
                instruction |= (ushort)(GenerateArgument(instr.ArgDecls[0]) << 6);
                if (instr.ArgDecls[0].ImmediateValue != null)
                {
                    extraWrites.Add(instr.ArgDecls[0].ImmediateValue);
                }

                instruction |= (ushort)(GenerateArgument(instr.ArgDecls[1]) << 11);
                if (instr.ArgDecls[1].ImmediateValue != null)
                {
                    extraWrites.Add(instr.ArgDecls[1].ImmediateValue);
                }

                extraWrites.Reverse();
            }

            w.Write(instruction);
            foreach (ushort? extraWord in extraWrites)
            {
                w.Write(extraWord!.Value);
            }

            w.Flush();
        }

        this.stream = null!;
    }

    private static ushort GenerateArgument(ArgumentDecl argDecl)
    {
        ushort argument = (ushort)argDecl.Type;
        if (argDecl.Type is ArgumentType.Register or ArgumentType.RegisterPointer
            or ArgumentType.RegisterNextWordPointer)
        {
            argument += (ushort)argDecl.Register!;
        }

        return (ushort)(argument & 0b11111);
    }
}
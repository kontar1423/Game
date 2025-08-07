// <copyright file="CodeEditor.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Ship.Scripts.Sharp;

using System;
using System.IO;
using Godot;
using Ship.Processor.Compiler;
using Ship.Processor.Compiler.Decls;

/// <summary>
/// temp class. move to <see cref="Ship.Scripts.Sharp.UI.Screens.AssemblerScreen"/>.
/// </summary>
public partial class CodeEditor : Button
{
    private Assembler assembler = null!;
    private CodeEdit codeEditor = null!;
    private RichTextLabel label = null!;
    private DCPURunner runner = null!;

    /// <inheritdoc/>
    public override void _Ready()
    {
        this.assembler = new Assembler();
        this.codeEditor = this.GetParent().GetNode<CodeEdit>("split/editor");
        this.label = this.GetParent().GetNode<RichTextLabel>("split/errors");
        this.runner = this.GetParent().GetNode<DCPURunner>("/root/Scene/Computer");
        this.Pressed += this.ButtonPressed;
    }

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
    }

    private new void ButtonPressed()
    {
        var lines = this.codeEditor.Text.Split(
            ["\r\n", "\r", "\n"],
            StringSplitOptions.None);

        if (this.assembler.Parse(lines))
        {
            this.label.Clear();
            foreach (ErrorDecl err in this.assembler.Errors)
            {
                this.label.AppendText($"[color=\"red\"][line {err.Line}][/color]: {err.Message}\n");
            }

            return;
        }

        this.label.AppendText($"[color=\"green\"]Compiled successfully![/color]\n");
        using MemoryStream stream = new();
        this.assembler.Assemble(stream);

        byte[] input = stream.ToArray();
        ushort[] output = new ushort[input.Length / 2]; // every ushort is 2 bytes

        Buffer.BlockCopy(input, 0, output, 0, input.Length);
        this.runner.LoadProgram(output);
    }
}
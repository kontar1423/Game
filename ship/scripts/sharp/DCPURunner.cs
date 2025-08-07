// <copyright file="DCPURunner.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Ship.Scripts.Sharp;

using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using Godot;
using ImGuiNET;
using Ship.Processor.VM;
using Ship.Scripts.Sharp.DCPU.Hardware;
using Screen = Ship.Scripts.Sharp.DCPU.Hardware.Screen;

/// <summary>
/// The CPU runner. Connects the VM to the game, basically. <br/>
/// <b>THIS CLASS NEEDS TO BE FULLY OVERHAULED. DO NOT MAKE ANY CHANGES TO IT YET. THEY WILL NOT BE PORTED.</b>
/// </summary>
public partial class DCPURunner : Node3D
{
    private const float ClockRate = 500;
    private readonly VMState cpu = new();
    private FileDialog dialog = null!;
    private bool running;
    private float cycleTime = 1000 / ClockRate;
    private float delay;
    private Thread runnerThread = null!;

    /// <inheritdoc/>
    public override void _Ready()
    {
        DCPU16.RegisterHardware(this.cpu, this.GetNode<Screen>("Screen/ScreenViewport/ScreenOutput"));
        DCPU16.RegisterHardware(this.cpu, this.GetNode<Keyboard>("Keyboard"));
        DCPU16.Reset(this.cpu);

        this.dialog = this.GetTree().Root.GetNode("Scene").GetNode("Character").GetNode("Camera3D").GetNode("CanvasLayer").GetNode<FileDialog>("FileDialog");
        this.dialog.CurrentDir = OS.GetSystemDir(OS.SystemDir.Documents);
        this.dialog.FileMode = FileDialog.FileModeEnum.OpenFile;
        this.dialog.AddFilter("*.bin", "DCPU 16 executable");
        this.dialog.FileSelected += this.HandleFilePicked;

        this.runnerThread = new Thread(this.RunCpu);
        this.runnerThread.Start();
    }

    /// <summary>
    /// Loads a program into memory.
    /// </summary>
    /// <param name="program">Program.</param>
    public void LoadProgram(ushort[] program)
    {
        this.cpu.Memory.Load(program);
    }

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        this.DrawDebugger();
    }

    private static void Udelay(long us)
    {
        var sw = Stopwatch.StartNew();
        var v = (us * Stopwatch.Frequency) / 1000000;
        while (sw.ElapsedTicks < v)
        {
        }
    }

    [SuppressMessage("ReSharper", "FunctionNeverReturns", Justification = "Used to run the CPU stuff. Bad, but will do for now.")]
    private void RunCpu()
    {
        while (true)
        {
            if (this.running)
            {
                Udelay(DCPU16.Step(this.cpu) * 10);
            }
        }
    }

    private void HandleFilePicked(string path)
    {
        FileAccess access = FileAccess.Open(path, FileAccess.ModeFlags.Read);

        if (access.GetLength() > 0x10000)
        {
            // this.cpu.Logs.Add("That file is too big 🗿");
            access.Close();
            return;
        }

        for (int i = 0; i < (int)access.GetLength() / 2; i++)
        {
            this.cpu.Memory[i] = access.Get16();
        }

        access.Close();

        // this.cpu.Logs.Add("Loaded file to memory");
    }

    private void DrawDebugger()
    {
        ImGui.Begin("DCPU");
        if (ImGui.Button(this.running ? "Stop" : "Start"))
        {
            this.running = !this.running;
        }

        ImGui.SameLine();
        if (ImGui.Button("Step"))
        {
            DCPU16.Step(this.cpu);
        }

        ImGui.SameLine();
        if (ImGui.Button("Reset"))
        {
            DCPU16.Reset(this.cpu);
        }

        ImGui.SameLine();
        if (ImGui.Button("Load"))
        {
            this.dialog.PopupCentered();
        }

        ImGui.SameLine();
        ImGui.Text("Cycles: " + this.cpu.TotalCycles);

        ImGui.Text("PC: 0x" + this.cpu.PC.ToString("x4"));
        ImGui.SameLine();
        ImGui.Text("SP: 0x" + this.cpu.SP.ToString("x4"));
        ImGui.SameLine();
        ImGui.Text("EX: 0x" + this.cpu.EX.ToString("x4"));
        ImGui.SameLine();
        ImGui.Text("IA: 0x" + this.cpu.IA.ToString("x4"));
        ImGui.Separator();
        Regs[] regs = Enum.GetValues<Regs>();
        for (int i = 0; i < 8; i++)
        {
            ImGui.Text(regs[i] + ": 0x" + this.cpu.Registers[i].ToString("x4"));
            if ((i + 1) % 3 != 0)
            {
                ImGui.SameLine();
            }
        }

        ImGui.NewLine();
        ImGui.Text("OP: " + this.cpu.CurrentOp.Opcode.ToString("x2") + " (" + this.cpu.CurrentOp.Mnemonic + ");");
        ImGui.SameLine();
        ImGui.Text("B: " + DCPU16.PedanticVariable(this.cpu, this.cpu.CurrentOp.B, false));
        ImGui.SameLine();
        ImGui.Text("A: " + DCPU16.PedanticVariable(this.cpu, this.cpu.CurrentOp.A, true));

        ImGui.NewLine();
        /*ImGui.BeginChild("##log", new System.Numerics.Vector2(0.0f, 0.0f), ImGuiChildFlags.Border, ImGuiWindowFlags.AlwaysVerticalScrollbar | ImGuiWindowFlags.AlwaysHorizontalScrollbar);
    List<string> logs = cpu.logs;

    for (int i = 0; i < logs.Count; i++) {
        if (i == logs.Count - 1) {
            ImGui.PushStyleColor(ImGuiCol.Text, new System.Numerics.Vector4(128, 128, 0, 255));
        }
        ImGui.Text(logs[i]);
        if (i == logs.Count - 1) {
            ImGui.PopStyleColor();
        }
    }

    ImGui.EndChild();*/
        ImGui.End();
    }
}
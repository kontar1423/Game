// <copyright file="Keyboard.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Ship.Scripts.Sharp.DCPU.Hardware;

using System;
using System.Collections.Generic;
using Godot;
using Ship.Processor.VM;

/// <summary>
/// Defines the keyboard hardware.
/// </summary>
public partial class Keyboard : Node3D, IHardware
{
    private readonly bool[] pressed = new bool[0x92];
    private readonly Queue<ushort> buffer = new();

    private VMState cpu = null!; // this is used to queue interrupts
    private ushort interruptMessage;
    private bool inputActive;

    /// <inheritdoc/>
    public void Init(VMState state)
    {
        this.cpu = state;
    }

    /// <inheritdoc/>
    public override void _Input(InputEvent @event)
    {
        if (@event is InputEventKey inputEvent)
        {
            if (inputEvent is { Keycode: Key.KpEnter, Pressed: true })
            {
                this.inputActive = !this.inputActive;
                this.GetViewport().SetInputAsHandled();
                return;
            }

            if (this.inputActive)
            {
                var key = inputEvent.Keycode switch
                {
                    Key.Backspace => 0x10,
                    Key.Enter => 0x11,
                    Key.Insert => 0x12,
                    Key.Delete => 0x13,
                    Key.Up => 0x80,
                    Key.Down => 0x81,
                    Key.Left => 0x82,
                    Key.Right => 0x83,
                    Key.Shift => 0x90,
                    Key.Ctrl => 0x91,
                    _ => inputEvent.Unicode & 0xFF, // janky godot C# glue, had to do this so keycodes work
                };

                key = Math.Clamp(key, 0x0, 0x91);

                if (inputEvent.Pressed)
                {
                    this.Push((ushort)key);
                }

                this.pressed[key] = inputEvent.Pressed;
                this.Trigger();
            }
        }

        if (this.inputActive)
        {
            this.GetViewport().SetInputAsHandled();
        }
    }

    /// <inheritdoc/>
    public override void _Ready()
    {
        this.GetWindow().SetImeActive(true);
    }

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
    }

    /// <inheritdoc/>
    public HardwareQuery GetHardwareInfo()
    {
        return new HardwareQuery(0x30cf7406, 0x904b3115, 1);
    }

    /// <inheritdoc/>
    public ushort Interrupt(VMState state)
    {
        switch (state.Registers[(int)Regs.A])
        {
            case 0x0:
            {
                this.buffer.Clear();
            }

            break;
            case 0x1:
            {
                ushort key = 0;

                if (this.buffer.Count > 0)
                {
                    key = this.buffer.Dequeue();
                }

                state.Registers[(int)Regs.C] = key;
            }

            break;
            case 0x2:
            {
                var press = false;

                if (state.Registers[(int)Regs.B] < 0x91)
                {
                    press = this.pressed[state.Registers[(int)Regs.B]];
                }

                state.Registers[(int)Regs.C] = (ushort)(press ? 1 : 0);
            }

            break;
            case 0x3:
            {
                this.interruptMessage = state.Registers[(int)Regs.B];
            }

            break;
        }

        return 0x0;
    }

    /// <inheritdoc/>
    public void Reset()
    {
        this.interruptMessage = 0;
        this.buffer.Clear();
    }

    private void Push(ushort keycode)
    {
        this.buffer.Enqueue(keycode);
        if (this.buffer.Count > 8)
        {
            this.buffer.Dequeue();
        }

        this.Trigger();
    }

    private void Trigger()
    {
        if (this.interruptMessage == 0)
        {
            return;
        }

        DCPU16.QueueInterrupt(
            this.cpu,
            state =>
        {
            state.Registers[(int)Regs.A] = this.interruptMessage;
        });
    }
}
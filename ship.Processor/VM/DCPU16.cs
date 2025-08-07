// <copyright file="DCPU16.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Ship.Processor.VM;

using Microsoft.Extensions.Logging;

/// <summary>
/// <i>Quick note: <b>[next word]</b> means you get the address from the next word (I have spent too much time pondering this at 3 AM) </i>
/// </summary>
public static class DCPU16
{
    private static readonly ILogger Logger;

    static DCPU16()
    {
        using var factory = LoggerFactory.Create(builder => builder.AddConsole());
        Logger = factory.CreateLogger("DCPU-VM");
    }

    /// <summary>
    /// Check your variable for pedant-ism ig.
    /// </summary>
    /// <param name="cpu">CPU state.</param>
    /// <param name="code">The RAW value.</param>
    /// <param name="isA">Whether the value is A.</param>
    /// <returns>A pedantic description of an instruction value.</returns>
    public static string PedanticVariable(VMState cpu, ushort code, bool isA)
    {
        Regs[] regs = Enum.GetValues<Regs>();
        string final;

        switch (code)
        {
            case < 0x8: // register
                final = $"{regs[code]}";
                break;
            case < 0x10: // [register]
                final = $"[{regs[code - 0x8]}]";
                break;
            case < 0x18:
            {
                // [register + next word]
                var nextWord = cpu.Memory[cpu.PC];

                final = $"[0x{nextWord:x2} + {cpu.Registers[code - 0x10]}]";
                break;
            }

            case 0x18:
                // stack PUSH / POP
                final = isA ? "POP" : "PUSH";
                break;
            case 0x19: // PEEK (view data at stack pointer)
                final = "[SP]";
                break;
            case 0x1a:
            {
                // PICK n
                var nextWord = cpu.Memory[cpu.PC - 1];

                final = $"[0x{nextWord:x2} + {cpu.SP}]";
                break;
            }

            case 0x1b: // SP
                final = "SP";
                break;
            case 0x1c: // PC
                final = "PC";
                break;
            case 0x1d: // EX
                final = "EX";
                break;
            case 0x1e:
            {
                // [next word]
                var nextWord = cpu.Memory[cpu.PC - 1];

                final = $"[0x{nextWord:x2}]";
                break;
            }

            case 0x1f:
            {
                // next word (literal)
                var nextWord = cpu.Memory[cpu.PC - 1];

                final = $"0x{nextWord:x2}";
                break;
            }

            case 0xFF: // 6 bytes can hold 0x3F at most, this should tell the debugger that the value isn't used
                final = "N/A";
                break;
            default:
                final = $"0x{code - 0x21:x2}";
                break;
        }

        return final;
    }

    /// <summary>
    /// Resets the processor to its default state.
    /// </summary>
    /// <param name="cpu">CPU state.</param>
    public static void Reset(VMState cpu)
    {
        cpu.Hardware.ForEach(hw => hw.Reset());
        Array.Clear(cpu.Registers, 0, 8);
        cpu.Memory.Reset();
        cpu.TotalCycles = 0;
        cpu.CurrentOp = new InstructionInfo();
        cpu.QueueInterrupts = false;
        cpu.Fried = false;

        cpu.PC = 0;
        cpu.SP = 0;
        cpu.IA = 0;
        cpu.EX = 0;
    }

    /// <summary>
    /// Registers a hardware component into the processor.
    /// </summary>
    /// <param name="cpu">CPU state.</param>
    /// <param name="hw">Attached hardware.</param>
    public static void RegisterHardware(VMState cpu, IHardware hw)
    {
        hw.Init(cpu);
        cpu.Hardware.Add(hw);
    }

    /// <summary>
    /// Queues an interrupt to be handled by the processor at a later date.
    /// </summary>
    /// <param name="cpu">CPU state.</param>
    /// <param name="func">What the interrupt should perform.</param>
    public static void QueueInterrupt(VMState cpu, Action<VMState> func)
    {
        cpu.InterruptQueue.Enqueue(func);

        if (cpu.InterruptQueue.Count > 256)
        {
            cpu.Fried = true;
        }
    }

    /// <summary>
    /// Steps the processor by one instruction.
    /// </summary>
    /// <param name="cpu">CPU state.</param>
    /// <returns>The amount of cycles consumed while performing the instruction.</returns>
    public static uint Step(VMState cpu)
    {
        if (!cpu.QueueInterrupts)
        {
            TriggerQueuedInterrupt(cpu);
        }

        cpu.Hardware.ForEach(hw => hw.Tick(cpu));

        var current = cpu.Memory[cpu.PC];
        var op = (ushort)(current & 0x3f);
        var aa = (ushort)((current >> 11) & 0x1f);
        var bb = (ushort)((current >> 6) & 0x1f);
        cpu.PC = (ushort)(cpu.PC + 1);

        cpu.Cycles = (uint)(cpu.Fried ? 10 : 0);

        if (op != 0x00)
        { // Basic opcode
            var av = GetValue(cpu, true, aa);
            var bv = GetValue(cpu, false, bb);
            var v = 0; // this is done so the excess register (EX) gets anything, shut up

            switch (op)
            {
                // The holy set
                case 0x01:
                {
                    v = av;
                    cpu.Cycles++;
#if DEBUG
                    SetInstructionInfo(cpu, "SET", op, bb, aa);

                    // AddLogEntry(cpu, ("SET 0x", bb.ToString("x4"), " 0x" , v.ToString("x4"));
#endif
                }

                break;

                // Math ops
                case 0x02:
                {
                    v = av + bv;
                    cpu.EX = (ushort)(v >> 16);
                    cpu.Cycles += 2;
#if DEBUG
                    SetInstructionInfo(cpu, "ADD", op, bb, aa);

                    // AddLogEntry(cpu, ("ADD 0x", bv.ToString("x2"), " 0x", av.ToString("x2"));
#endif
                }

                break;
                case 0x03:
                {
                    v = -av + bv;
                    cpu.EX = (ushort)(v >> 16);
                    cpu.Cycles += 2;
#if DEBUG
                    SetInstructionInfo(cpu, "SUB", op, bb, aa);

                    // AddLogEntry(cpu, ("SUB 0x", bv.ToString("x2"), " 0x", av.ToString("x2"));
#endif
                }

                break;
                case 0x04:
                {
                    v = av * bv;
                    cpu.EX = (ushort)(v >> 16);
                    cpu.Cycles += 2;
#if DEBUG
                    SetInstructionInfo(cpu, "MUL", op, bb, aa);

                    // AddLogEntry(cpu, ("MUL 0x", bv.ToString("x2"), " 0x", av.ToString("x2"));
#endif
                }

                break;
                case 0x05:
                {
                    v = ExtendSign(av) * ExtendSign(bv);
                    cpu.EX = (ushort)(v >> 16);
                    cpu.Cycles += 2;

#if DEBUG
                    SetInstructionInfo(cpu, "MLI", op, bb, aa);

                    // AddLogEntry(cpu, ("MLI 0x", bv.ToString("x2"), " 0x", av.ToString("x2"));
#endif
                }

                break;
                case 0x06:
                {
                    if (av == 0)
                    {
                        cpu.EX = 0;
                        v = 0;
                    }
                    else
                    {
                        v = bv / av;
                        cpu.EX = (ushort)(v * 0x10000);
                    }

                    cpu.Cycles += 3;
#if DEBUG
                    SetInstructionInfo(cpu, "DIV", op, bb, aa);

                    // AddLogEntry(cpu, ("DIV 0x", bv.ToString("x2"), " 0x", av.ToString("x2"));
#endif
                }

                break;
                case 0x07:
                {
                    av = ExtendSign(av);
                    bv = ExtendSign(bv);
                    if (av == 0)
                    {
                        cpu.EX = 0;
                        v = 0;
                    }
                    else
                    {
                        v = bv / av;
                        cpu.EX = (ushort)(v * 0x10000);
                    }

                    cpu.Cycles += 3;
#if DEBUG
                    SetInstructionInfo(cpu, "DVI", op, bb, aa);
#endif
                }

                break;
                case 0x08:
                {
                    v = av == 0 ? 0 : bv % av;
                    cpu.Cycles += 3;
#if DEBUG
                    SetInstructionInfo(cpu, "MOD", op, bb, aa);
#endif
                }

                break;
                case 0x09:
                {
                    av = ExtendSign(av);
                    bv = ExtendSign(bv);
                    v = av == 0 ? 0 : bv % av;
                    cpu.Cycles += 3;
#if DEBUG
                    SetInstructionInfo(cpu, "MDI", op, bb, aa);
#endif
                }

                break;

                // Bitwise ops
                case 0x0a:
                {
                    v = av & bv;
                    cpu.Cycles += 1;
#if DEBUG
                    SetInstructionInfo(cpu, "AND", op, bb, aa);
#endif
                }

                break;
                case 0x0b:
                {
                    v = av | bv;
                    cpu.Cycles += 1;
#if DEBUG
                    SetInstructionInfo(cpu, "BOR", op, bb, aa);
#endif
                }

                break;
                case 0x0c:
                {
                    v = av ^ bv;
                    cpu.Cycles += 1;
#if DEBUG
                    SetInstructionInfo(cpu, "XOR", op, bb, aa);
#endif
                }

                break;
                case 0x0d:
                {
                    cpu.EX = (ushort)((bv << 16) >>> av);
                    v = bv >>> av;
                    cpu.Cycles += 2;
#if DEBUG
                    SetInstructionInfo(cpu, "SHR", op, bb, aa);

                    // AddLogEntry(cpu, ("SHR 0x", bv.ToString("x2"), " 0x", av.ToString("x2"));
#endif
                }

                break;
                case 0x0e:
                {
                    bv = ExtendSign(bv);
                    cpu.EX = (ushort)((bv << 16) >> av);
                    v = bv >> av;
                    cpu.Cycles += 2;
#if DEBUG
                    SetInstructionInfo(cpu, "ASR", op, bb, aa);

                    // AddLogEntry(cpu, ("ASR 0x", bv.ToString("x2"), " 0x", av.ToString("x2"));
#endif
                }

                break;
                case 0x0f:
                {
                    cpu.EX = (ushort)((bv << av) >> 16);
                    v = bv << av;
                    cpu.Cycles += 2;
#if DEBUG
                    SetInstructionInfo(cpu, "SHL", op, bb, aa);

                    // AddLogEntry(cpu, ("SHL 0x", bv.ToString("x2"), " 0x", av.ToString("x2"));
#endif
                }

                break;

                // Branch operations
                case 0x10:
                {
#if DEBUG
                    SetInstructionInfo(cpu, "IFB", op, bb, aa);
#endif
                    if ((bv & av) == 0)
                    {
                        return cpu.Cycles + 2 + Skip(cpu);
                    }

                    return cpu.Cycles + 2;
                }

                case 0x11:
                {
#if DEBUG
                    SetInstructionInfo(cpu, "IFC", op, bb, aa);
#endif
                    if ((bv & av) != 0)
                    {
                        return cpu.Cycles + 2 + Skip(cpu);
                    }

                    return cpu.Cycles + 2;
                }

                case 0x12:
                {
#if DEBUG
                    SetInstructionInfo(cpu, "IFE", op, bb, aa);
#endif
                    if (bv != av)
                    {
                        return cpu.Cycles + 2 + Skip(cpu);
                    }

                    return cpu.Cycles + 2;
                }

                case 0x13:
                {
#if DEBUG
                    SetInstructionInfo(cpu, "IFN", op, bb, aa);
#endif
                    if (bv == av)
                    {
                        return cpu.Cycles + 2 + Skip(cpu);
                    }

                    return cpu.Cycles + 2;
                }

                case 0x14:
                {
#if DEBUG
                    SetInstructionInfo(cpu, "IFG", op, bb, aa);
#endif
                    if (bv <= av)
                    {
                        return cpu.Cycles + 2 + Skip(cpu);
                    }

                    return cpu.Cycles + 2;
                }

                case 0x15:
                {
#if DEBUG
                    SetInstructionInfo(cpu, "IFA", op, bb, aa);
#endif
                    av = ExtendSign(av);
                    bv = ExtendSign(bv);

                    if (bv <= av)
                    {
                        return cpu.Cycles + 2 + Skip(cpu);
                    }

                    return cpu.Cycles + 2;
                }

                case 0x16:
                {
#if DEBUG
                    SetInstructionInfo(cpu, "IFL", op, bb, aa);
#endif

                    if (bv >= av)
                    {
                        return cpu.Cycles + 2 + Skip(cpu);
                    }

                    return cpu.Cycles + 2;
                }

                case 0x17:
                {
#if DEBUG
                    SetInstructionInfo(cpu, "IFU", op, bb, aa);
#endif
                    av = ExtendSign(av);
                    bv = ExtendSign(bv);

                    if (bv >= av)
                    {
                        return cpu.Cycles + 2 + Skip(cpu);
                    }

                    return cpu.Cycles + 2;
                }

                // MISC
                case 0x1a:
                {
#if DEBUG
                    SetInstructionInfo(cpu, "ADX", op, bb, aa);
#endif
                    v = av + bv + cpu.EX;
                    cpu.EX = (ushort)(v >> 16);
                    cpu.Cycles += 3;
                }

                break;
                case 0x1b:
                {
#if DEBUG
                    SetInstructionInfo(cpu, "SBX", op, bb, aa);
#endif
                    v = -av + bv + cpu.EX;
                    cpu.EX = (ushort)(v >> 16);
                    cpu.Cycles += 3;
                }

                break;
                case 0x1e:
                {
#if DEBUG
                    SetInstructionInfo(cpu, "STI", op, bb, aa);
#endif
                    v = av;

                    cpu.Cycles += 2;
                }

                break;
                case 0x1f:
                {
#if DEBUG
                    SetInstructionInfo(cpu, "STD", op, bb, aa);
#endif
                    v = av;

                    cpu.Cycles += 2;
                }

                break;

                default:
                {
                    SetInstructionInfo(cpu, "???", op, bb, aa);
                    Logger.LogWarning("Unknown instruction (OP 0x{op}", op.ToString("x2"));
                }

                break;
            }

            cpu.TotalCycles += cpu.Cycles;

            SetValue(cpu, bb, (ushort)v);

            switch (op)
            {
                case 0x1e:
                {
                    cpu.Registers[(int)Regs.I] = (ushort)(cpu.Registers[(int)Regs.I] + 1);
                    cpu.Registers[(int)Regs.J] = (ushort)(cpu.Registers[(int)Regs.J] + 1);
                }

                break;
                case 0x1f:
                {
                    cpu.Registers[(int)Regs.I] = (ushort)(cpu.Registers[(int)Regs.I] - 1);
                    cpu.Registers[(int)Regs.J] = (ushort)(cpu.Registers[(int)Regs.J] - 1);
                }

                break;
            }

            return cpu.Cycles;
        }

        // Special opcodes
        switch (bb)
        {
            case 0x00:
            {
#if DEBUG
                SetInstructionInfo(cpu, "NOP", 0x00, 0xFF, 0xFF);
#endif
                return 0;
            }

            case 0x01:
            {
                var av = GetValue(cpu, true, aa);
                cpu.SP--;
                cpu.Memory[cpu.SP] = cpu.PC;
                cpu.PC = av;

#if DEBUG
                SetInstructionInfo(cpu, "JSR", 0x00, 0xFF, av);
#endif

                return cpu.Cycles + 3;
            }

            case 0x08:
            {
                var av = GetValue(cpu, true, aa);

                QueueInterrupt(
                    cpu,
                    proc =>
                    {
                        proc.Registers[0x0] = av;
                    });

#if DEBUG
                SetInstructionInfo(cpu, "INT", 0x00, 0xFF, av);
#endif
                return cpu.Cycles + 4;
            }

            case 0x09:
            {
                GetValue(cpu, true, aa);
                SetValue(cpu, aa, cpu.IA);

#if DEBUG
                SetInstructionInfo(cpu, "IAG", 0x09, 0xFF, aa);
#endif
                return cpu.Cycles + 1;
            }

            case 0x0a:
            {
                cpu.IA = GetValue(cpu, true, aa);

#if DEBUG
                SetInstructionInfo(cpu, "IAS", 0x0a, 0xFF, aa);
#endif
                return cpu.Cycles + 1;
            }

            case 0x0b:
            {
                cpu.QueueInterrupts = false;
                cpu.Registers[0x00] = cpu.Memory[cpu.SP];
                cpu.SP++;
                cpu.PC = cpu.Memory[cpu.SP];
                cpu.SP++;
#if DEBUG
                SetInstructionInfo(cpu, "RFI", 0x0b, 0xFF, 0xFF);
#endif
                return cpu.Cycles + 3;
            }

            case 0x0c:
            {
                cpu.QueueInterrupts = GetValue(cpu, true, aa) != 0;
#if DEBUG
                SetInstructionInfo(cpu, "IAQ", 0x0c, 0xFF, aa);
#endif
                return cpu.Cycles + 2;
            }

            case 0x10:
            {
                GetValue(cpu, true, aa);
                SetValue(cpu, aa, (ushort)cpu.Hardware.Count);
#if DEBUG
                SetInstructionInfo(cpu, "HWN", 0x10, 0xFF, aa);
#endif
                return cpu.Cycles + 2;
            }

            case 0x11:
            {
                var hw = cpu.Hardware[GetValue(cpu, true, aa)];
                var info = hw.GetHardwareInfo();

                cpu.Registers[0x0] = (ushort)(info.Id & 0xffff);
                cpu.Registers[0x1] = (ushort)((info.Id >> 16) & 0xffff);
                cpu.Registers[0x2] = info.Version;
                cpu.Registers[0x3] = (ushort)(info.Manufacturer & 0xffff);
                cpu.Registers[0x4] = (ushort)((info.Manufacturer >> 16) & 0xffff);

#if DEBUG
                SetInstructionInfo(cpu, "HWQ", 0x11, 0x00, aa);
#endif

                return cpu.Cycles + 4;
            }

            case 0x12:
            {
#if DEBUG
                SetInstructionInfo(cpu, "HWI", 0x12, 0x00, aa);
#endif
                var av = GetValue(cpu, true, aa);

                if (av < cpu.Hardware.Count)
                {
                    return cpu.Cycles + cpu.Hardware[av].Interrupt(cpu);
                }

                return cpu.Cycles + 4;
            }

            default:
            {
                return 0;
            }
        }
    }

    /// <summary>
    /// The GetValue.
    /// </summary>
    /// <param name="cpu">The CPU state.</param>
    /// <param name="isA">The is_a<see cref="bool"/>.</param>
    /// <param name="code">The code<see cref="ushort"/>.</param>
    /// <param name="noChange">The no_change<see cref="bool"/>.</param>
    /// <returns>The <see cref="ushort"/>.</returns>
    private static ushort GetValue(VMState cpu, bool isA, ushort code, bool noChange = false)
    {
        switch (code)
        {
            case < 0x8: // register
                return cpu.Registers[code];
            case < 0x10: // [register]
                return cpu.Memory[cpu.Registers[code - 0x8]];
            case < 0x18:
            {
                // [register + next word]
                var nextWord = cpu.Memory[cpu.PC];
                cpu.PC = (ushort)(cpu.PC + 1);
                cpu.Cycles++;
                return cpu.Memory[nextWord + cpu.Registers[code - 0x10]];
            }

            // stack PUSH / POP
            case 0x18 when isA:
            {
                var v = cpu.Memory[cpu.SP];
                if (!noChange)
                {
                    cpu.SP = (ushort)(cpu.SP + 1);
                }

                return v;
            }

            case 0x18:
            {
                var v = cpu.Memory[cpu.SP - 1];
                if (!noChange)
                {
                    cpu.SP = (ushort)(cpu.SP - 1);
                }

                return v;
            }

            case 0x19: // PEEK (view data at stack pointer)
                return cpu.Memory[cpu.SP];
            case 0x1a:
            {
                // PICK n
                var nextWord = cpu.Memory[cpu.PC];
                cpu.PC = (ushort)(cpu.PC + 1);
                cpu.Cycles++;
                return cpu.Memory[nextWord + cpu.SP];
            }

            case 0x1b: // SP
                return cpu.SP;
            case 0x1c: // PC
                return cpu.PC;
            case 0x1d: // EX
                return cpu.EX;
            case 0x1e:
            {
                // [next word]
                var nextWord = cpu.Memory[cpu.PC];
                cpu.Cycles++;
                cpu.PC = (ushort)(cpu.PC + 1);
                return cpu.Memory[nextWord];
            }

            case 0x1f:
            {
                // next word (literal)
                var nextWord = cpu.Memory[cpu.PC];
                cpu.Cycles++;
                cpu.PC = (ushort)(cpu.PC + 1);
                return nextWord;
            }

            default:
                throw new ArgumentException($"{code} is somehow more then 63");
        }
    }

    /// <summary>
    /// The SetValue.
    /// </summary>
    /// <param name="cpu">CPU state.</param>
    /// <param name="code">The code<see cref="ushort"/>.</param>
    /// <param name="value">The value<see cref="ushort"/>.</param>
    private static void SetValue(VMState cpu, ushort code, ushort value)
    {
        switch (code)
        {
            case < 0x8: // register
                cpu.Registers[code] = value;
#if DEBUG
                Logger.LogDebug("{Register} = 0x{Value}", Enum.GetValues<Regs>()[code].ToString(), value.ToString("x2"));
#endif
                break;
            case < 0x10: // [register]
#if DEBUG
                Logger.LogDebug("[{Register}] = 0x{Value} ([register])", Enum.GetValues<Regs>()[code - 0x8].ToString(), value.ToString("x2"));
#endif
                cpu.Hardware.ForEach(hw => hw.MemorySet(cpu.Registers[code - 0x8], value, cpu));
                cpu.Memory[cpu.Registers[code - 0x8]] = value;
                break;
            case < 0x18:
            {
                // [register + next word]
                var nextWord = cpu.Memory[cpu.PC - 1];
#if DEBUG
                Logger.LogDebug("[{RegNextWord}] = 0x{value}", (nextWord + cpu.Registers[code - 0x10]).ToString("x4"), value.ToString("x2"));
#endif
                cpu.Hardware.ForEach(hw => hw.MemorySet((ushort)(nextWord + cpu.Registers[code - 0x10]), value, cpu));
                cpu.Memory[nextWord + cpu.Registers[code - 0x10]] = value;
                break;
            }

            case 0x18: // stack PUSH (POP can't be set)
#if DEBUG
                Logger.LogDebug("PUSH 0x{Value}", value.ToString("x2"));
#endif
                cpu.Hardware.ForEach(hw => hw.MemorySet(cpu.SP, value, cpu));
                cpu.Memory[cpu.SP] = value;
                break;
            case 0x19: // PEEK (view data at stack pointer)
#if DEBUG
                Logger.LogDebug("PEEK 0x{Value}", value.ToString("x2"));
#endif
                cpu.Hardware.ForEach(hw => hw.MemorySet(cpu.SP, value, cpu));
                cpu.Memory[cpu.SP] = value;
                break;
            case 0x1a:
            {
                // PICK n
                var nextWord = cpu.Memory[cpu.PC - 1];
#if DEBUG
                Logger.LogDebug("0x{4x:Addr} = 0x{2x:Value} (PICK)", nextWord + cpu.SP, value);
#endif
                cpu.Hardware.ForEach(hw => hw.MemorySet((ushort)(nextWord + cpu.SP), value, cpu));
                cpu.Memory[nextWord + cpu.SP] = value;
                break;
            }

            case 0x1b: // SP
#if DEBUG
                Logger.LogDebug("SP = 0x{2x:Value}", value);
#endif
                cpu.SP = value;
                break;
            case 0x1c: // PC
#if DEBUG
                Logger.LogDebug("PC = 0x{2x:Value}", value);
#endif
                cpu.PC = value;
                break;
            case 0x1d: // EX
                cpu.EX = value;
                break;
            case 0x1e:
            {
                // [next word]
                var nextWord = cpu.Memory[cpu.PC - 1];
#if DEBUG
                Logger.LogDebug("[0x{4x:Addr}] = 0x{2x:Value} ([next word])", nextWord, value);
#endif
                cpu.Hardware.ForEach(
                    hw =>
                        hw.MemorySet(nextWord, value, cpu)); // the only time this method is used luh mao
                cpu.Memory[nextWord] = value;
                break;
            }
        }
    }

    /// <summary>
    /// The extendSign.
    /// </summary>
    /// <param name="word">The word<see cref="ushort"/>.</param>
    /// <returns>The <see cref="ushort"/>.</returns>
    private static ushort ExtendSign(ushort word)
    {
        if ((word & 0x8000) == 1)
        {
            return (ushort)(word | 0xffff0000);
        }

        return word;
    }

    /// <summary>
    /// The setInstructionInfo.
    /// </summary>
    /// <param name="cpu">CPU state.</param>
    /// <param name="mnemonic">The mnemonic<see cref="string"/>.</param>
    /// <param name="op">The op<see cref="ushort"/>.</param>
    /// <param name="b">The b<see cref="ushort"/>.</param>
    /// <param name="a">The a<see cref="ushort"/>.</param>
    private static void SetInstructionInfo(VMState cpu, string mnemonic, ushort op, ushort b, ushort a)
    {
        cpu.CurrentOp = new InstructionInfo(op, mnemonic, a, b);
    }

    /// <summary>
    /// The triggerQueuedInterrupt.
    /// </summary>
    private static void TriggerQueuedInterrupt(VMState cpu)
    {
        if (cpu.InterruptQueue.Count == 0)
        {
            return;
        }

        Action<VMState> interrupt = cpu.InterruptQueue.Dequeue();

        if (cpu.IA == 0x0000)
        {
            return;
        }

        cpu.QueueInterrupts = true;
        cpu.SP--;
        cpu.Memory[cpu.SP] = cpu.PC;
        cpu.SP--;
        cpu.Memory[cpu.SP] = cpu.Registers[0x0];
        cpu.PC = cpu.IA;
        interrupt(cpu);
    }

    private static ushort Skip(VMState cpu)
    {
        ushort op;
        ushort skipped = 0;
        var cycles = cpu.Cycles;

        do
        {
            var current = cpu.Memory[cpu.PC];
            op = (ushort)(current & 0x1f);

            var aa = (ushort)((current >> 10) & 0x1f);
            var bb = (ushort)((current >> 5) & 0x1f);

            cpu.PC++;

            GetValue(cpu, false, bb, true);
            GetValue(cpu, true, aa, true);
            skipped++;
        }
        while (op is >= 0x10 and <= 0x17);

        cpu.Cycles = cycles;
        return skipped;
    }
}

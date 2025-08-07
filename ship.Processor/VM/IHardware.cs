// <copyright file="IHardware.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Ship.Processor.VM;

/// <summary>
/// This interface defines how a device would interact with the VM, and by extension, with the processor.
/// </summary>
public interface IHardware
{
    /// <summary>
    /// Runs when the device is first connected.
    /// </summary>
    /// <param name="state">CPU pointer.</param>
    void Init(VMState state)
    {
    }

    /// <summary>
    /// Returns the hardware information.
    /// </summary>
    /// <returns>The hardware information.</returns>
    HardwareQuery GetHardwareInfo();

    /// <summary>
    /// Called when an instruction triggers a hardware interrupt.
    /// </summary>
    /// <param name="state">CPU Pointer.</param>
    /// <returns>The amount of consumed cycles for the operation.</returns>
    ushort Interrupt(VMState state);

    /// <summary>
    /// Runs each time before the processor processes an instruction (pun intended).
    /// </summary>
    /// <param name="cpu">CPU Pointer.</param>
    void Tick(VMState cpu)
    {
    }

    /// <summary>
    /// Should run on processor power-off or something.
    /// </summary>
    void Cleanup()
    {
    }

    /// <summary>
    /// Called <b>RIGHT BEFORE</b> something is written to memory.
    /// </summary>
    /// <param name="addr">The address to which the value was written.</param>
    /// <param name="val">Value which written to the address.</param>
    /// <param name="cpu">CPU Pointer.</param>
    void MemorySet(ushort addr, ushort val, VMState cpu)
    {
    }

    /// <summary>
    /// Called when the processor's state is reset.
    /// </summary>
    void Reset();
}

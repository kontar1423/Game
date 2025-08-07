// <copyright file="Memory.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Ship.Processor.VM;

/// <summary>
/// This class is used to store the memory cells used by the processor.
/// </summary>
public class Memory
{
    private const int MemSize = 0x10000;

    private readonly ushort[] memory = new ushort[MemSize];

    /// <summary>
    /// Accesses a memory cell.
    /// </summary>
    /// <param name="i">The memory cell index.</param>
    public ushort this[int i]
    {
        get
        {
            ushort cellIndex;

            if (i < 0)
            {
                cellIndex = (ushort)(MemSize + i);
            }
            else
            {
                cellIndex = (ushort)i;
            }

            return this.memory[cellIndex];
        }
        set => this.memory[(ushort)i] = value;
    }

    /// <summary>
    /// Resets all cells to zero.
    /// </summary>
    public void Reset()
    {
        Array.Clear(this.memory, 0, MemSize);
    }

    /// <summary>
    /// Loads data into the memory.
    /// </summary>
    /// <param name="array">The data.</param>
    public void Load(ushort[] array)
    {
        array.CopyTo(this.memory, 0);
    }
}
// <copyright file="HardwareQuery.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Ship.Processor.VM;

/// <summary>
/// This data is used by the processor to identify its connected devices.
/// </summary>
/// <param name="id">The ID.</param>
/// <param name="manufacturer">The manufacturer.</param>
/// <param name="version">The version.</param>
public class HardwareQuery(uint id, uint manufacturer, ushort version)
{
    /// <summary>
    /// Gets the device ID.
    /// </summary>
    public uint Id { get; } = id;

    /// <summary>
    /// Gets the device manufacturer.
    /// </summary>
    public uint Manufacturer { get; } = manufacturer;

    /// <summary>
    /// Gets the device version.
    /// </summary>
    public ushort Version { get; } = version;
}

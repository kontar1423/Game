// <copyright file="BasePrototype.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Ship.Scripts.Sharp.Prototypes;

/// <summary>
/// The base class for all prototypes.
/// </summary>
public class BasePrototype
{
    /// <summary>
    /// Gets the prototype's type.
    /// This is used by the <see cref="PrototypeManager"/> to do its polymorphism magic.
    /// </summary>
    public required string Type { get; init; }

    /// <summary>
    /// Gets the prototype's ID.
    /// IDs are unique. They cannot repeat.
    /// </summary>
    public required string ID { get; init; }
}
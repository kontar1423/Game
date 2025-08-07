// <copyright file="ItemPrototype.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Ship.Scripts.Sharp.Prototypes.Definitions;

using System.Diagnostics.CodeAnalysis;
using Ship.Scripts.Sharp.Prototypes.Fields;

/// <summary>
/// A prototype for an item.
/// </summary>
[SuppressMessage("ReSharper", "ClassNeverInstantiated.Global", Justification = "Instantiated via reflection")]
public class ItemPrototype : BasePrototype
{
    /// <summary>
    /// Gets the "res://" path to a texture.
    /// </summary>
    public required GdPath PrototypeTexture { get; init; }

    /// <summary>
    /// Gets the item's logic id. This determines how the item behaves.
    /// </summary>
    public required string ItemLogicId { get; init; }

    /// <summary>
    /// Gets the maximum amount of times an item can stack.
    /// </summary>
    public required int MaxStack { get; init; }

    /// <summary>
    /// Gets storage space per item.
    /// </summary>
    public required int StorageSpace { get; init; }
}
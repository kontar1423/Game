// <copyright file="Item.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Ship.Scripts.Sharp.Inventory;

using Ship.Scripts.Sharp.Inventory.Logic;
using Ship.Scripts.Sharp.Inventory.Slots;
using Ship.Scripts.Sharp.Prototypes.Definitions;

/// <summary>
/// Defines an item.
/// </summary>
/// <param name="prototype">The prototype of the item.</param>
public class Item(ItemPrototype prototype)
{
    /// <summary>
    /// Gets the item logic. Responsible for the things the item executes.
    /// </summary>
    public ItemLogic Logic { get; internal set; } = null!;

    /// <summary>
    /// Gets an item prototype. Defines the elements in this class.
    /// </summary>
    public ItemPrototype Prototype { get; } = prototype;

    /// <summary>
    /// Gets the slot containing the item. Usually shouldn't be null, because that indicates a leftover object.
    /// </summary>
    public Slot? Slot { get; internal set; }

    /// <summary>
    /// Gets the amount of items that share the same data, etc.
    /// </summary>
    public int StackCount { get; } = 1;
}
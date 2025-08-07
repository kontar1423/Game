// <copyright file="ItemLogic.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Ship.Scripts.Sharp.Inventory.Logic;

using Godot;
using Ship.Scripts.Sharp.Character;

/// <summary>
/// An item logic defines the way items behave.
/// </summary>
/// <param name="parentItem">The parent item.</param>
public abstract class ItemLogic(Item parentItem)
{
    /// <summary>
    /// Gets or sets the parent item.
    /// </summary>
    protected Item ParentItem { get; set; } = parentItem;

    /// <summary>
    /// Called when an item is being interacted with.
    /// </summary>
    /// <param name="controller">The character controller.</param>
    public abstract void Apply(CharacterController controller);

    /// <summary>
    /// Calls when an item is being interacted with, this time with an object. <br/>
    /// Implementing this is optional.
    /// </summary>
    /// <param name="controller">The character controller.</param>
    /// <param name="node">The node, should be an <see cref="Ship.Scripts.Sharp.Interactions.IInteractable"/>.</param>
    public virtual void ApplyOn(CharacterController controller, Node node)
    {
    }
}
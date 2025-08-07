// <copyright file="HelloItemLogic.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Ship.Scripts.Sharp.Inventory.Logic;

using Godot;
using Ship.Scripts.Sharp.Character;

/// <summary>
/// A test.
/// </summary>
/// <param name="parentItem">The parent item.</param>
public class HelloItemLogic(Item parentItem) : ItemLogic(parentItem)
{
    /// <inheritdoc/>
    public override void Apply(CharacterController controller)
    {
        GD.Print("Hello, world!");
    }

    /// <inheritdoc/>
    public override void ApplyOn(CharacterController controller, Node node)
    {
        GD.Print($"Hello, {node.GetName()}!");
    }
}
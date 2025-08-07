// <copyright file="DocsItemLogic.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Ship.Scripts.Sharp.Inventory.Logic;

using Godot;
using Ship.Scripts.Sharp.Character;
using Ship.Scripts.Sharp.UI.Screens;

/// <summary>
/// This item logic shows the documentation screen.
/// </summary>
/// <param name="parentItem">Parent item.</param>
public class DocsItemLogic(Item parentItem) : ItemLogic(parentItem)
{
    private readonly PackedScene docsScreen = GD.Load<PackedScene>("res://assets/prefabs/screens/DocsScreen.tscn");

    /// <inheritdoc/>
    public override void Apply(CharacterController controller)
    {
        var screen = this.docsScreen.Instantiate<DocsScreen>();
        controller.OpenScreen(screen);
    }
}

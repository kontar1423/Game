// <copyright file="HelloWorldScreen.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Ship.Scripts.Sharp.UI.Screens;

using Godot;

/// <summary>
/// A test screen.
/// </summary>
public partial class HelloWorldScreen : AbstractScreen
{
    private Button button = null!;

    /// <inheritdoc/>
    public override void _Ready()
    {
        this.button = this.GetNode<Button>("Button");
        this.button.Pressed += () =>
        {
            GD.Print("Hello World!");
        };
    }
}

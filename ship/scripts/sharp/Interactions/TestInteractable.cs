// <copyright file="TestInteractable.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Ship.Scripts.Sharp.Interactions;

using Godot;
using Ship.Scripts.Sharp.Character;
using Ship.Scripts.Sharp.UI.Screens;

/// <summary>
/// Testbed.
/// </summary>
public partial class TestInteractable : StaticBody3D, IInteractable
{
    private PackedScene screenScene = null!;

    /// <inheritdoc/>
    public override void _Ready()
    {
        this.screenScene = GD.Load<PackedScene>("res://assets/prefabs/screens/HelloWorldScreen.tscn");
    }

    /// <inheritdoc/>
    public new string GetName()
    {
        return $"Thingamabob ({Time.Singleton.GetUnixTimeFromSystem()})";
    }

    /// <inheritdoc/>
    public void Interact(string type, CharacterController controller)
    {
        GD.Print($"Well hello there, {type}, i'm dad!");
        var screen = this.screenScene.Instantiate<HelloWorldScreen>();
        controller.OpenScreen(screen);
    }
}
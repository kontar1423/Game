// <copyright file="CharacterController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Ship.Scripts.Sharp.Character;

using Godot;

/// <summary>
/// This is the main part of the character controller,
/// used by the player to move in the world and manipulate things.
/// </summary>
public partial class CharacterController : CharacterBody3D
{
    private RayCast3D pickupRayCast = null!;
    private CanvasLayer uiRoot = null!;

    /// <inheritdoc/>
    public override void _Ready()
    {
        this.InitMovement();

        // doesn't belong anywhere, used by both inventory and interaction subsystems
        this.uiRoot = this.camera.GetNode<CanvasLayer>("UIRoot");
        this.pickupRayCast = this.camera.GetNode<RayCast3D>("Raycast");
        this.highlight = this.uiRoot.GetNode<HighlightHelper>("Highlighter");
        this.InitInventory();
        this.InitScreens();
    }

    /// <inheritdoc/>
    public override void _PhysicsProcess(double delta)
    {
        this.CheckRay();
        this.Move(delta);
        this.MoveAndSlide();
    }

    /// <inheritdoc/>
    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event.IsActionPressed("ui_toggle"))
        {
            if (this.activeScreen != null)
            {
                if (this.activeScreen.CloseOnEsc())
                {
                    this.CloseScreen();
                }
            }
            else
            {
                Input.SetMouseMode(Input.GetMouseMode() == Input.MouseModeEnum.Captured ? Input.MouseModeEnum.Visible : Input.MouseModeEnum.Captured);
            }
        }

        if (this.activeScreen != null)
        {
            this.GetViewport().SetInputAsHandled();
            return;
        }

        if (@event.IsActionPressed("ui_use"))
        {
            this.TryUseItem();
        }

        if (@event.IsActionPressed("ui_action_up"))
        {
            this.ScrollInteraction(true);
        }
        else if (@event.IsActionPressed("ui_action_down"))
        {
            this.ScrollInteraction(false);
        }

        if (@event.IsActionPressed("ui_action_use"))
        {
            this.Interact();
        }

        if (@event.IsActionPressed("ui_inv_switch"))
        {
            this.SwitchHand();
        }

        if (@event.IsActionPressed("ui_inv_drop"))
        {
            this.DropItem();
        }

        this.UnhandledInput(@event);
    }
}
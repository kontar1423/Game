// <copyright file="CharacterController.Inventory.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Ship.Scripts.Sharp.Character;

using Godot;
using Ship.Scripts.Sharp.Inventory;
using Ship.Scripts.Sharp.Inventory.Slots;

/// <summary>
/// This part of the controller is responsible for working with the inventory.
/// </summary>
public partial class CharacterController
{
    private const float HandXPosition = 0.55f;
    private static readonly Vector3 InactiveHandPosition = new(0.0f, -1, 0.0f);
    private static Vector3 handPosition = new(0.0f, -0.225f, -0.7f);

    /// <summary>
    /// False - left hand. True - right hand.
    /// Thought I'd make a binary value out of this.
    /// </summary>
    private bool activeHand;

    private TextureRect leftActive = null!;
    private TextureRect rightActive = null!;
    private TextureRect leftDisplay = null!;
    private TextureRect rightDisplay = null!;
    private MeshInstance3D leftVisual = null!;
    private MeshInstance3D rightVisual = null!;

    /// <summary>
    /// Gets the left hand.
    /// </summary>
    private Slot LeftHand { get; } = new();

    /// <summary>
    /// Gets the right hand.
    /// </summary>
    private Slot RightHand { get; } = new();

    /// <summary>
    /// Returns active the slot, determined by the active hand.
    /// </summary>
    /// <returns>The active hand's slot.</returns>
    public Slot GetActiveHand()
    {
        return this.activeHand ? this.RightHand : this.LeftHand;
    }

    private void InitInventory()
    {
        this.leftVisual = this.camera.GetNode<MeshInstance3D>("HeldItemL");
        this.leftActive = this.uiRoot.GetNode<Control>("InventoryHands").GetNode<TextureRect>("ItemSlotLeft/ActiveHighlight");
        this.leftDisplay = this.uiRoot.GetNode<Control>("InventoryHands").GetNode<TextureRect>("ItemSlotLeft/Display");

        this.rightVisual = this.camera.GetNode<MeshInstance3D>("HeldItemR");
        this.rightDisplay = this.uiRoot.GetNode<Control>("InventoryHands").GetNode<TextureRect>("ItemSlotRight/Display");
        this.rightActive = this.uiRoot.GetNode<Control>("InventoryHands").GetNode<TextureRect>("ItemSlotRight/ActiveHighlight");

        this.LeftHand.ItemAdded += item =>
        {
            var material = (StandardMaterial3D)this.leftVisual.MaterialOverride;
            var image = GD.Load<Texture2D>(item.Prototype.PrototypeTexture);

            material.AlbedoTexture = image;
            this.leftDisplay.Texture = image;

            this.leftVisual.Visible = true;
            this.leftDisplay.Visible = true;
        };

        this.LeftHand.ItemRemoved += _ =>
        {
            this.leftVisual.Visible = false;
            this.leftDisplay.Visible = false;
        };

        this.RightHand.ItemAdded += item =>
        {
            var material = (StandardMaterial3D)this.rightVisual.MaterialOverride;
            var image = GD.Load<Texture2D>(item.Prototype.PrototypeTexture);

            material.AlbedoTexture = image;
            this.rightDisplay.Texture = image;

            this.rightVisual.Visible = true;
            this.rightDisplay.Visible = true;
        };

        this.RightHand.ItemRemoved += _ =>
        {
            this.rightVisual.Visible = false;
            this.rightDisplay.Visible = false;
        };
    }

    private void AnimateHands()
    {
        var tween = this.CreateTween()
            .SetTrans(Tween.TransitionType.Cubic)
            .SetParallel();

        this.rightActive.Visible = this.activeHand;
        this.leftActive.Visible = !this.activeHand;

        if (this.activeHand)
        { // Right is active now
            handPosition = handPosition with
            {
                X = HandXPosition,
            };
            tween.TweenProperty(this.rightVisual, "position", handPosition, 0.5f);
            tween.TweenProperty(this.leftVisual, "position", InactiveHandPosition, 0.5f);
        }
        else
        { // Left is active now
            handPosition = handPosition with
            {
                X = -HandXPosition,
            };
            tween.TweenProperty(this.leftVisual, "position", handPosition, 0.5f);
            tween.TweenProperty(this.rightVisual, "position", InactiveHandPosition, 0.5f);
        }
    }

    /// <summary>
    /// Attempts to switch the active hand. <br/>
    /// Given the binary-ness of the value, I've used a bool. This means: <br/>
    /// <c>false</c> - left hand is active <br/>
    /// <c>true</c> - right hand is active.
    /// </summary>
    private void SwitchHand()
    {
        this.activeHand = !this.activeHand;
        this.AnimateHands();
    }

    private void TryUseItem()
    {
        var item = this.GetActiveHand().Item;
        if (item == null)
        {
            return;
        }

        if (this.highlight.HighlightedMesh != null)
        {
            item.Logic.ApplyOn(this, this.highlight.HighlightedMesh);
        }
        else
        {
            item.Logic.Apply(this);
        }
    }

    private void DropItem()
    {
        var item = this.GetActiveHand().Item;
        var currentVisual = this.activeHand ? this.rightVisual : this.leftVisual;

        if (item is null)
        {
            return;
        }

        var droppedNode = ItemManager.Instance.CreateDroppedItem(item);
        droppedNode.Position = currentVisual.GlobalPosition;

        this.GetTree().GetCurrentScene().AddChild(droppedNode);
    }
}

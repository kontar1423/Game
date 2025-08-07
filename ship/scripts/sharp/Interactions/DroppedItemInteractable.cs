// <copyright file="DroppedItemInteractable.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Ship.Scripts.Sharp.Interactions;

using Godot;
using Ship.Scripts.Sharp.Character;
using Ship.Scripts.Sharp.Inventory;
using Ship.Scripts.Sharp.Inventory.Slots;

/// <summary>
/// Houses dropped items.
/// </summary>
public partial class DroppedItemInteractable : RigidBody3D, IInteractable
{
    private MeshInstance3D billboard = null!;

    /// <summary>
    /// Initializes a new instance of the <see cref="DroppedItemInteractable"/> class.
    /// </summary>
    /// <param name="item">The item that will be used.</param>
    public DroppedItemInteractable(Item item)
    {
        this.StoredItem.InsertItem(item);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="DroppedItemInteractable"/> class.
    /// </summary>
    public DroppedItemInteractable()
    {
    }

    /// <summary>
    /// Gets the item stored in the interactable.
    /// </summary>
    internal Slot StoredItem { get; } = new();

    /// <inheritdoc/>
    public override void _Ready()
    {
        this.billboard = this.GetNode<MeshInstance3D>("Billboard");

        if (this.StoredItem.Item != null)
        {
            return;
        }

        var idMeta = this.GetMeta("itemId", "null");

        if (idMeta.AsString() == "null")
        {
            GD.PushError("Spawned item with no prototype. Deleting.");
            this.QueueFree();
        }

        if (!ItemManager.Instance.TryCreate(idMeta.AsString(), out var item))
        {
            return;
        }

        this.StoredItem.InsertItem(item);
        ((StandardMaterial3D)this.billboard.MaterialOverride).AlbedoTexture = GD.Load<Texture2D>(this.StoredItem.Item!.Prototype.PrototypeTexture);
    }

    /// <inheritdoc/>
    public void Interact(string type, CharacterController controller)
    {
        var hand = controller.GetActiveHand();
        if (hand.Item != null)
        {
            return;
        }

        hand.InsertItem(this.StoredItem.Item!);
        this.QueueFree();
    }

    /// <inheritdoc/>
    public new string GetName()
    {
        return this.StoredItem.Item != null ? this.StoredItem.Item.Prototype.ID : "I am empty! I shouldn't exist!";
    }
}

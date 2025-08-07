// <copyright file="ItemManager.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Ship.Scripts.Sharp.Inventory;

using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Godot;
using Ship.Scripts.Sharp.Interactions;
using Ship.Scripts.Sharp.Inventory.Logic;
using Ship.Scripts.Sharp.Prototypes;
using Ship.Scripts.Sharp.Prototypes.Definitions;

/// <summary>
/// This item manager is responsible for scanning for item logics.
/// Also for creating items.
/// </summary>
public partial class ItemManager : Node
{
    private readonly Dictionary<string, Type> itemLogics = new(StringComparer.InvariantCultureIgnoreCase);
    private PackedScene droppedItem = null!;

    /// <summary>
    /// Gets the instance.
    /// </summary>
    public static ItemManager Instance { get; private set; } = null!;

    /// <inheritdoc/>
    public override void _Ready()
    {
        Instance = this;
        this.droppedItem = GD.Load<PackedScene>("res://assets/prefabs/item.tscn");
        this.Initialize();
    }

    /// <summary>
    /// Attempts to create a new item.
    /// </summary>
    /// <param name="id">The item id.</param>
    /// <param name="item">The output item.</param>
    /// <returns>Whether the item has been created or not.</returns>
    /// <exception cref="InvalidOperationException">If an id is null.</exception>
    public bool TryCreate(string id, [NotNullWhen(true)] out Item? item)
    {
        if (!PrototypeManager.Instance.TryIndex<ItemPrototype>(id, out var prototype))
        {
            item = null!;
            return false;
        }

        if (this.itemLogics.TryGetValue(prototype.ItemLogicId, out var type) == false)
        {
            GD.PushError($"Item prototype {prototype.ID} tried to create item with nonexistent logic: {prototype.ItemLogicId}");
            item = null!;
            return false;
        }

        item = new Item(prototype);
        item.Logic = (ItemLogic)Activator.CreateInstance(type, new object[] { item })! ?? throw new InvalidOperationException(); // what even is this
        return true;
    }

    /// <summary>
    /// Attempts to create a dropped item.
    /// </summary>
    /// <param name="item">The item to be dropped.</param>
    /// <returns>The interactable that is the dropped item.</returns>
    public DroppedItemInteractable CreateDroppedItem(Item item)
    {
        var node = this.droppedItem.Instantiate<DroppedItemInteractable>();
        node.StoredItem.InsertItem(item);

        return node;
    }

    private void Initialize()
    {
        GD.Print("Initializing item manager...");
        IEnumerable<Type> logics =
            from assembly in AppDomain.CurrentDomain.GetAssemblies()
            from type in assembly.GetTypes()
            where type.IsSubclassOf(typeof(ItemLogic))
            select type;

        foreach (var logic in logics)
        {
            this.itemLogics.Add(logic.Name, logic);
        }

        GD.Print($"Found {this.itemLogics.Count} item logics.");
    }
}

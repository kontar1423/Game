// <copyright file="Container.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Ship.Scripts.Sharp.Inventory.Slots;

using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

/// <summary>
/// I wouldn't call this a bad bodge, but rather a feature.
/// You see, <c>Item</c> becomes the latest item inserted into the container.
/// </summary>
public class Container : Slot
{
    private const int MaxCapacity = 100;

    private readonly List<Item> items = [];

    private int remainingCapacity = MaxCapacity;

    /// <inheritdoc/>
    public override bool InsertItem(Item item)
    {
        var consumedSpace = item.StackCount * item.Prototype.StorageSpace;
        if (consumedSpace > this.remainingCapacity)
        {
            return false;
        }

        item.Slot?.RemoveItem(out _, item);
        item.Slot = this;
        this.items.Add(item);
        this.remainingCapacity -= consumedSpace;
        this.Item = this.items.Last();
        this.RaiseItemAdded(item);
        return true;
    }

    /// <inheritdoc/>
    public override bool RemoveItem([NotNullWhen(true)] out Item? item, Item? requestedItem = null)
    {
        if (requestedItem != null && !this.items.Contains(requestedItem))
        {
            item = requestedItem;
            return false;
        }

        if (requestedItem == null && this.items.Count != 0 && this.Item != null)
        {
            item = this.Item;
            item.Slot = null;
        }
        else if (this.items.Count == 0)
        {
            item = requestedItem;
            return false;
        }
        else
        {
            var itemIndex = this.items.FindIndex(item1 => item1 == requestedItem);
            item = this.items[itemIndex];
            this.items.RemoveAt(itemIndex);
        }

        this.remainingCapacity += item.StackCount * item.Prototype.StorageSpace;

        this.Item = this.items.Last();
        this.RaiseItemRemoved(item);
        return true;
    }

    /// <inheritdoc/>
    public override bool CanInsertItem(Item item)
    {
        return item.Prototype.StorageSpace * item.StackCount > MaxCapacity;
    }

    /// <inheritdoc/>
    public override bool CanRemoveItem(Item item)
    {
        return item.Slot == this;
    }
}
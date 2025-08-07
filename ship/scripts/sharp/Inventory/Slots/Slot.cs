// <copyright file="Slot.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Ship.Scripts.Sharp.Inventory.Slots;

using System.Diagnostics.CodeAnalysis;

/// <summary>
/// Holds items.
/// </summary>
public class Slot
{
    /// <summary>
    /// Triggered when a slot is updated.
    /// </summary>
    /// <param name="item">The item in the slot.</param>
    public delegate void SlotUpdate(Item item);

    /// <summary>
    /// Called when an item is removed.
    /// </summary>
    public event SlotUpdate? ItemRemoved;

    /// <summary>
    /// Called when an item is inserted.
    /// </summary>
    public event SlotUpdate? ItemAdded;

    /// <summary>
    /// Gets or sets the stored item.
    /// </summary>
    public Item? Item { get; protected set; }

    /// <summary>
    /// Attempts to insert the item into the container.
    /// </summary>
    /// <param name="item">The item being inserted.</param>
    /// <returns>Whether the item was inserted successfully.</returns>
    public virtual bool InsertItem(Item item)
    {
        if (!this.CanInsertItem(item))
        {
            return false;
        }

        if (item.Slot != null)
        {
            item.Slot.RemoveItem(out _, item);
        }

        item.Slot = this;
        this.Item = item;

        this.RaiseItemAdded(item);
        return true;
    }

    /// <summary>
    /// Attempts to remove the item from the slot.<br/>
    /// Optionally, a parameter can be supplied to indicate a specific item.<br/>
    /// This is useless in slots that store a single item, but useful in subclasses like <c>Container</c>.
    /// </summary>
    /// <param name="item">The output item.</param>
    /// <param name="requestedItem">The item requested for removal.</param>
    /// <returns>Whether the item was removed.</returns>
    public virtual bool RemoveItem([NotNullWhen(true)] out Item? item, Item? requestedItem = null)
    {
        if (requestedItem != null && requestedItem != this.Item)
        {
            item = requestedItem;
            return false;
        }

        if (this.Item != null)
        {
            item = this.Item;
            item.Slot = null;
            this.Item = null;

            this.RaiseItemRemoved(item);
            return true;
        }

        item = null;
        return false;
    }

    /// <summary>
    /// Verify that the item can be inserted into the slot. <br/>
    /// The default slot implementation simply checks if it's empty, <br/>
    /// however this can be also used to, for example, <br/>
    /// limit the slot to a certain type.
    /// </summary>
    /// <param name="item">The item being checked.</param>
    /// <returns>Whether the item can be inserted or not.</returns>
    public virtual bool CanInsertItem(Item item)
    {
        return this.Item == null;
    }

    /// <summary>
    /// Purely decorational in the default implementation.
    /// </summary>
    /// <param name="item">The item being checked.</param>
    /// <returns>Whether the item can be removed.</returns>
    public virtual bool CanRemoveItem(Item item)
    {
        return true;
    }

    /// <summary>
    /// This method exists as a bodge so that subclasses like <c>Container</c> can raise item added/removed events.
    /// </summary>
    /// <param name="item">The item referenced in the event.</param>
    protected void RaiseItemAdded(Item item)
    {
        this.ItemAdded?.Invoke(item);
    }

    /// <inheritdoc cref="RaiseItemAdded"/>
    protected void RaiseItemRemoved(Item item)
    {
        this.ItemRemoved?.Invoke(item);
    }
}
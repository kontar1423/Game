// <copyright file="IInteractable.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Ship.Scripts.Sharp.Interactions;

using Ship.Scripts.Sharp.Character;

/// <summary>
/// This interface defines items that will be.
/// </summary>
public interface IInteractable
{
    /// <summary>
    /// Returns a list of possible interactions.
    /// </summary>
    /// <returns>The available interactions.</returns>
    public string[] GetInteractions()
    {
        return ["Interact"];
    }

    /// <summary>
    /// Gets the name of the item.
    /// </summary>
    /// <returns>The name as a string.</returns>
    public string GetName()
    {
        return "Item";
    }

    /// <summary>
    /// Tries to interact with the player.
    /// </summary>
    /// <param name="type">The type of the interaction, hopefully fetched from GetInteractions.</param>
    /// <param name="controller">The character controller.</param>
    /// <seealso cref="GetInteractions"/>
    public void Interact(string type, CharacterController controller);
}
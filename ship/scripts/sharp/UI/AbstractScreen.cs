// <copyright file="AbstractScreen.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Ship.Scripts.Sharp.UI;

using Godot;

/// <summary>
/// An abstract screen type. Inherited by all screens.
/// </summary>
public abstract partial class AbstractScreen : Control
{
    /// <summary>
    /// Ran right before the screen is shown.
    /// </summary>
    public virtual new void Ready()
    {
    }

    /// <summary>
    /// Whether the background darkens upon opening.
    /// </summary>
    /// <returns>The value.</returns>
    public virtual bool DarkenBackground()
    {
        return true;
    }

    /// <summary>
    /// Whether the screen closes on esc.
    /// </summary>
    /// <returns>The value.</returns>
    public virtual bool CloseOnEsc()
    {
        return true;
    }
}

// <copyright file="HighlightHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Ship.Scripts.Sharp.Character;

using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Godot;
using Ship.Scripts.Sharp.Interactions;

/// <summary>
/// Helper class that's used for drawing the highlight on the objects.
/// </summary>
public partial class HighlightHelper : Control
{
    private static readonly Color HighlightColor = new(0.1f, 0.1f, 0.1f, 0.5f);

    private Vector3[] globalPositions = new Vector3[8];

    /// <summary>
    /// Gets the highlighted element.
    /// </summary>
    public IInteractable? Highlighted { get; internal set; }

    /// <summary>
    /// Gets the visual instance that will be used highlighted.
    /// </summary>
    public VisualInstance3D? HighlightedMesh { get; internal set; }

    /// <summary>
    /// Gets the index of the active interaction choice.
    /// </summary>
    public int ActiveChoice { get; internal set; }

    /// <summary>
    /// Gets the length of the choice array.
    /// </summary>
    public int ChoiceLen { get; private set; }

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        if (this.HighlightedMesh != null && this.Highlighted != null)
        {
            this.Visible = true;
            this.QueueRedraw();
        }
        else
        {
            this.Visible = false;
        }
    }

    /// <summary>
    /// Recalculates the bounding box for the mesh.
    /// </summary>
    [SuppressMessage("ReSharper", "PossibleLossOfFraction", Justification = "Fastest way. Needs to be rounded.")]
    public void Recalculate()
    {
        if (this.HighlightedMesh == null || this.Highlighted == null)
        {
            return;
        }

        var box = this.HighlightedMesh.GetAabb();

        for (var i = 0; i < this.globalPositions.Length; i++)
        {
            var localPosition =
                box.Position +
                (box.Size * new Vector3(
                    i / 4,
                    (i % 4) / 2,
                    i % 2)); // warnings are very much intended, cheapest way to do it
            var globalPosition = this.HighlightedMesh.ToGlobal(localPosition);
            this.globalPositions[i] = globalPosition;
        }

        this.ChoiceLen = this.Highlighted.GetInteractions().Length;
    }

    /// <inheritdoc/>
    public override void _Draw()
    {
        if (this.Highlighted == null)
        {
            return;
        }

        var positions = new Vector2[8];
        for (var i = 0; i < positions.Length; i++)
        {
            positions[i] = this.GetViewport().GetCamera3D().UnprojectPosition(this.globalPositions[i]);
        }

        Rect2 aabbRect = new(positions[0], Vector2.Zero);
        aabbRect = positions.Aggregate(aabbRect, (current, t) => current.Expand(t));

        var highlightRect = aabbRect.Intersection(this.GetViewport().GetVisibleRect());

        this.Position = highlightRect.Position;
        highlightRect.Position = Vector2.Zero;
        var itemsOffset = highlightRect.Size.X + 1.5f;

        var font = ThemeDB.FallbackFont;

        this.DrawRect(highlightRect, HighlightColor, false, 2.0f);
        this.DrawString(font, new Vector2(itemsOffset, ThemeDB.FallbackFontSize), this.Highlighted.GetName());

        var inters = this.Highlighted.GetInteractions();

        for (var i = 0; i < inters.Length; i++)
        {
            this.DrawString(font, new Vector2(itemsOffset, ThemeDB.FallbackFontSize * (i + 3)), inters[i], modulate: this.ActiveChoice == i ? new Color(1.0f, 0.4f, 0.4f) : new Color(1f, 1f, 1f));
        }
    }
}

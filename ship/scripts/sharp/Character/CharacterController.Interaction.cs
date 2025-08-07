// <copyright file="CharacterController.Interaction.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Ship.Scripts.Sharp.Character;

using System.Linq;
using Godot;
using Ship.Scripts.Sharp.Interactions;

/// <summary>
/// This part of the controller is
/// responsible for handling interactions (those that are pressed with E).
/// </summary>
public partial class CharacterController
{
    private VisualInstance3D? highlightedMesh;
    private HighlightHelper highlight = null!;
    private Vector3? meshPosition;

    private void CheckRay()
    {
        if (this.pickupRayCast.IsColliding())
        {
            if (this.pickupRayCast.GetCollider() != null && !this.pickupRayCast.GetCollider().GetType().GetInterfaces().Contains(typeof(IInteractable)))
            {
                return;
            }

            var collider = (Node3D)this.pickupRayCast.GetCollider();
            var mesh = collider.GetNode<VisualInstance3D>("Mesh");

            if (this.highlightedMesh == mesh && this.meshPosition == mesh.Position)
            {
                return;
            }

            this.meshPosition = mesh.Position;
            this.highlight.Highlighted = (IInteractable)collider;
            this.highlight.HighlightedMesh = mesh;
            this.highlight.Recalculate();
        }
        else
        {
            this.highlight.Highlighted = null;
            this.highlight.HighlightedMesh = null;
        }
    }

    private void ScrollInteraction(bool up)
    {
        if (this.highlight.Highlighted == null)
        {
            return;
        }

        this.highlight.ActiveChoice += up ? 1 : -1;
        if (this.highlight.ActiveChoice < 0)
        {
            this.highlight.ActiveChoice = this.highlight.ChoiceLen - 1;
        }
        else if (this.highlight.ActiveChoice == this.highlight.ChoiceLen)
        {
            this.highlight.ActiveChoice = 0;
        }
    }

    private void Interact()
    {
        this.highlight.Highlighted?.Interact(this.highlight.Highlighted.GetInteractions()[this.highlight.ActiveChoice], this);
    }
}

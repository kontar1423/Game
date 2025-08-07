// <copyright file="CharacterController.Movement.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Ship.Scripts.Sharp.Character;

using Godot;

/// <summary>
/// This part of the controller is responsible for movement.
/// </summary>
public partial class CharacterController
{
    private const float MouseSensitivity = 0.15f;
    private const float Acceleration = 10.0f;
    private const float Speed = 4.0f;

    private Camera3D camera = null!;
    private Vector2 inputVector = Vector2.Zero;
    private bool speedy;
    private Vector3 velocity = Vector3.Zero;

    private void InitMovement()
    {
        this.camera = this.GetNode<Camera3D>("Camera");
    }

    private void UnhandledInput(InputEvent @event)
    {
        switch (@event)
        {
            case InputEventMouseMotion motion when Input.GetMouseMode() == Input.MouseModeEnum.Captured:
                this.camera.RotationDegrees = this.camera.RotationDegrees with
                {
                    X = Mathf.Clamp(this.camera.RotationDegrees.X - (motion.Relative.Y * MouseSensitivity), -90f, 90f),
                    Y = this.camera.RotationDegrees.Y - (motion.Relative.X * MouseSensitivity),
                };

                this.GetViewport().SetInputAsHandled();
                break;
            case InputEventKey key:
            {
                this.inputVector = Input.GetVector("loco_right", "loco_left", "loco_down", "loco_up");
                this.velocity = this.velocity with
                {
                    X = this.inputVector.X,
                    Z = this.inputVector.Y,
                };
                this.velocity = this.velocity.Rotated(Vector3.Up, this.camera.Rotation.Y);

                if (key.IsAction("loco_jump") && this.IsOnFloor())
                {
                    this.velocity.Y = 1.5f;
                }

                if (key.IsAction("loco_walk"))
                {
                    this.speedy = true;
                }

                break;
            }
        }
    }

    private void Move(double delta)
    {
        this.Velocity = this.Velocity.Lerp(this.velocity * (this.speedy ? Speed * 2.0f : Speed), (float)(Acceleration * delta));
        this.velocity.Y -= (float)(9.80 * delta);
    }
}

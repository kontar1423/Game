// <copyright file="CharacterController.Screens.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Ship.Scripts.Sharp.Character;

using Godot;
using Ship.Scripts.Sharp.UI;

/// <summary>
/// This part of the class is used for screens.
/// </summary>
public partial class CharacterController
{
    private Control screenWrapper = null!;
    private CenterContainer screenContainer = null!;
    private ColorRect colorRect = null!;
    private AbstractScreen? activeScreen;

    /// <summary>
    /// Opens a screen in the center of the window.
    /// </summary>
    /// <param name="screen">The screen to open.</param>
    public void OpenScreen(AbstractScreen screen)
    {
        Input.SetMouseMode(Input.MouseModeEnum.Visible);

        if (screen.DarkenBackground())
        {
            this.colorRect.Visible = true;
        }

        this.screenWrapper.Visible = true;
        this.activeScreen = screen;
        this.activeScreen.Ready();
        this.screenContainer.AddChild(screen);
    }

    /// <summary>
    /// Closes a screen.
    /// </summary>
    public void CloseScreen()
    {
        if (this.activeScreen == null)
        {
            return;
        }

        this.activeScreen?.QueueFree();
        this.activeScreen = null;
        this.colorRect.Visible = false;
        this.screenWrapper.Visible = false;
    }

    private void InitScreens()
    {
        this.screenWrapper = this.uiRoot.GetNode<Control>("ScreenWrapper");
        this.screenContainer = this.screenWrapper.GetNode<CenterContainer>("Screen");
        this.colorRect = this.screenWrapper.GetNode<ColorRect>("Darken");
    }
}

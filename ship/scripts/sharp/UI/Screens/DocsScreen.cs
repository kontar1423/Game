// <copyright file="DocsScreen.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Ship.Scripts.Sharp.UI.Screens;

using System;
using Godot;

/// <summary>
/// Shows the processor documentation.
/// </summary>
public partial class DocsScreen : AbstractScreen
{
    private RichTextLabel textLabel = null!;
    private TextureButton indexButton = null!;

    /// <inheritdoc/>
    public override void Ready()
    {
        this.textLabel = this.GetNode<RichTextLabel>("Wrapper/Scroll/Control/Contents");
        this.textLabel.MetaClicked += this.UrlClicked;
        this.indexButton = this.GetNode<TextureButton>("Wrapper/Index");
        this.indexButton.Pressed += this.IndexPressed;

        this.LoadArticle("res://assets/docs/index.bbc");
    }

    private void LoadArticle(string path, string? heading = null)
    {
        var file = FileAccess.Open(path, FileAccess.ModeFlags.Read);
        if (file == null)
        {
            this.LoadArticle("res://assets/docs/index.bbc");
            this.textLabel.AppendText($"\n[color=red]Failed to load [code]{path}[/code]: {Enum.GetName(FileAccess.GetOpenError())}[/color]");
            return;
        }

        var contents = file.GetAsText(true);
        this.textLabel.SetText(contents);

        if (heading == null)
        {
            return;
        }

        var lines = contents.Split("\n");
        for (var i = 0; i < lines.Length; i++)
        {
            if (lines[i].Contains($"[tag]{heading}[/tag]"))
            {
                this.textLabel.ScrollToLine(i);
            }
        }
    }

    private void IndexPressed()
    {
        this.LoadArticle("res://assets/docs/index.bbc");
    }

    private void UrlClicked(Variant meta)
    {
        var url = meta.AsString().Trim(); // This is done so that you can do [url=res://blahasdfhasdjhkjhklsdaf         ] and align with other urls
        var headingIndex = url.IndexOf('#');

        if (headingIndex != -1)
        {
            this.LoadArticle(url[..headingIndex], url[(headingIndex + 1)..]);
        }
        else
        {
            this.LoadArticle(url);
        }
    }
}

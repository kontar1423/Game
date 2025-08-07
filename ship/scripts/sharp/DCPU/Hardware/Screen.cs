// <copyright file="Screen.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Ship.Scripts.Sharp.DCPU.Hardware;

using System;
using System.Collections;
using System.Collections.Generic;
using Godot;
using Ship.Processor.VM;

/// <summary>
/// This class is responsible for the screen.
/// </summary>
public partial class Screen : Node2D, IHardware
{
    private const int VramSize = 386;
    private const int FramSize = 256;
    private const int PramSize = 16;
    private static readonly ushort[] Font = [0x000f, 0x0808, 0x080f, 0x0808, 0x08f8, 0x0808, 0x00ff, 0x0808, 0x0808, 0x0808, 0x08ff, 0x0808, 0x00ff, 0x1414, 0xff00, 0xff08, 0x1f10, 0x1714, 0xfc04, 0xf414, 0x1710, 0x1714, 0xf404, 0xf414, 0xff00, 0xf714, 0x1414, 0x1414, 0xf700, 0xf714, 0x1417, 0x1414, 0x0f08, 0x0f08, 0x14f4, 0x1414, 0xf808, 0xf808, 0x0f08, 0x0f08, 0x001f, 0x1414, 0x00fc, 0x1414, 0xf808, 0xf808, 0xff08, 0xff08, 0x14ff, 0x1414, 0x080f, 0x0000, 0x00f8, 0x0808, 0xffff, 0xffff, 0xf0f0, 0xf0f0, 0xffff, 0x0000, 0x0000, 0xffff, 0x0f0f, 0x0f0f, 0x0000, 0x0000, 0x005f, 0x0000, 0x0300, 0x0300, 0x3e14, 0x3e00, 0x266b, 0x3200, 0x611c, 0x4300, 0x3629, 0x7650, 0x0002, 0x0100, 0x1c22, 0x4100, 0x4122, 0x1c00, 0x2a1c, 0x2a00, 0x083e, 0x0800, 0x4020, 0x0000, 0x0808, 0x0800, 0x0040, 0x0000, 0x601c, 0x0300, 0x3e41, 0x3e00, 0x427f, 0x4000, 0x6259, 0x4600, 0x2249, 0x3600, 0x0f08, 0x7f00, 0x2745, 0x3900, 0x3e49, 0x3200, 0x6119, 0x0700, 0x3649, 0x3600, 0x2649, 0x3e00, 0x0024, 0x0000, 0x4024, 0x0000, 0x0814, 0x2241, 0x1414, 0x1400, 0x4122, 0x1408, 0x0259, 0x0600, 0x3e59, 0x5e00, 0x7e09, 0x7e00, 0x7f49, 0x3600, 0x3e41, 0x2200, 0x7f41, 0x3e00, 0x7f49, 0x4100, 0x7f09, 0x0100, 0x3e49, 0x3a00, 0x7f08, 0x7f00, 0x417f, 0x4100, 0x2040, 0x3f00, 0x7f0c, 0x7300, 0x7f40, 0x4000, 0x7f06, 0x7f00, 0x7f01, 0x7e00, 0x3e41, 0x3e00, 0x7f09, 0x0600, 0x3e41, 0xbe00, 0x7f09, 0x7600, 0x2649, 0x3200, 0x017f, 0x0100, 0x7f40, 0x7f00, 0x1f60, 0x1f00, 0x7f30, 0x7f00, 0x7708, 0x7700, 0x0778, 0x0700, 0x7149, 0x4700, 0x007f, 0x4100, 0x031c, 0x6000, 0x0041, 0x7f00, 0x0201, 0x0200, 0x8080, 0x8000, 0x0001, 0x0200, 0x2454, 0x7800, 0x7f44, 0x3800, 0x3844, 0x2800, 0x3844, 0x7f00, 0x3854, 0x5800, 0x087e, 0x0900, 0x4854, 0x3c00, 0x7f04, 0x7800, 0x447d, 0x4000, 0x2040, 0x3d00, 0x7f10, 0x6c00, 0x417f, 0x4000, 0x7c18, 0x7c00, 0x7c04, 0x7800, 0x3844, 0x3800, 0x7c14, 0x0800, 0x0814, 0x7c00, 0x7c04, 0x0800, 0x4854, 0x2400, 0x043e, 0x4400, 0x3c40, 0x7c00, 0x1c60, 0x1c00, 0x7c30, 0x7c00, 0x6c10, 0x6c00, 0x4c50, 0x3c00, 0x6454, 0x4c00, 0x0836, 0x4100, 0x0077, 0x0000, 0x4136, 0x0800, 0x0201, 0x0201, 0x704c, 0x7000];
    private static readonly Color[] DefaultPalette = [new(0, 0, 0), new(0, 0, 0.666666667f), new(0, 0.666666667f, 0), new(0, 0.666666667f, 0.666666667f), new(0.666666667f, 0, 0), new(0.666666667f, 0, 0.666666667f), new(0.666666667f, 0.666666667f, 0.333333333f), new(0.666666667f, 0.666666667f, 0.666666667f), new(0.333333333f, 0.333333333f, 0.333333333f), new(0.333333333f, 0.333333333f, 1), new(0.333333333f, 1, 0.333333333f), new(0.333333333f, 1, 1), new(1, 0.333333333f, 0.333333333f), new(1, 0.333333333f, 1), new(1, 1, 0.333333333f), new(1, 1, 1)];
    private static readonly Vector2I[] PxLut =
    [
        new(0, 7), new(0, 6), new(0, 5), new(0, 4), new(0, 3), new(0, 2), new(0, 1), new(0, 0),
        new(1, 7), new(1, 6), new(1, 5), new(1, 4), new(1, 3), new(1, 2), new(1, 1), new(1, 0),
        new(2, 7), new(2, 6), new(2, 5), new(2, 4), new(2, 3), new(2, 2), new(2, 1), new(2, 0),
        new(3, 7), new(3, 6), new(3, 5), new(3, 4), new(3, 3), new(3, 2), new(3, 1), new(3, 0)
    ];

    private readonly FontGlyph[] glyphs = new FontGlyph[128];
    private Sprite2D splashImage = null!;
    private ushort vramPointer;
    private ushort fontPointer;
    private ushort palettePointer;
    private Color[] palette = new Color[16];
    private bool outputDirty;
    private bool showBlink;
    private Image outputImage = null!;
    private Image outputBlinking = null!;
    private Image outputBg = null!;
    private ImageTexture outputTexture = null!;
    private ImageTexture outputBlinkingTexture = null!;
    private ImageTexture outputBgTexture = null!;
    private double frames;

    /// <inheritdoc/>
    public override void _Draw()
    {
        this.DrawTexture(this.outputBgTexture, new Vector2(0, 0));
        this.DrawTexture(this.outputTexture, new Vector2(8, 8));
        if (this.showBlink)
        {
            this.DrawTexture(this.outputBlinkingTexture, new Vector2(8, 8));
        }
    }

    /// <inheritdoc/>
    public override void _Ready()
    {
        for (var i = 0; i < FramSize; i += 2)
        {
            this.glyphs[i / 2] = GenerateFontGlyph(Font[i], Font[i + 1]);
        }

        this.splashImage = this.GetParent().GetNode<Sprite2D>("MonitorSplash");
        this.outputBg = Image.CreateEmpty(144, 112, false, Image.Format.Rgba8);
        this.outputBgTexture = ImageTexture.CreateFromImage(this.outputBg);
        this.outputImage = Image.CreateEmpty(128, 96, false, Image.Format.Rgba8);
        this.outputTexture = ImageTexture.CreateFromImage(this.outputImage);
        this.outputBlinking = Image.CreateEmpty(128, 96, false, Image.Format.Rgba8);
        this.outputBlinkingTexture = ImageTexture.CreateFromImage(this.outputBlinking);
    }

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        this.frames += delta;

        if (this.frames >= 1)
        {
            this.showBlink = !this.showBlink;
            this.QueueRedraw();
            this.frames = 0;
        }

        if (!this.outputDirty)
        {
            return;
        }

        this.RegenerateImageTexture();
        this.outputDirty = false;
    }

    /// <inheritdoc/>
    public HardwareQuery GetHardwareInfo()
    {
        return new HardwareQuery(0x7349f615, 0x1c6c8b36, 0x1802);
    }

    /// <inheritdoc/>
    public ushort Interrupt(VMState state)
    {
        switch (state.Registers[(int)Regs.A])
        {
            case 0x0:
            {
                var bv = state.Registers[(int)Regs.B];

                if (this.vramPointer == 0 && bv != 0)
                {
                    this.splashImage.SetDeferred("visible", true);
                }

                if (bv == 0)
                {
                    this.Reset();
                }
                else
                {
                    this.vramPointer = bv;

                    for (ushort i = 0; i < VramSize; i++)
                    {
                        this.UpdateVideoCell(i, state.Memory[this.vramPointer + i]);
                    }
                }

                return 2;
            }

            case 0x1:
            {
                var bv = state.Registers[(int)Regs.B];
                this.fontPointer = bv;

                if (bv == 0)
                {
                    for (var i = 0; i < FramSize; i += 2)
                    {
                        this.glyphs[i / 2] = GenerateFontGlyph(Font[i], Font[i + 1]);
                    }
                }
                else
                {
                    for (var i = 0; i < FramSize; i += 2)
                    {
                        this.glyphs[i / 2] = GenerateFontGlyph(state.Memory[this.fontPointer + i], state.Memory[this.fontPointer + i + 1]);
                    }
                }

                if (this.vramPointer != 0)
                {
                    for (ushort i = 0; i < VramSize; i++)
                    {
                        this.UpdateVideoCell(i, state.Memory[this.vramPointer + i]);
                    }
                }

                this.outputDirty = true;

                return 2;
            }

            case 0x2:
            {
                var bv = state.Registers[(int)Regs.B];

                this.palettePointer = bv;

                if (bv == 0)
                {
                    this.palette = DefaultPalette;
                }
                else
                {
                    for (var i = 0; i < PramSize; i++)
                    {
                        this.palette[i] = GenerateColor(state.Memory[this.palettePointer + i]);
                    }
                }

                if (this.vramPointer != 0)
                {
                    for (ushort i = 0; i < VramSize; i++)
                    {
                        this.UpdateVideoCell(i, state.Memory[this.vramPointer + i]);
                    }
                }

                this.outputDirty = true;

                return 2;
            }

            case 0x3:
            {
                var bv = state.Registers[(int)Regs.B];

                this.outputBg.Fill(this.palette[bv & 0xF]);
                this.outputDirty = true;

                return 1;
            }
        }

        return 0;
    }

    /// <inheritdoc/>
    public void Tick(VMState cpu)
    {
    }

    /// <inheritdoc/>
    public void MemorySet(ushort addr, ushort val, VMState cpu)
    {
        if (addr >= this.vramPointer && addr < this.vramPointer + VramSize && this.vramPointer != 0)
        {
            var cellIndex = addr - this.vramPointer;

            this.UpdateVideoCell(cellIndex, val);
        }

        if (addr >= this.fontPointer && addr < this.fontPointer + FramSize && this.fontPointer != 0)
        {
            var cellIndex = addr - this.fontPointer;
            var odd = cellIndex % 2 != 0;

            if (odd)
            {
                cellIndex--;
                this.glyphs[cellIndex / 2] = GenerateFontGlyph(cpu.Memory[this.fontPointer + cellIndex], val);
            }
            else
            {
                this.glyphs[cellIndex / 2] = GenerateFontGlyph(val, cpu.Memory[this.fontPointer + cellIndex + 1]);
            }

            if (this.vramPointer != 0)
            {
                for (ushort i = 0; i < VramSize; i++)
                {
                    this.UpdateVideoCell(i, cpu.Memory[this.vramPointer + i]);
                }
            }

            this.outputDirty = true;
        }

        if (addr < this.palettePointer || addr >= this.palettePointer + PramSize || this.palettePointer == 0)
        {
            return;
        }

        {
            var cellIndex = addr - this.palettePointer;
            this.palette[cellIndex] = GenerateColor(val);

            if (this.vramPointer != 0)
            {
                for (ushort i = 0; i < VramSize; i++)
                {
                    this.UpdateVideoCell(i, cpu.Memory[this.vramPointer + i]);
                }
            }

            this.outputDirty = true;
        }
    }

    /// <inheritdoc/>
    public void Reset()
    {
        this.vramPointer = 0;
        this.fontPointer = 0;
        this.palettePointer = 0;

        for (var i = 0; i < FramSize; i += 2)
        {
            this.glyphs[i / 2] = GenerateFontGlyph(Font[i], Font[i + 1]);
        }

        DefaultPalette.CopyTo(this.palette, 0);

        this.outputBlinking.Fill(Colors.Transparent);
        this.outputImage.Fill(Colors.Black);
        this.outputBg.Fill(Colors.Black);
        this.outputDirty = true;
    }

    private static Color GenerateColor(ushort elem)
    {
        var r = (elem >> 8) & 0xf;
        var g = (elem >> 4) & 0xf;
        var b = elem & 0xf;

        return new Color((float)(r * 0.0625), (float)(g * 0.0625), (float)(b * 0.0625));
    }

    private static FontGlyph GenerateFontGlyph(ushort lower, ushort higher)
    {
        if (lower == 0 && higher == 0)
        {
            return new FontGlyph([]);
        }

        var merge = unchecked((int)(((uint)lower << 16) | higher));
        BitArray b = new([merge]);
        var bits = new bool[b.Count];
        b.CopyTo(bits, 0);
        Array.Reverse(bits);

        List<Vector2I> pixels = [];

        for (var i = 0; i < bits.Length; i++)
        {
            if (bits[i])
            {
                pixels.Add(PxLut[i]);
            }
        }

        return new FontGlyph(pixels.ToArray());
    }

    private void RegenerateImageTexture()
    {
        this.outputBlinkingTexture.Update(this.outputBlinking);
        this.outputTexture.Update(this.outputImage);
        this.outputBgTexture.Update(this.outputBg);
    }

    private void UpdateVideoCell(int index, ushort val)
    {
        VideoCell cell = new(val);

        Vector2I offset = new((index % 32) * 4, (index / 32) * 8);

        this.outputImage.FillRect(new Rect2I(offset, 4, 8), this.palette[cell.GetBgIndex()]);

        if (cell.GetBgIndex() != cell.GetFgIndex())
        { // so a black letter wouldn't get drawn on a black background (waste of resources)
            this.DrawGlyph(offset, cell.Letter, this.palette[cell.GetFgIndex()], cell.Blink);
        }

        this.outputDirty = true;
    }

    private void DrawGlyph(Vector2I offset, ushort letter, Color color, bool blink = false)
    {
        var glyph = this.glyphs[letter];
        var output = this.outputImage;

        if (blink)
        {
            output = this.outputBlinking;
        }

        foreach (var pixel in glyph.Pixels)
        {
            var outputPixel = offset + pixel;

            output.SetPixelv(new Vector2I(Math.Clamp(outputPixel.X, 0, 127), Math.Clamp(outputPixel.Y, 0, 95)), color);
        }
    }

    /// <summary>
    /// Defines a font glyph that will be drawn on the screen. The default rom can be seen above.
    /// </summary>
    /// <param name="pixels">A vector2 array containing the pixels of the aforementioned cells.</param>
    internal class FontGlyph(Vector2I[] pixels)
    {
        /// <summary>
        /// Gets a vector2 array of pixels.
        /// </summary>
        public Vector2I[] Pixels { get; } = pixels;
    }

    /// <summary>
    /// This defines a video-cell that will be displayed on the screen.
    /// </summary>
    /// <param name="val">The cell value. Written according to the spec.</param>
    internal class VideoCell(ushort val)
    {
        /// <summary>
        /// Color byte.
        /// </summary>
        private readonly byte color = (byte)(val >> 8);

        /// <summary>
        /// Gets ASCII letter.
        /// </summary>
        public byte Letter { get; } = (byte)(val & 0x7F);

        /// <summary>
        /// Gets a value indicating whether the glyph blinks.
        /// </summary>
        public bool Blink { get; } = (val & 0x80) >> 7 == 1;

        /// <summary>
        /// Gets the background index.
        /// </summary>
        /// <returns>The index of the bg color.</returns>
        public int GetBgIndex()
        {
            return this.color & 0xF;
        }

        /// <summary>
        /// Gets the foreground index.
        /// </summary>
        /// <returns>The index of the fg color.</returns>
        public int GetFgIndex()
        {
            return (this.color & 0xF0) >> 4;
        }
    }
}

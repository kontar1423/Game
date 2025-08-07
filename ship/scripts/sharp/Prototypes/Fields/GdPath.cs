// <copyright file="GdPath.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Ship.Scripts.Sharp.Prototypes.Fields;

using System;

/// <summary>
/// Type-checked path.
/// </summary>
/// <param name="Path">The path as a string.</param>
public readonly record struct GdPath(string Path) : IEquatable<string>, IComparable<string>
{
    public static implicit operator string(GdPath path)
    {
        return path.Path;
    }

    /// <inheritdoc/>
    public override string ToString()
    {
        return this.Path;
    }

    /// <inheritdoc/>
    public bool Equals(string? other)
    {
        return this.Path == other;
    }

    /// <inheritdoc/>
    public int CompareTo(string? other)
    {
        return string.CompareOrdinal(this.Path, other);
    }
}
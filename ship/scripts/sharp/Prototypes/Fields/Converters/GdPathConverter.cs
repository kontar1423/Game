// <copyright file="GdPathConverter.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Ship.Scripts.Sharp.Prototypes.Fields.Converters;

using System;
using Godot;
using YamlDotNet.Core;
using YamlDotNet.Core.Events;
using YamlDotNet.Serialization;

/// <inheritdoc />
public class GdPathConverter : IYamlTypeConverter
{
    /// <inheritdoc/>
    public bool Accepts(Type type)
    {
        return type == typeof(GdPath);
    }

    /// <inheritdoc/>
    public object ReadYaml(IParser parser, Type type, ObjectDeserializer rootDeserializer)
    {
        var path = new GdPath(parser.Consume<Scalar>().Value);
        if (!FileAccess.FileExists(path))
        {
            throw new YamlException($"Invalid path: {path}");
        }

        return path;
    }

    /// <inheritdoc/>
    public void WriteYaml(IEmitter emitter, object? value, Type type, ObjectSerializer serializer)
    {
        throw new NotImplementedException(); // this class is only used for deserialization
    }
}
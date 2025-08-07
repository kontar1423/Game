// <copyright file="PrototypeManager.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Ship.Scripts.Sharp.Prototypes;

using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Godot;
using Ship.Scripts.Sharp.Prototypes.Fields.Converters;
using YamlDotNet.Core;
using YamlDotNet.Serialization;

/// <summary>
/// The singleton responsible for managing prototypes.
/// </summary>
public partial class PrototypeManager : Node
{
    private readonly Dictionary<string, Type> prototypeDefinitions = new(StringComparer.InvariantCultureIgnoreCase);
    private readonly Dictionary<string, BasePrototype> prototypes = [];
    private IDeserializer deserializer = null!;

    /// <summary>
    /// Gets the singleton's instance.
    /// </summary>
    public static PrototypeManager Instance { get; private set; } = null!;

    /// <inheritdoc/>
    public override void _Ready()
    {
        Instance = this;
        this.Initialize();
    }

    /// <summary>
    /// Enumerates the prototypes of a type.
    /// </summary>
    /// <typeparam name="T">A prototype type.</typeparam>
    /// <returns>An array of prototypes of the defined type.</returns>
    public IEnumerable<T> EnumeratePrototypes<T>()
        where T : BasePrototype
    {
        return this.prototypes.Values.OfType<T>();
    }

    /// <summary>
    /// Tries finding the prototype.
    /// </summary>
    /// <param name="id">The prototype's id.</param>
    /// <param name="prototype">The output prototype.</param>
    /// <typeparam name="T">The type of the prototype.</typeparam>
    /// <returns>Whether the manager found a prototype with that ID.</returns>
    public bool TryIndex<T>(string id, [NotNullWhen(true)] out T? prototype)
        where T : BasePrototype
    {
        if (this.prototypes.TryGetValue(id, out var actualProto) && (actualProto.GetType() == typeof(T) || actualProto.GetType().IsSubclassOf(typeof(T))))
        {
            prototype = (T)actualProto;

            return true;
        }

        prototype = null;
        return false;
    }

    private void Initialize()
    {
        GD.Print("Initializing prototype manager...");
        this.GetPrototypeDefinitions();

        var watch = System.Diagnostics.Stopwatch.StartNew();
        this.deserializer = new DeserializerBuilder()
            .WithCaseInsensitivePropertyMatching()
            .WithTypeConverter(new GdPathConverter())
            .WithTypeDiscriminatingNodeDeserializer(
                options =>
            {
                options.AddKeyValueTypeDiscriminator<BasePrototype>("type", this.prototypeDefinitions);
            })
            .Build();
        watch.Stop();
        GD.Print($"Built prototype deserializer in {watch.ElapsedMilliseconds}ms");

        var protoFolder = DirAccess.Open("res://assets/prototypes/");

        watch.Restart();
        this.ScanFolder(protoFolder);
        watch.Stop();
        GD.Print($"Scanned {this.prototypes.Count} prototypes in {watch.ElapsedMilliseconds}ms");
    }

    private void GetPrototypeDefinitions()
    {
        IEnumerable<Type> subclasses =
            from assembly in AppDomain.CurrentDomain.GetAssemblies()
            from type in assembly.GetTypes()
            where type.IsSubclassOf(typeof(BasePrototype))
            select type;

        ImmutableList<Type> protoDefs = subclasses.ToImmutableList();
        GD.Print($"Found {protoDefs.Count} prototype definitions.");

        foreach (var protodef in protoDefs)
        {
            var newName = protodef.Name.Replace("Prototype", string.Empty, StringComparison.InvariantCultureIgnoreCase)
                .ToCamelCase();
            this.prototypeDefinitions.Add(newName, protodef);
        }
    }

    private void ScanFolder(DirAccess dir)
    {
        var files = dir.GetFiles();
        foreach (var file in files)
        {
            if (!file.EndsWith(".yml"))
            {
                GD.PushWarning($"Found {file} in prototype subfolder, skipping...");
                continue;
            }

            this.ScanFile(FileAccess.Open($"{dir.GetCurrentDir()}/{file}", FileAccess.ModeFlags.Read));
        }

        var dirs = dir.GetDirectories();
        foreach (var childDir in dirs)
        {
            this.ScanFolder(DirAccess.Open($"{dir.GetCurrentDir()}/{childDir}"));
        }
    }

    private void ScanFile(FileAccess file)
    {
        var text = file.GetAsText(true);
        try
        {
            var protos = this.deserializer.Deserialize<List<BasePrototype>>(text);
            foreach (var proto in protos.Where(proto => !this.prototypes.TryAdd(proto.ID, proto)))
            {
                throw new YamlException($"Duplicate prototype: {proto.ID}");
            }
        }
        catch (Exception e)
        {
            GD.PushError($"Failed to parse prototype {file.GetPath()}: {e}");
        }
    }
}
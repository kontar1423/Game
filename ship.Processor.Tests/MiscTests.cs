// <copyright file="MiscTests.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Ship.Processor.Tests;

using NUnit.Framework;

/// <summary>
/// Miscellaneous tests covering a broad range of topics.
/// </summary>
internal class MiscTests : CpuAsmTest
{
    /// <summary>
    /// Tests that labels work.
    /// </summary>
    [Test]
    public void LabelLoop()
    {
        this.CompileLoadAndStep(
            [
            "loop:",
            "ADD A, 1",
            "IFN A, 10",
            "   SET PC, loop"
        ],
            30);

        Assert.That(this.Processor.Registers[0], Is.EqualTo(10));
    }
}
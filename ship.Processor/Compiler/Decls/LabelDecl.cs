// <copyright file="LabelDecl.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Ship.Processor.Compiler.Decls;

/// <inheritdoc />
public record LabelDecl(int LineNumber, string LabelName, ushort? Position) : OperationDecl(LineNumber);
// Rnd: Random Value Generators for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2021

using System;
using System.Security.Cryptography;

namespace RndF;

/// <summary>
/// Default random number generator, using <see cref="RandomNumberGenerator"/>.
/// </summary>
public sealed class DefaultRng : IRng
{
	/// <inheritdoc/>
	public byte[] GetBytes(int length) =>
		RandomNumberGenerator.GetBytes(length);

	/// <inheritdoc/>
	public void Fill(Span<byte> buffer) =>
		RandomNumberGenerator.Fill(buffer);
}

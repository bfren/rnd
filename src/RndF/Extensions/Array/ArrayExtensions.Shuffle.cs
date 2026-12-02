// Rnd: Random Value Generators for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2021

using System;

namespace RndF;

public static partial class ArrayExtensions
{
	/// <summary>
	/// Copy an array and shuffle the copy, leaving the original unchanged.
	/// </summary>
	/// <remarks>
	/// Arrays with fewer than two elements are returned as they are, not copied.
	/// </remarks>
	/// <typeparam name="T">Element type.</typeparam>
	/// <param name="this">Array to shuffle.</param>
	/// <returns>
	/// A shuffled copy of <paramref name="this"/>, <paramref name="this"/> itself when it has fewer than two
	/// elements, or an empty array when it is <see langword="null"/>.
	/// </returns>
	public static T[] Shuffle<T>(this T[] @this)
	{
		// Return empty list for null
		if (@this is null)
		{
			return [];
		}

		// If the array contains fewer than two elements, return the original
		if (@this.Length < 2)
		{
			return @this;
		}

		// Copy to new array so the original is not affected
		T[] shuffled = [.. @this];
		ShuffleInPlace(shuffled.AsSpan());

		// Original array remains the same
		return shuffled;
	}

	/// <summary>
	/// Fisher-Yates shuffle using <see cref="Rnd.Generator"/>.
	/// </summary>
	/// <typeparam name="T">Object type.</typeparam>
	/// <param name="items">Items to shuffle.</param>
	internal static void ShuffleInPlace<T>(Span<T> items)
	{
		for (var i = items.Length - 1; i > 0; i--)
		{
			var j = Rnd.NumberF.GetInRange(0, i);
			(items[i], items[j]) = (items[j], items[i]);
		}
	}
}

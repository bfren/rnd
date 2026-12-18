// Rnd: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2021

using System.Numerics;

namespace RndF;

internal static partial class Helpers
{
	internal static void CheckBounds<T>(
		Func<T> generate,
		T minimumInclusive,
		T maximumInclusive,
		int iterations = 100000
	)
		where T : INumber<T>
	{
		// Arrange

		// Act
		var result = Rnd.For(iterations, () => generate());

		// Assert
		CoversRange(result, minimumInclusive, maximumInclusive);
	}

	internal static void CheckBounds<T>(
		Func<T> generate,
		Func<T, T> generateWithMax,
		int iterations = 100000
	)
		where T : INumber<T>
	{
		// Arrange
		T max;
		do
		{
			max = generate();
		}
		while (max == T.Zero); // the maximum must be more than 0

		// Act
		var result = Rnd.For(iterations, () => generateWithMax(max));

		// Assert
		CoversRange(result, T.Zero, max);
	}

	internal static void CheckBounds<T>(
		Func<T> generate,
		Func<T, T, T> generateWithinBounds,
		int iterations = 100000
	)
		where T : INumber<T>
	{
		// Arrange
		T v0, v1;
		do
		{
			(v0, v1) = (generate(), generate());
		}
		while (v0 == v1); // the maximum must be more than the minimum

		var (min, max) = (v0 < v1) switch
		{
			true =>
				(v0, v1),

			false =>
				(v1, v0)
		};

		// Act
		var result = Rnd.For(iterations, () => generateWithinBounds(min, max));

		// Assert
		CoversRange(result, min, max);
	}

	// Every value is in the range, and some are in the first and last hundredth of it
	private static void CoversRange<T>(T[] values, T min, T max)
		where T : INumber<T>
	{
		var margin = (max - min) / T.CreateChecked(100);
		Assert.InRange(values.Min()!, min, min + margin);
		Assert.InRange(values.Max()!, max - margin, max);
	}
}

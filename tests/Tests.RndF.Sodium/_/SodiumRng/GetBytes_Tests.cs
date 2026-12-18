// Rnd: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2021

namespace RndF.Sodium.SodiumRng_Tests;

public class GetBytes_Tests
{
	[Fact]
	public void returns_byte_array_of_requested_length()
	{
		// Arrange
		var rng = new SodiumRng();
		var length = 16;

		// Act
		var result = rng.GetBytes(length);

		// Assert
		Assert.Equal(length, result.Length);
	}

	[Theory]
	[InlineData(1)]
	[InlineData(4)]
	[InlineData(8)]
	[InlineData(32)]
	[InlineData(64)]
	public void returns_byte_array_of_correct_length_for_various_sizes(int length)
	{
		// Arrange
		var rng = new SodiumRng();

		// Act
		var result = rng.GetBytes(length);

		// Assert
		Assert.Equal(length, result.Length);
	}

	[Fact]
	public void returns_different_bytes_each_time()
	{
		// Arrange
		var rng = new SodiumRng();
		var iterations = 100;

		// Act
		var result = Rnd.For(iterations, () => rng.GetBytes(8))
			.Select(Convert.ToHexString).Distinct().Count();

		// Assert
		Assert.Equal(iterations, result);
	}
}

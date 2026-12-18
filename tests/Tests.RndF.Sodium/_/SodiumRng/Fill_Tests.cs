// Rnd: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2021

namespace RndF.Sodium.SodiumRng_Tests;

public class Fill_Tests
{
	[Fact]
	public void fills_buffer_with_different_bytes_each_time()
	{
		// Arrange
		var rng = new SodiumRng();
		var iterations = 100;

		// Act
		var result = Rnd.For(iterations, () =>
		{
			var buffer = new byte[8];
			rng.Fill(buffer);
			return Convert.ToHexString(buffer);
		}).Distinct().Count();

		// Assert
		Assert.Equal(iterations, result);
	}
}

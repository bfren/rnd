// Rnd: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2021

namespace RndF.Rnd_Tests.TimeF_Tests;

public class Get_Tests
{
	[Fact]
	public void Covers_The_Whole_Day()
	{
		// Arrange
		var iterations = 100000;

		// Act
		var result = Rnd.For(iterations, Rnd.TimeF.Get);

		// Assert
		Assert.True(result.Min() < new TimeOnly(0, 10));
		Assert.True(result.Max() > new TimeOnly(23, 50));
	}

	[Fact]
	public void Returns_Whole_Milliseconds()
	{
		// Arrange
		var iterations = 100000;

		// Act
		var result = Rnd.For(iterations, Rnd.TimeF.Get);

		// Assert
		Assert.All(result, x => Assert.Equal(0, x.Ticks % TimeSpan.TicksPerMillisecond));
	}
}

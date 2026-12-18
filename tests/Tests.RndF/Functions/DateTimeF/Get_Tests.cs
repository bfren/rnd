// Rnd: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2021

namespace RndF.Rnd_Tests.DateTimeF_Tests;

public class Get_Tests
{
	[Fact]
	public void Covers_The_Whole_Range_Of_Dates_And_Times()
	{
		// Arrange
		var iterations = 100000;

		// Act
		var result = Rnd.For(iterations, Rnd.DateTimeF.Get);

		// Assert
		Assert.InRange(result.Min().Year, 1, 100);
		Assert.InRange(result.Max().Year, 9900, 9999);
		Assert.True(result.Min(x => x.TimeOfDay) < new TimeSpan(0, 10, 0));
		Assert.True(result.Max(x => x.TimeOfDay) > new TimeSpan(23, 50, 0));
	}

	[Fact]
	public void Returns_Whole_Milliseconds()
	{
		// Arrange
		var iterations = 100000;

		// Act
		var result = Rnd.For(iterations, Rnd.DateTimeF.Get);

		// Assert
		Assert.All(result, x => Assert.Equal(0, x.Ticks % TimeSpan.TicksPerMillisecond));
	}

	[Fact]
	public void Returns_The_31st_As_Often_As_The_Calendar()
	{
		// Arrange
		var iterations = 100000;

		// Act
		var result = Rnd.For(iterations, () => Rnd.DateTimeF.Get().Day).Count(d => d == 31);

		// Assert - 7 days in every 365.2425 are the 31st, so expect about 1,917 (standard deviation about 44)
		Assert.InRange(result, 1500, 2300);
	}

	[Fact]
	public void Returns_UTC()
	{
		// Arrange

		// Act
		var result = Rnd.DateTimeF.Get();

		// Assert
		Assert.Equal(DateTimeKind.Utc, result.Kind);
	}

	[Fact]
	public void generates_variety_of_months()
	{
		// Arrange
		var iterations = 100000;

		// Act
		var result = Rnd.For(iterations, () => Rnd.DateTimeF.Get().Month)
			.Distinct();

		// Assert - should cover all 12 months
		Assert.Equal(12, result.Count());
	}
}

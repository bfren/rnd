// Rnd: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2021

namespace RndF.Rnd_Tests;

public class Int64_Tests
{
	[Fact]
	public void Returns_Value_In_Range() =>
		Helpers.CheckBounds(() => Rnd.Int64, 10000, 19999);

	[Fact]
	public void Lng_Returns_Same_Range() =>
		Helpers.CheckBounds(() => Rnd.Lng, 10000, 19999);
}

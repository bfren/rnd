// Rnd: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2021

namespace RndF.Rnd_Tests;

public class Single_Tests
{
	[Fact]
	public void Returns_Value_In_Range() =>
		Helpers.CheckBounds(() => Rnd.Single, 10000, 19999);

	[Fact]
	public void Flt_Returns_Same_Range() =>
		Helpers.CheckBounds(() => Rnd.Flt, 10000, 19999);
}

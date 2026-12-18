// Rnd: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2021

namespace RndF.Rnd_Tests;

public class UInt32_Tests
{
	[Fact]
	public void Returns_Value_In_Range() =>
		Helpers.CheckBounds(() => Rnd.UInt32, 10000u, 19999u);
}

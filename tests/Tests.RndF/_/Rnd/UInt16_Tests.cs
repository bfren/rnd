// Rnd: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2021

namespace RndF.Rnd_Tests;

public class UInt16_Tests
{
	[Fact]
	public void Returns_Value_In_Range() =>
		Helpers.CheckBounds(() => Rnd.UInt16, 10000, 19999);
}

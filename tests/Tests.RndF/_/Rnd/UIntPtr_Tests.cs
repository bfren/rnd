// Rnd: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2021

namespace RndF.Rnd_Tests;

public class UIntPtr_Tests
{
	[Fact]
	public void Returns_Value_In_Range() =>
		Helpers.CheckBounds(() => Rnd.UIntPtr, (nuint)10000, (nuint)19999);
}

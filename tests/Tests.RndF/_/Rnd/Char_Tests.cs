// Rnd: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2021

namespace RndF.Rnd_Tests;

public class Char_Tests
{
	[Fact]
	public void char_returns_char_in_valid_range() =>
		Helpers.CheckBounds(() => Rnd.Char, '0', 'z');
}

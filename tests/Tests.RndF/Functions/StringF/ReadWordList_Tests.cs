// Rnd: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2021

namespace RndF.Rnd_Tests.StringF_Tests;

public class ReadWordList_Tests
{
	[Fact]
	public void file_is_not_embedded__throws_InvalidOperationException()
	{
		// Arrange
		var fileName = Rnd.Str;

		// Act
		var action = () => Rnd.StringF.ReadWordList(fileName);

		// Assert
		var ex = Assert.Throws<InvalidOperationException>(action);
		Assert.Contains(fileName, ex.Message);
	}
}

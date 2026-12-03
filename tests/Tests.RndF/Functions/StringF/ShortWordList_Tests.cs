// Rnd: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2021

using System.Security.Cryptography;
using System.Text;

namespace RndF.Rnd_Tests.StringF_Tests;

public class ShortWordList_Tests
{
	public static string ShortWordListHash { get; } = "vfU56xafgYeDBBWYcvGcjd4izEn8nJaItRXsSmd8tjU=";

	[Fact]
	public void file_has_correct_hash()
	{
		// Arrange
		var list = Rnd.StringF.ReadWordList("eff-short-word-list.txt").ReplaceLineEndings(string.Empty);
		var bytes = Encoding.UTF8.GetBytes(list);
		var expected = Convert.FromBase64String(ShortWordListHash);

		// Act
		var result = SHA256.HashData(bytes);

		// Assert
		Assert.Equal(expected, result);
	}

	[Fact]
	public void returns_correct_list()
	{
		// Arrange
		var shortList = Rnd.StringF.ReadWordList("eff-short-word-list.txt");
		var list = from w in shortList.Split(',')
				   select w.Trim();

		// Act
		var result = Rnd.StringF.ShortWordList.Value;

		// Assert
		Assert.Equal(list, result);
	}

	[Fact]
	public void contains_only_unique_lowercase_words()
	{
		// Arrange
		var list = Rnd.StringF.ShortWordList.Value;

		// Act
		var invalid = list.Where(w => !w.All(char.IsAsciiLetterLower));

		// Assert
		Assert.Empty(invalid);
		Assert.Equal(list.Length, list.Distinct().Count());
	}
}

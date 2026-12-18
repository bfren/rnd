// Rnd: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2021

using System.Security.Cryptography;
using System.Text;

namespace RndF.Rnd_Tests.StringF_Tests;

public class ShortWordList_Tests
{
	public static string ShortWordListHash { get; } = "5bCGZLgfg5HR8Prb3skf1fSzjGcgOKAgdZ347atjy+0=";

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

	[Fact]
	public void words_have_unique_three_character_prefixes()
	{
		// Arrange
		var list = Rnd.StringF.ShortWordList.Value;

		// Act
		var clashes = list.GroupBy(w => w[..3]).Where(g => g.Count() > 1).Select(g => string.Join('/', g));

		// Assert
		Assert.Empty(clashes);
	}
}

// Rnd: Random Value Generators for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2021

using System;
using System.Collections.Immutable;
using System.IO;

namespace RndF;

public static partial class Rnd
{
	public static partial class StringF
	{
		/// <summary>
		/// Modified (i.e. with British spellings) form of EFF's Short Word List,
		/// with unique three-character prefixes.
		/// </summary>
		/// <remarks>
		/// See https://www.eff.org/deeplinks/2016/07/new-wordlists-random-passphrases.
		/// </remarks>
		public static readonly Lazy<ImmutableArray<string>> ShortWordList = new(
			() => GetWordList(ReadWordList("eff-short-word-list.txt"))
		);

		/// <summary>
		/// Modified (i.e. with British spellings) form of EFF's Long Word List,
		/// with higher entropy for use with fewer words.
		/// </summary>
		/// <remarks>
		/// See https://www.eff.org/deeplinks/2016/07/new-wordlists-random-passphrases.
		/// </remarks>
		public static readonly Lazy<ImmutableArray<string>> LongWordList = new(
			() => GetWordList(ReadWordList("eff-long-word-list.txt"))
		);

		/// <summary>
		/// Read a word list embedded in this assembly.
		/// </summary>
		/// <param name="fileName">Name of the embedded word list file, e.g. eff-long-word-list.txt.</param>
		/// <returns>Contents of the word list file.</returns>
		/// <exception cref="InvalidOperationException">No word list called <paramref name="fileName"/> is embedded.</exception>
		internal static string ReadWordList(string fileName)
		{
			using var stream = typeof(Rnd).Assembly.GetManifestResourceStream(fileName)
				?? throw new InvalidOperationException($"Word list '{fileName}' is not embedded.");
			using var reader = new StreamReader(stream);
			return reader.ReadToEnd();
		}

		/// <summary>
		/// Split a comma-separated string into an array of trimmed, non-empty words.
		/// </summary>
		/// <param name="input">Comma-separated words.</param>
		/// <returns>Array of words, or an empty array when <paramref name="input"/> is <see langword="null"/> or white space.</returns>
		internal static ImmutableArray<string> GetWordList(string input)
		{
			// Return empty array
			if (string.IsNullOrWhiteSpace(input))
			{
				return [];
			}

			// Split the input string into a list of words
			return [.. input.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)];
		}
	}
}

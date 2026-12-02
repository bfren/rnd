// Rnd: Random Value Generators for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2021

using System;

namespace RndF;

public static partial class Rnd
{
#pragma warning disable CA1720 // Identifier contains type name

	/// <summary>
	/// Gets a random number between <c>10000</c> and <c>19999</c> inclusive.
	/// </summary>
	/// <remarks>
	/// Use <see cref="NumberF.GetSingle()"/> for a value across the full range.
	/// </remarks>
	public static float Single =>
		NumberF.GetSingle(min: 10000f, max: 19999f);

	/// <inheritdoc cref="Single"/>
	public static float Flt =>
		Single;

	/// <summary>
	/// Gets a random number between <c>10000</c> and <c>19999</c> inclusive.
	/// </summary>
	/// <remarks>
	/// Use <see cref="NumberF.GetDouble()"/> for a value across the full range.
	/// </remarks>
	public static double Double =>
		NumberF.GetDouble(min: 10000d, max: 19999d);

	/// <summary>
	/// Gets a random integer between <c>10000</c> and <c>19999</c> inclusive.
	/// </summary>
	/// <remarks>
	/// Use <see cref="NumberF.GetInt16()"/> for a value across the full range.
	/// </remarks>
	public static short Int16 =>
		NumberF.GetInt16(min: 10000, max: 19999);

	/// <summary>
	/// Gets a random integer between <c>10000</c> and <c>19999</c> inclusive.
	/// </summary>
	/// <remarks>
	/// Use <see cref="NumberF.GetInt32()"/> for a value across the full range.
	/// </remarks>
	public static int Int32 =>
		NumberF.GetInt32(min: 10000, max: 19999);

	/// <inheritdoc cref="Int32"/>
	public static int Int =>
		Int32;

	/// <summary>
	/// Gets a random integer between <c>10000</c> and <c>19999</c> inclusive.
	/// </summary>
	/// <remarks>
	/// Use <see cref="NumberF.GetInt64()"/> for a value across the full range.
	/// </remarks>
	public static long Int64 =>
		NumberF.GetInt64(min: 10000L, max: 19999L);

	/// <inheritdoc cref="Int64"/>
	public static long Lng =>
		Int64;

	/// <summary>
	/// Gets a random integer between <c>10000</c> and <c>19999</c> inclusive.
	/// </summary>
	/// <remarks>
	/// Use <see cref="NumberF.GetInt128()"/> for a value across the full range.
	/// </remarks>
	public static Int128 Int128 =>
		NumberF.GetInt128(min: 10000L, max: 19999L);

	/// <summary>
	/// Gets a random integer between <c>10000</c> and <c>19999</c> inclusive.
	/// </summary>
	/// <remarks>
	/// Use <see cref="NumberF.GetIntPtr()"/> for a value across the full range.
	/// </remarks>
	public static nint IntPtr =>
		NumberF.GetIntPtr(min: 10000, max: 19999);

	/// <summary>
	/// Gets a random integer between <c>10000</c> and <c>19999</c> inclusive.
	/// </summary>
	/// <remarks>
	/// Use <see cref="NumberF.GetUInt16()"/> for a value across the full range.
	/// </remarks>
	public static ushort UInt16 =>
		NumberF.GetUInt16(min: 10000, max: 19999);

	/// <summary>
	/// Gets a random integer between <c>10000</c> and <c>19999</c> inclusive.
	/// </summary>
	/// <remarks>
	/// Use <see cref="NumberF.GetUInt32()"/> for a value across the full range.
	/// </remarks>
	public static uint UInt32 =>
		NumberF.GetUInt32(min: 10000u, max: 19999u);

	/// <summary>
	/// Gets a random integer between <c>10000</c> and <c>19999</c> inclusive.
	/// </summary>
	/// <remarks>
	/// Use <see cref="NumberF.GetUInt64()"/> for a value across the full range.
	/// </remarks>
	public static ulong UInt64 =>
		NumberF.GetUInt64(min: 10000UL, max: 19999UL);

	/// <summary>
	/// Gets a random integer between <c>10000</c> and <c>19999</c> inclusive.
	/// </summary>
	/// <remarks>
	/// Use <see cref="NumberF.GetUInt128()"/> for a value across the full range.
	/// </remarks>
	public static UInt128 UInt128 =>
		NumberF.GetUInt128(min: 10000, max: 19999);

	/// <summary>
	/// Gets a random integer between <c>10000</c> and <c>19999</c> inclusive.
	/// </summary>
	/// <remarks>
	/// Use <see cref="NumberF.GetUIntPtr()"/> for a value across the full range.
	/// </remarks>
	public static nuint UIntPtr =>
		NumberF.GetUIntPtr(min: 10000, max: 19999);

#pragma warning restore CA1720 // Identifier contains type name
}

# Rnd - Development Guidelines for Claude Code

## Project Overview

**Rnd** is a library of cryptographically secure random value generators for .NET:

- **RndF** (NuGet package `Rnd`, namespace `RndF`) - numbers, booleans, bytes, characters, dates and times, GUIDs, strings, passphrases, and array shuffling
- **RndF.Sodium** (NuGet package `Rnd.Sodium`) - an `IRng` that uses libsodium through `Sodium.Core`

Published on [NuGet](https://www.nuget.org/packages/rnd/). User documentation is in the [Wiki](https://github.com/bfren/rnd/wiki).

## Shared rules

The shared bfren .NET rules (build and test, EditorConfig, style checking, layout, culture, tests, before acting) come from the `dotnet` plugin in [bfren/dotnet](https://github.com/bfren/dotnet), turned on in `.claude/settings.json`. This file adds only what is specific to Rnd.

- The solution is `RndF.slnx`. CI calls the shared `test.yml` with `style: false`, so the build is the only style check.
- `dotnet test Test.csproj` finds no tests under Microsoft.Testing.Platform, so always use `--solution`.
- The test projects are excluded from Release builds of the solution, so run tests in Debug.
- File header: every C# file starts with the two-line `// Rnd: …` / `// Copyright (c) bfren …` header (IDE0073, an error in `src`).

## Supported .NET Versions

Rnd targets **.NET 8, 9, 10 and 11** (`net8.0;net9.0;net10.0;net11.0`, set in `src/Directory.Build.props` and `tests/Directory.Build.props`). Tests run on every target framework. `global.json` sets the test runner only and does not pin an SDK, so the installed SDK must support .NET 11.

## XML Doc Comments

Use the `xml-docs` skill. `GenerateDocumentationFile` is on for every build (`src/Directory.Build.props`), and the generated files are `bin/Debug/net10.0/RndF.xml` and `RndF.Sodium.xml`. Some behaviour is intended, not a bug. Document it, don't report it:

- The number properties on `Rnd` (`Rnd.Int`, `Rnd.Lng`, `Rnd.UInt32`, `Rnd.Double` and the rest) return values between `10000` and `19999` inclusive, not the full range. Callers (for example `Wrap.Testing.IdGenerator`) rely on these small values. The `NumberF.Get*()` methods give the full range.
- Every function draws its bytes from `Rnd.Generator` except `GuidF.Get`, which calls `Guid.NewGuid`.
- `NumberF.Get*` ranges are inclusive at both ends, and `min` must be less than `max` (and at least `0` for signed types).

## Project Structure

```
/src/
  ├── RndF/                # Main library (package Rnd)
  │   ├── Exceptions/      # Exceptions thrown by the generators
  │   ├── Extensions/      # Array extensions (Shuffle)
  │   ├── Functions/       # Rnd.BooleanF, ByteF, CharF, DateF, DateTimeF, GuidF, NumberF, StringF, TimeF
  │   ├── Properties/      # Word lists (Resources.resx; Resources.Designer.cs is generated)
  │   └── Rnd*.cs          # Rnd shortcut properties (Rnd.Int, Rnd.Str, Rnd.Guid…) and Rnd.For
  └── RndF.Sodium/         # libsodium IRng (package Rnd.Sodium)

/tests/
  ├── Tests.RndF/
  └── Tests.RndF.Sodium/
```

## Key Implementation Notes

### Random Generation

- **One source of bytes**: `Rnd.Generator` (an `IRng`, default `DefaultRng` using `RandomNumberGenerator`) supplies every random byte. Implement `IRng.Fill(Span<byte>)` to avoid an allocation per call.
- **Integers**: `NumberF.GetInRange` draws uniformly without modulo bias. Public `NumberF.Get*` methods check their arguments and then call it.
- **Floating point**: `NumberF.Get()` returns `0` to `1` inclusive and the `GetSingle`/`GetDouble` methods scale it.
- **Shortcut properties**: the `Rnd` properties (`Rnd.Int`, `Rnd.Str`, `Rnd.Pass`…) are for tests and keep values small and readable.

### Testing

- `Using Include="Xunit"` and implicit usings are set in `tests/Directory.Build.props`
- `Helpers` (e.g. `Helpers.CheckBounds`, `Helpers.MaximumLessThanMinimum`) holds the shared assertions; use them for new number tests

## Guidelines for Changes

### When Adding Features

1. Add to the matching `Functions/<Type>F` folder, or `Rnd*.cs` for a shortcut property
2. Add corresponding tests
3. Build with `-warnaserror` and fix every warning
4. Ensure all tests pass on every target framework

### When Fixing Bugs

1. Add a test case that reproduces the bug first, and check that it fails
2. Fix the bug in the implementation
3. Verify the test passes
4. Run full test suite to check for regressions

### When Updating Dependencies

- Changes to Directory.Packages.props affect all projects
- Verify all tests pass after dependency updates

## License

MIT - Copyright (c) 2021-2026 bfren (unless otherwise stated)

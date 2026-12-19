# Rnd - Development Guidelines for Claude Code

## Project Overview

**Rnd** is a library of cryptographically secure random value generators for .NET:

- **RndF** (NuGet package `Rnd`, namespace `RndF`) - numbers, booleans, bytes, characters, dates and times, GUIDs, strings, passphrases, and array shuffling
- **RndF.Sodium** (NuGet package `Rnd.Sodium`) - an `IRng` that uses libsodium through `Sodium.Core`

Published on [NuGet](https://www.nuget.org/packages/rnd/). User documentation is in the [Wiki](https://github.com/bfren/rnd/wiki).

## Shared rules

The shared bfren .NET rules come from the `dotnet` plugin in [bfren/dotnet](https://github.com/bfren/dotnet), turned on in `.claude/settings.json`. This file adds only what is specific to Rnd.

## Supported .NET Versions

Rnd targets **.NET 8, 9, 10 and 11** (`net8.0;net9.0;net10.0;net11.0`, set in `src/Directory.Build.props` and `tests/Directory.Build.props`). Tests run on every target framework. `global.json` pins the .NET 11 SDK (11.0.100, `rollForward: latestFeature`).

## XML Doc Comments

Use the `xml-docs` skill. `GenerateDocumentationFile` is on for every build (`src/Directory.Build.props`), and the generated files are `bin/Debug/<tfm>/RndF.xml` and `RndF.Sodium.xml`, one per target framework. Some behaviour is intended, not a bug. Document it, don't report it:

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
  │   └── Rnd*.cs          # Rnd shortcut properties (Rnd.Int, Rnd.Str, Rnd.Guid…) and Rnd.For
  └── RndF.Sodium/         # libsodium IRng (package Rnd.Sodium)

/tests/
  ├── Tests.RndF/
  └── Tests.RndF.Sodium/
```

## Guidelines for Changes

Add a feature to the matching `Functions/<Type>F` folder, or `Rnd*.cs` for a shortcut property, with tests. Shortcut properties (`Rnd.Int`, `Rnd.Str`, `Rnd.Pass`…) are for tests, so keep their values small and readable.

For new number tests, use the shared assertions in `Helpers` (e.g. `Helpers.CheckBounds`, `Helpers.MaximumLessThanMinimum`).

## License

MIT - Copyright (c) 2021-2026 bfren (unless otherwise stated)

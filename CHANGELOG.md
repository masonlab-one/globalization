# Changelog

All notable changes to this project are recorded here. The format follows
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and versions follow
[Semantic Versioning](https://semver.org/spec/v2.0.0.html). From 1.0.0 on, a breaking change to the public API (tracked
in `PublicAPI.*.txt`) needs a new major version.

## [Unreleased]

### Fixed
- `tools/UpdateIso4217.cs` now keeps codes that a newer ISO 4217 list no longer carries (withdrawn currencies such as
  `ANG` and `BGN`), as the README says. Before, regenerating the table dropped them. A test runs the tool on a saved
  list.

### Changed
- A new test checks that every source file holds one type, named like the file.

### Removed
- **Breaking:** .NET 8 is no longer a target, since its support ended on 10 November 2026. The package now targets .NET 10 and 11.

## [0.1.0] - 2026-12-15

### Added
- `ComposedCulture`: a culture, an ISO 4217 currency, a short-date style and a digit grouping composed into one
  read-only, cached `CultureInfo`. Amounts show the ISO 4217 minor units, the same on every machine. The culture's own symbol where its region uses the currency, else the ISO code spaced
  from the amount. `Create` (strict), `TryCreate`, and `CreateOrDefault` for stored settings that may be stale.
- `DigitGrouping.Lakh` (12,34,567) and `DigitGrouping.Thousands` for any culture.
- `DateFormatStyle`: the culture's short date, ISO, day/month/year, month/day/year or "15 Oct 2026".
- `Iso4217`: a built-in table of current currencies and funds (list published 2024-06-25) with numeric codes, minor
  units and English names, plus later amendments (XCG, XAD); withdrawn codes are kept; works with
  `InvariantGlobalization`. `tools/UpdateIso4217.cs` regenerates it.
- `Money`: rounding to the minor unit (half away from zero by default), minor-unit conversion for payment providers,
  and invariant, culture and local formatting.
- `Digits`: Urdu, Arabic, Persian, Devanagari and other decimal digits to ASCII for parsing, and ASCII digits to a
  chosen script or the culture's native digits for display.
- `DatePatterns.LongDateWithoutWeekday`, including right-to-left cultures.
- Targets net8.0, net10.0 and net11.0; no dependencies; trim- and AOT-safe.
- Public API tracking (PublicApiAnalyzers), XML docs on every public member, Source Link, symbol packages (`.snupkg`),
  deterministic CI builds, package README and icon.

[Unreleased]: https://github.com/masonlab-one/globalization/compare/v0.1.0...HEAD
[0.1.0]: https://github.com/masonlab-one/globalization/releases/tag/v0.1.0

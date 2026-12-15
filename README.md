<p align="center"><img src="https://raw.githubusercontent.com/masonlab-one/globalization/main/assets/logo.png" alt="MasonLab" width="96"></p>

# MasonLab.Globalization

[![CI](https://github.com/masonlab-one/globalization/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/masonlab-one/globalization/actions/workflows/ci.yml)
[![NuGet](https://img.shields.io/nuget/vpre/MasonLab.Globalization?label=NuGet)](https://www.nuget.org/packages/MasonLab.Globalization)
[![NuGet downloads](https://img.shields.io/nuget/dt/MasonLab.Globalization?label=downloads)](https://www.nuget.org/packages/MasonLab.Globalization)
[![.NET](https://img.shields.io/badge/.NET-10.0%20%7C%2011.0-512BD4)](https://dotnet.microsoft.com/)
[![License: MIT OR Apache-2.0](https://img.shields.io/badge/license-MIT%20OR%20Apache--2.0-blue)](https://github.com/masonlab-one/globalization#licence)
[![Docs](https://img.shields.io/badge/docs-docs.masonlab.one-2563EB)](https://docs.masonlab.one/packages/globalization/)

Format amounts and dates the way each customer chose, with the tools .NET already has.

A multi-tenant app stores a culture, a currency and a date style per organization or per user. .NET formats with one
`CultureInfo`, and none of the built-in ones fits: `en-US` prints any amount in dollars, `en-PK` cannot show euros, and
neither groups digits in lakhs. So apps end up with hand-written formatting in every page, email and PDF.

`MasonLab.Globalization` composes the stored choices into one read-only `CultureInfo`. Pass it anywhere an
`IFormatProvider` goes and `ToString("C")`, `ToString("d")`, string interpolation, Razor and PDF renderers do the rest.

```csharp
var culture = ComposedCulture.Create("en-PK", "PKR", DateFormatStyle.DayMonthNameYear, DigitGrouping.Lakh);

string.Create(culture, $"{12345678.5m:C} on {date:d}");   // Rs1,23,45,678.50 on 15 Oct 2026
209090.7m.ToString("C", ComposedCulture.Create("en-US", "PKR"));   // PKR 209,090.70 (never $209,090.70)
1234.5m.ToString("C", ComposedCulture.Create("de-DE", "USD"));     // 1.234,50 USD
```

No dependencies. Targets .NET 10 and 11. Trim- and AOT-safe.

## Install

```sh
dotnet add package MasonLab.Globalization
```

## What's in it

| Type | What it does |
| --- | --- |
| `ComposedCulture` | Culture + currency + date style + digit grouping as one cached, read-only `CultureInfo`. |
| `Iso4217` | Built-in ISO 4217 table: is a code real, its minor units, numeric code and English name. Normalises user input. |
| `Money` | Round to the minor unit, convert to and from minor units for payment providers, format for records or readers. |
| `Digits` | Urdu, Arabic, Persian, Devanagari digits to ASCII before parsing; ASCII digits to a script for display. |
| `DatePatterns` | A culture's long date without the weekday, for history and audit lines. |

## Composing a culture

```csharp
// Strict: throws ArgumentException for an unknown culture or currency.
var culture = ComposedCulture.Create("ur-PK", "PKR");

// For settings read from a database, where a row may be stale: falls back to en-US and USD instead of throwing,
// so a page or an email still renders.
var stored = ComposedCulture.CreateOrDefault(org.Culture, org.Currency, org.DateFormat, org.Grouping);

// Or find out what was wrong.
if (!ComposedCulture.TryCreate(name, code, DateFormatStyle.Iso, DigitGrouping.Culture, out var composed)) { ... }
```

Make it ambient for a request or a message handler and everything below formats the organization's way:

```csharp
CultureInfo.CurrentCulture = ComposedCulture.CreateOrDefault(org.Culture, org.Currency, org.DateFormat);
```

The rules:

- **Symbol or code.** The culture keeps its own symbol when its region uses the currency (`en-PK` + `PKR` reads `Rs`).
  Otherwise the ISO code replaces the symbol, because the symbol would name the wrong currency, and the code is spaced
  from the amount: `PKR 209,090.70`, `1.234,50 USD`.
- **Digits after the decimal point** are the currency's ISO 4217 minor units, the same on every machine:
  `PKR 1,234.50`, `JPY 1,234`, `KWD 1,234.500`. Culture data differs here between ICU versions (some show rupees
  without paisa), so it is not used.
- **Date styles** (`DateFormatStyle`) replace the short date (`"d"`) with fixed separators: `Iso` 2026-10-15,
  `DayMonthYear` 15/10/2026, `MonthDayYear` 10/15/2026, `DayMonthNameYear` 15 Oct 2026 (month names stay the
  culture's). `Culture` keeps the culture's own.
- **Digit grouping** (`DigitGrouping`): `Lakh` groups as 1,23,45,678, common in Pakistan and India, for any culture
  (`en-PK` and `ur-PK` don't by default). `Thousands` forces 1,234,567, for example on `en-IN`.
- **One instance per combination**, cached and read-only, so calling it per request is cheap and safe across threads.

## Currencies and money

```csharp
Iso4217.IsCode("PKR");                 // true (exact spelling)
Iso4217.TryNormalize(" pkr ", out var code);   // true, "PKR": what to store from a form
Iso4217.Get("KWD").MinorUnits;         // 3
Iso4217.Get("PKR").EnglishName;        // "Pakistan Rupee"

Money.ToMinorUnits(209090.70m, "PKR");     // 20909070, what payment providers take
Money.FromMinorUnits(20909070, "PKR");     // 209090.70
Money.Round(2.345m, "PKR");                // 2.35 (half away from zero; pass MidpointRounding to change)

Money.FormatInvariant(209090.7m, "PKR");   // "209,090.70 PKR": logs, audit trails, exports, the same in every culture
Money.Format(209090.7m, "PKR", deDE);      // "209.090,70 PKR": statements that list several currencies
Money.FormatLocal(209090.7m, "PKR", enGB); // "PKR 209,090.70": as the reader's pages show it
```

An unknown code throws `ArgumentException` rather than silently assuming two decimals.

Composed cultures and `Money` use the same ISO 4217 minor units, so what a page shows, what a record states and what
a payment provider receives always agree.

**Works without culture data.** The ISO table is built into the package, so `Iso4217` and `Money.FormatInvariant`
work with `InvariantGlobalization` on (common in containers and native AOT), where .NET has no region data.
`ComposedCulture.CreateOrDefault` falls back to the invariant culture there: `PKR 1,234.50`.

## Urdu, Arabic and Persian digits

.NET always formats with ASCII digits, and `decimal.Parse` rejects `۱۲۳` typed on an Urdu or Persian phone keyboard.

```csharp
decimal.Parse(Digits.ToAscii("۲۰۹۰۹۰.۷۰"), CultureInfo.InvariantCulture);   // 209090.70

Digits.ToScript("Rs1,23,45,678.50", Digits.ExtendedArabicIndicZero);   // Rs۱,۲۳,۴۵,۶۷۸.۵۰
Digits.ToNative("123", CultureInfo.GetCultureInfo("ar-SA"));           // the culture's native digits
```

`ToAscii` converts any Unicode decimal digit. `ToScript` takes the zero of the script you want
(`ExtendedArabicIndicZero` for Urdu and Persian, `ArabicIndicZero`, `DevanagariZero`, or any other).

## Dates without the weekday

```csharp
var urdu = CultureInfo.GetCultureInfo("ur-PK");
date.ToString(DatePatterns.LongDateWithoutWeekday(urdu), urdu);   // 15 اکتوبر، 2026
// en-US: October 15, 2026 · en-GB: 15 October 2026
```

## Culture data

Culture strings come from ICU on Linux, macOS and Windows 10+, and change a little between ICU versions. The
package adds its own rules (the spaced code, date styles, grouping) on top and keeps everything else as the culture
has it.

The ISO 4217 table records the date of the list it was built from in `Iso4217.ListPublished`, plus the codes ISO
added since (such as `XCG`, the Caribbean guilder). New currencies arrive with package updates. Withdrawn codes (such as
`ANG` and `BGN`) stay in the table, so amounts stored in them still round and format.

## Licence

Licensed under either of [MIT](https://github.com/masonlab-one/globalization/blob/main/LICENSE-MIT) or
[Apache-2.0](https://github.com/masonlab-one/globalization/blob/main/LICENSE-APACHE), at your option.

## Contributing

See [CONTRIBUTING.md](https://github.com/masonlab-one/globalization/blob/main/CONTRIBUTING.md). Security issues:
[SECURITY.md](https://github.com/masonlab-one/globalization/blob/main/SECURITY.md).

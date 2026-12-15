# Architecture

_Step 7 of 9 in the [reading order](README.md#reading-order)._

The package is a single project with no folders and no dependencies beyond the .NET base library. Everything is
static and thread-safe.

```mermaid
flowchart LR
    CC["ComposedCulture<br/>Create / TryCreate / CreateOrDefault"]
    ISO["Iso4217<br/>(built-in table)"]
    DATA["Iso4217.Data<br/>(generated)"]
    CUR["Iso4217Currency"]
    M["Money"]
    D["Digits"]
    DP["DatePatterns"]
    DFS["DateFormatStyle"]
    DG["DigitGrouping"]
    TOOL["tools/UpdateIso4217.cs"]

    CC --> ISO
    CC --> DFS
    CC --> DG
    M --> ISO
    M -->|FormatLocal| CC
    ISO --> DATA
    ISO --> CUR
    TOOL -.->|regenerates| DATA
    CC -->|".NET culture data (ICU)"| NET[(CultureInfo, RegionInfo)]
    DP --> NET
    D --> NET
```

## Types

| Type | Role |
| --- | --- |
| `ComposedCulture` | Builds and caches read-only cultures from culture name, currency, date style and grouping. |
| `DateFormatStyle` | `Culture`, `Iso`, `DayMonthYear`, `MonthDayYear`, `DayMonthNameYear`. |
| `DigitGrouping` | `Culture`, `Thousands`, `Lakh`. |
| `Iso4217` | Lookup over the built-in ISO 4217 table: `IsCode`, `TryGet`, `Get`, `TryNormalize`, `MinorUnits`, `All`. |
| `Iso4217Currency` | One row: code, numeric code, minor units, English name. |
| `Money` | `Round`, `ToMinorUnits`, `FromMinorUnits`, `FormatInvariant`, `Format`, `FormatLocal`. |
| `Digits` | `ToAscii`, `ToScript`, `ToNative`, and the zero characters of common scripts. |
| `DatePatterns` | `LongDateWithoutWeekday(culture)`. |

## Design rules

- **Use .NET's formatting, don't replace it.** The output is a `CultureInfo`, so `ToString("C")`, interpolation, Razor
  and PDF libraries work unchanged.
- **One source of minor units.** Composed cultures and `Money` both read ISO 4217 from the built-in table, never from
  ICU, so a page, a record and a payment provider agree on every machine.
- **Works without culture data.** The table is compiled in, so `Iso4217` and `Money.FormatInvariant` work with
  `InvariantGlobalization` on.
- **Strict and lenient entry points.** `Create` throws on bad input; `TryCreate` reports it; `CreateOrDefault` falls
  back, for settings read from a database where a row may be stale.

---

<!-- nav -->
- Previous: [Format dates without the weekday](flows/date-without-weekday.md)
- [Documentation home](README.md)
- Next: [Update the ISO 4217 table](flows/update-iso4217.md)

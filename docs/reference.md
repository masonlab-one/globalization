# API reference

_Step 7 of 8 in the [reading order](README.md#reading-order)._

Every public type in the package and the behaviour you can rely on. For how each piece works step by step, follow the
links to the flow pages.

## Types you use

| Type | What it does |
| --- | --- |
| `ComposedCulture` | `Create`, `TryCreate` and `CreateOrDefault` build a read-only, cached `CultureInfo` from a culture name, a currency, a date style and a digit grouping. `IsKnownCulture(name)` checks a name. See [Compose a culture](flows/compose-culture.md). |
| `DateFormatStyle` | `Culture`, `Iso`, `DayMonthYear`, `MonthDayYear`, `DayMonthNameYear`: the short date pattern a composed culture uses. |
| `DigitGrouping` | `Culture`, `Thousands`, `Lakh`: how a composed culture groups digits. |
| `Iso4217` | The built-in currency table: `IsCode`, `TryGet`, `Get`, `TryNormalize`, `MinorUnits`, `All`, `ListPublished`. See [Look up a currency](flows/look-up-currency.md). |
| `Iso4217Currency` | One currency: `Code`, `Number`, `MinorUnits`, `EnglishName`, `IsFund`. |
| `Money` | `Round`, `ToMinorUnits`, `FromMinorUnits`, `FormatInvariant`, `Format`, `FormatLocal`. See [Handle money](flows/handle-money.md). |
| `Digits` | `ToAscii`, `ToScript`, `ToNative`, and the zero characters of common scripts. See [Convert digits](flows/convert-digits.md). |
| `DatePatterns` | `LongDateWithoutWeekday(culture)`. See [Dates without the weekday](flows/date-without-weekday.md). |

`ComposedCulture.DefaultCultureName` (`en-US`) and `DefaultCurrency` (`USD`) are the fallbacks `CreateOrDefault` uses.

## Strict, lenient and fallback calls

| You have | Use | Bad input |
| --- | --- | --- |
| Values from your code | `Create`, `Iso4217.Get`, `Money.*` | throws `ArgumentException` |
| User input to validate | `TryCreate`, `Iso4217.TryGet`, `Iso4217.TryNormalize`, `IsKnownCulture` | returns `false` |
| Settings read from a database, where a row may be stale | `CreateOrDefault` | falls back to `en-US` and `USD` |

## Behaviour you can rely on

- **It is still .NET formatting.** The result is a `CultureInfo`, so `ToString("C")`, string interpolation, Razor and
  PDF libraries work unchanged.
- **One source of decimals.** Composed cultures and `Money` read minor units from the built-in ISO 4217 table, never
  from the operating system, so a page, a stored amount and a payment provider agree on every machine.
- **Works without culture data.** `Iso4217`, `Money.FormatInvariant` and `Digits.ToAscii` work with
  `InvariantGlobalization` on (containers, Native AOT).
- **Withdrawn currencies stay.** Codes ISO has withdrawn (such as `ANG` and `BGN`) remain in the table, so stored
  amounts in them still round and format.
- **No dependencies.** Trim- and AOT-safe.

---

<!-- nav -->
- Previous: [Format dates without the weekday](flows/date-without-weekday.md)
- [Documentation home](README.md)
- Next: [Troubleshooting and FAQ](troubleshooting.md)

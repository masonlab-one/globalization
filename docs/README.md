# MasonLab.Globalization documentation

How the package works, from first install to every flow inside it. New here? Go to
[Getting started](getting-started.md). The project [README](https://github.com/masonlab-one/globalization#readme)
has the short pitch and quick reference.

## Reading order

New to the package? Read [Getting started](getting-started.md) first. It walks the whole journey and links each
step to its flow page; every page ends with links to the previous and next page in this order.

| Step | Page | What it covers |
| --- | --- | --- |
| 1 | [Getting started](getting-started.md) | Start here: install to first end-to-end use, one step at a time, with links to each flow. |
| 2 | [Look up a currency](flows/look-up-currency.md) | `Iso4217`: validating, normalising and reading minor units. |
| 3 | [Compose a culture](flows/compose-culture.md) | `ComposedCulture`: from stored settings to one read-only `CultureInfo`. |
| 4 | [Handle money amounts](flows/handle-money.md) | `Money`: rounding, minor units for payment providers, and the three formats. |
| 5 | [Convert digits](flows/convert-digits.md) | `Digits`: Urdu, Arabic and other digits in and out. |
| 6 | [Format dates without the weekday](flows/date-without-weekday.md) | `DatePatterns.LongDateWithoutWeekday`. |
| 7 | [Architecture](architecture.md) | The types and how they depend on each other. |
| 8 | [Update the ISO 4217 table](flows/update-iso4217.md) | How the built-in currency table is regenerated. |
| 9 | [Release a version](flows/release.md) | How a tag on `main` becomes a package on nuget.org. |

How the package works, from first install to every flow inside it. New here? Go to
[Getting started](getting-started.md). The project [README](https://github.com/masonlab-one/globalization#readme)
has the short pitch and quick reference.

- **Composed culture:** a clone of a .NET culture with the currency, date style and digit grouping you chose, made
  read-only and cached.
- **Minor units:** the number of digits after the decimal point for a currency, from ISO 4217 (PKR 2, JPY 0, KWD 3).
- **Home currency:** the currency of the culture's own region (`PKR` for `en-PK`). Only it keeps the culture's symbol.

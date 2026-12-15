# Troubleshooting and FAQ

_Step 8 of 8 in the [reading order](README.md#reading-order)._

Answers to the problems people hit first. Each links to the page with the full detail.

## "ArgumentException" for a currency code

The code is not in the ISO 4217 table, or it is not written as three letters. Use `Iso4217.TryNormalize` on user input
(it trims and upper-cases) and `Iso4217.TryGet` to check a code without an exception. Precious metals (`XAU`), the SDR
(`XDR`) and test codes are left out on purpose: they are not money amounts. See
[Look up a currency](flows/look-up-currency.md).

## The currency shows the code (`USD 1,234.50`) instead of the symbol (`$`)

By design: the symbol is kept only when the currency is the home currency of the culture's region (`en-US` with `USD`,
`en-PK` with `PKR`). Elsewhere the code is clearer, because `$` alone could be any dollar. See the rules in
[Compose a culture](flows/compose-culture.md#the-rules-applied).

## Amounts show a different number of decimals on two servers

Plain `CultureInfo` takes decimals from the operating system's culture data, which differs between versions. Format
through a composed culture or `Money`, which always use the ISO 4217 minor units.

## Culture names fail in a container

With `InvariantGlobalization` on (common in containers and Native AOT), .NET has no culture data, so culture names
other than the invariant culture cannot be built. `CreateOrDefault` falls back to the invariant culture there; the
currency table, `Money.FormatInvariant` and `Digits.ToAscii` keep working. To format for a culture, turn
`InvariantGlobalization` off and install ICU in the image.

## Urdu or Arabic digits in user input break parsing

Run the input through `Digits.ToAscii` before `decimal.Parse` or `int.Parse`. See [Convert digits](flows/convert-digits.md).

## Lakh grouping (1,23,45,678) is not applied

Pass `DigitGrouping.Lakh` when composing the culture. `en-IN` already groups in lakhs; pass `DigitGrouping.Thousands`
there to get 1,234,567.

## Is a new currency available?

New codes arrive in package releases; update the package. The
[changelog](https://github.com/masonlab-one/globalization/blob/main/CHANGELOG.md) lists them.

---

<!-- nav -->
- Previous: [API reference](reference.md)
- [Documentation home](README.md)

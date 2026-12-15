# Getting started

_Step 1 of 8 in the [reading order](README.md#reading-order)._

Start here. This page takes one organization's stored settings from install to formatted amounts on a page and in a
payment request, and links each step to the page that explains it in depth. Read it top to bottom once; then use the
flow pages as reference.

## Requirements

- .NET 10 or .NET 11. No other packages.
- Culture formatting uses the operating system's culture data (ICU), which Windows, macOS and most Linux images have.
  The currency table, `Money.FormatInvariant` and `Digits.ToAscii` work without it.

## The journey

```mermaid
flowchart LR
    S1["1. Install"] --> S2["2. Validate and store settings"]
    S2 --> S3["3. Compose the culture per request"]
    S3 --> S4["4. Format on pages"]
    S4 --> S5["5. Send money to a provider"]
    S5 --> S6["6. Accept Urdu digits"]
```

## 1. Install

```bash
dotnet add package MasonLab.Globalization
```

## 2. Validate and store the organization's choices

```csharp
if (!ComposedCulture.IsKnownCulture(form.Culture)) { /* show an error */ }
if (!Iso4217.TryNormalize(form.Currency, out var currency)) { /* show an error */ }
org.Culture = form.Culture;          // "en-PK"
org.Currency = currency;             // "PKR"
org.DateFormat = DateFormatStyle.DayMonthNameYear;
org.Grouping = DigitGrouping.Lakh;
```

Details: [Look up a currency](flows/look-up-currency.md).

## 3. Compose the culture once per request

```csharp
CultureInfo.CurrentCulture = ComposedCulture.CreateOrDefault(org.Culture, org.Currency, org.DateFormat, org.Grouping);
```

`CreateOrDefault` never throws on a stale row; the result is cached. Details: [Compose a culture](flows/compose-culture.md).

## 4. Format on pages, emails and PDFs

```csharp
$"{invoice.Total:C} due {invoice.DueDate:d}"   // Rs1,23,45,678.50 due 15 Oct 2026
```

For history lines without the weekday: [Format dates without the weekday](flows/date-without-weekday.md).

## 5. Send the amount to a payment provider, and log it

```csharp
var minor = Money.ToMinorUnits(invoice.Total, org.Currency);   // what the provider takes
logger.LogInformation("Charged {Amount}", Money.FormatInvariant(invoice.Total, org.Currency));
```

Details: [Handle money amounts](flows/handle-money.md).

## 6. Accept digits typed on an Urdu keyboard

```csharp
var amount = decimal.Parse(Digits.ToAscii(input), CultureInfo.InvariantCulture);
```

Details: [Convert digits](flows/convert-digits.md).

## Where to go next

- Every public type in one place: [API reference](reference.md).

---

<!-- nav -->
- [Documentation home](README.md)
- Next: [Look up a currency](flows/look-up-currency.md)

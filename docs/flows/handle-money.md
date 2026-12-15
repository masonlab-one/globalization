# Handle money amounts

_Step 4 of 8 in the [reading order](../README.md#reading-order)._

`Money` rounds, converts and formats `decimal` amounts using the currency's ISO 4217 minor units.

## Example

The round trip of an amount through a payment provider, plus the three ways to format it.

```csharp
using System.Globalization;
using MasonLab.Globalization;

decimal total = 1499.995m;

// 1. Round to what the currency can hold before you store or charge it.
decimal rounded = Money.Round(total, "PKR");           // 1500.00
decimal yen = Money.Round(1499.5m, "JPY");             // 1500

// 2. Providers take integers in minor units (paisa, cents, fils).
long minor = Money.ToMinorUnits(rounded, "PKR");       // 150000
long fils = Money.ToMinorUnits(12.345m, "KWD");        // 12345

// 3. The webhook sends minor units back; turn them into an amount.
decimal received = Money.FromMinorUnits(minor, "PKR"); // 1500.00

// 4. Format for people and for logs.
var pk = ComposedCulture.Create("en-PK", "PKR", grouping: DigitGrouping.Lakh);
Console.WriteLine(Money.Format(received, "PKR", pk));        // 1,500.00 PKR   (culture grouping, ISO code)
Console.WriteLine(Money.FormatLocal(received, "PKR", pk));   // Rs1,500.00     (local symbol)
Console.WriteLine(Money.FormatInvariant(received, "PKR"));   // 1,500.00 PKR   (same on every machine: logs, CSV)
Console.WriteLine(Money.FormatInvariant(1499.5m, "JPY"));    // 1,500 JPY

```

## From an amount to a payment provider and back

```mermaid
sequenceDiagram
    autonumber
    participant App
    participant Money
    participant ISO as Iso4217
    participant PSP as Payment provider

    App->>Money: ToMinorUnits(209090.70, "PKR")
    Money->>ISO: MinorUnits("PKR") = 2
    Money->>Money: Round (half away from zero), multiply by 100
    Money-->>App: 20909070
    App->>PSP: amount = 20909070
    PSP-->>App: webhook, amount = 20909070
    App->>Money: FromMinorUnits(20909070, "PKR")
    Money-->>App: 209090.70
```

- `Round(amount, currency, mode)` rounds to the minor units. Default mode is `MidpointRounding.AwayFromZero`
  (2.345 PKR becomes 2.35). Pass another mode for banker's rounding.
- `ToMinorUnits` rounds first, then scales by 10 to the power of the minor units, and returns a `long`.
- `FromMinorUnits` builds the decimal with the right scale, so 20909070 PKR is exactly 209090.70.
- An unknown code throws `ArgumentException`; nothing assumes two decimals.

## Choosing a format

```mermaid
flowchart TD
    Q{"Who reads it?"} -->|"Machines, logs, audit trails, exports"| FI["FormatInvariant(amount, code)<br/>209,090.70 PKR"]
    Q -->|"A reader, in a list mixing currencies"| F["Format(amount, code, provider)<br/>209.090,70 PKR (de-DE)"]
    Q -->|"A reader, as their pages show money"| FL["FormatLocal(amount, code, culture)<br/>PKR 209,090.70 (en-GB)"]
```

| Method | Number format | Code or symbol | Same on every machine |
| --- | --- | --- | --- |
| `FormatInvariant` | invariant culture, `N` with minor units | code after the number | yes |
| `Format` | the provider's (current culture if null) | code after the number | no, follows the provider |
| `FormatLocal` | a [composed culture](compose-culture.md) for that culture and currency, `C` format | symbol for the home currency, else spaced code | no, follows the culture |

All three round to the minor units half away from zero first.

---

<!-- nav -->
- Previous: [Compose a culture](compose-culture.md)
- [Documentation home](../README.md)
- Next: [Convert digits](convert-digits.md)

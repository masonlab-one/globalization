# Handle money amounts

_Step 4 of 8 in the [reading order](../README.md#reading-order)._

`Money` rounds, converts and formats `decimal` amounts using the currency's ISO 4217 minor units.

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

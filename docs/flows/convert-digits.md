# Convert digits

_Step 5 of 9 in the [reading order](../README.md#reading-order)._

.NET parses and formats with ASCII digits only. `Digits` converts other scripts' digits in both directions, character
by character, keeping everything else.

## Parsing user input

```mermaid
sequenceDiagram
    participant User as Urdu or Persian keyboard
    participant App
    participant D as Digits
    participant NET as decimal.Parse

    User->>App: "۲۰۹۰۹۰.۷۰"
    App->>D: ToAscii(text)
    D->>D: any non-ASCII decimal digit? if not, return the same string
    D->>D: replace each with '0' + its digit value
    D-->>App: "209090.70"
    App->>NET: Parse(..., InvariantCulture)
    NET-->>App: 209090.70
```

`ToAscii` converts any Unicode decimal digit (Urdu, Arabic-Indic, Persian, Devanagari, Bengali and so on), not just a
fixed list. Separators are untouched, so parse with the culture whose separators the text uses.

## Displaying in a script

```mermaid
flowchart TD
    T["formatted ASCII text<br/>Rs1,23,45,678.50"] --> W{"Which call?"}
    W -->|"ToScript(text, zero)"| Z{"zero is a decimal digit<br/>with value 0?"}
    Z -->|no| E(["ArgumentException"])
    Z -->|yes| S["each ASCII digit d becomes zero + d"]
    W -->|"ToNative(text, culture)"| N{"culture's native zero<br/>is one non-ASCII char?"}
    N -->|no| U(["text unchanged"])
    N -->|yes| S
    S --> O(["Rs۱,۲۳,۴۵,۶۷۸.۵۰"])
```

Zero constants: `ExtendedArabicIndicZero` (`۰`, Urdu and Persian), `ArabicIndicZero` (`٠`), `DevanagariZero` (`०`).
Any other script's zero works too.

Convert only for display. Store and compute with ASCII digits.

---

<!-- nav -->
- Previous: [Handle money amounts](handle-money.md)
- [Documentation home](../README.md)
- Next: [Format dates without the weekday](date-without-weekday.md)

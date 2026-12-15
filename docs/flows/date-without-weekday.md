# Format dates without the weekday

_Step 6 of 9 in the [reading order](../README.md#reading-order)._

History lists and audit lines read better without the weekday ("15 October 2026", not "Thursday, 15 October 2026").
.NET has no such pattern, so `DatePatterns.LongDateWithoutWeekday(culture)` derives one from the culture's long date.

## Flow

```mermaid
flowchart TD
    A(["LongDateWithoutWeekday(culture)"]) --> B["read culture.DateTimeFormat.LongDatePattern"]
    B --> C["remove 'dddd' and the separators that tie it to the rest:<br/>at the start, at the end, or in the middle<br/>(spaces, commas, the Arabic comma, a full stop at the start)"]
    C --> D["trim"]
    D --> E{"anything left?"}
    E -->|yes| F(["the pattern without the weekday"])
    E -->|no| G(["the original long date pattern"])
```

| Culture | Long date | Without weekday |
| --- | --- | --- |
| `en-US` | `dddd, MMMM d, yyyy` | `MMMM d, yyyy` |
| `en-GB` | `dddd d MMMM yyyy` | `d MMMM yyyy` |
| `ur-PK` | weekday, then day, month and year with an Arabic comma | day, month, Arabic comma, year |

Patterns come from ICU and can differ slightly between versions; the method works on whatever the system provides. The
regular expression has a one-second timeout as a guard.

---

<!-- nav -->
- Previous: [Convert digits](convert-digits.md)
- [Documentation home](../README.md)
- Next: [Architecture](../architecture.md)

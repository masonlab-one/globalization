# Format dates without the weekday

_Step 6 of 8 in the [reading order](../README.md#reading-order)._

History lists and audit lines read better without the weekday ("15 October 2026", not "Thursday, 15 October 2026").
.NET has no such pattern, so `DatePatterns.LongDateWithoutWeekday(culture)` derives one from the culture's long date.

## Example

A history list that shows "15 October 2026" rather than "Thursday, 15 October 2026", in any culture.

```csharp
using System.Globalization;
using MasonLab.Globalization;

var date = new DateTime(2026, 10, 15);

foreach (var name in new[] { "en-US", "en-GB", "en-PK", "de-DE", "ur-PK" })
{
    var culture = CultureInfo.GetCultureInfo(name);
    string pattern = DatePatterns.LongDateWithoutWeekday(culture);
    Console.WriteLine($"{name}: {date.ToString(pattern, culture)}   (long date: {date.ToString("D", culture)})");
}
```

Output:

```text
en-US: October 15, 2026   (long date: Thursday, October 15, 2026)
en-GB: 15 October 2026   (long date: Thursday 15 October 2026)
en-PK: 15 October 2026   (long date: Thursday, 15 October 2026)
de-DE: 15. Oktober 2026   (long date: Donnerstag, 15. Oktober 2026)
ur-PK: 15 اکتوبر، 2026   (long date: جمعرات، 15 اکتوبر، 2026)
```

Compute the pattern once per culture (for example, once per request) and reuse it for every row.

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
- Next: [API reference](../reference.md)

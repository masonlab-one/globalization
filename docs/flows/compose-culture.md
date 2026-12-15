# Compose a culture

_Step 3 of 8 in the [reading order](../README.md#reading-order)._

How `ComposedCulture` turns a culture name, a currency code, a date style and a digit grouping into one read-only
`CultureInfo`.

## Example

A complete ASP.NET Core app that stores each organization's choices and composes the culture once per request, so
`{amount:C}` and `{date:d}` follow the organization everywhere.

```csharp
using System.Globalization;
using MasonLab.Globalization;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Per request: read the organization's settings (from your database) and set the culture for this request only.
app.Use(async (context, next) =>
{
    var org = OrgSettings.For(context);
    var culture = ComposedCulture.CreateOrDefault(org.Culture, org.Currency, org.DateFormat, org.Grouping);
    CultureInfo.CurrentCulture = culture;   // numbers, money, dates
    CultureInfo.CurrentUICulture = culture; // resource lookups
    await next();
});

app.MapGet("/invoice", () =>
{
    var total = 12345678.5m;
    var due = new DateTime(2026, 10, 15);
    return $"{total:C} due {due:d}";
});

app.Run();

public sealed record OrgSettings(string? Culture, string? Currency, DateFormatStyle DateFormat, DigitGrouping Grouping)
{
    // Stand-in for a database lookup by tenant.
    public static OrgSettings For(HttpContext context) =>
        new("en-PK", "PKR", DateFormatStyle.DayMonthNameYear, DigitGrouping.Lakh);
}
```

`GET /invoice` returns ``Rs1,23,45,678.50 due 15 Oct 2026``.

Outside a request, compose directly and pick the entry point by how much you trust the input:

```csharp
using System.Globalization;
using MasonLab.Globalization;

// Trusted values (constants, already validated): throws on a bad value.
var pk = ComposedCulture.Create("en-PK", "PKR", DateFormatStyle.DayMonthNameYear, DigitGrouping.Lakh);

// A stored row that may be stale: falls back to en-US / USD instead of failing the request.
var safe = ComposedCulture.CreateOrDefault("xx-NOPE", "PKR");

// Form input: tells you whether it worked.
if (!ComposedCulture.TryCreate("ur-PK", "pkr", DateFormatStyle.Iso, DigitGrouping.Thousands, out CultureInfo? ur))
{
    Console.WriteLine("Unknown culture or currency");
}

Console.WriteLine(1234567.891m.ToString("C", pk));    // Rs12,34,567.89
Console.WriteLine(new DateTime(2026, 10, 15).ToString("d", pk)); // 15 Oct 2026
Console.WriteLine(safe.Name);                          // en-US (fallback)
Console.WriteLine(1234567.891m.ToString("C", ur));    // Rs1,234,567.89
Console.WriteLine(new DateTime(2026, 10, 15).ToString("d", ur)); // 2026-10-15
```

## Entry points

```mermaid
flowchart TD
    C["Create(culture, currency, date, grouping)"] --> V1{"culture known?<br/>currency in ISO 4217?<br/>enums defined?"}
    V1 -->|no| X(["ArgumentException /<br/>ArgumentOutOfRangeException"])
    V1 -->|yes| G["GetOrBuild"]

    T["TryCreate(...)"] --> V2{"all valid?"}
    V2 -->|no| F(["false, culture = null"])
    V2 -->|yes| G

    D["CreateOrDefault(...)"] --> V3["unknown culture: en-US<br/>(invariant culture if no data)<br/>unknown currency: USD<br/>undefined enum: Culture"]
    V3 --> G

    G --> R(["read-only CultureInfo"])
```

Culture names are looked up among the system's **specific** cultures, ignoring case (`en-pk` finds `en-PK`).
`IsKnownCulture(name)` answers the same question but requires the exact spelling, which suits validating a form.

## Build and cache

```mermaid
sequenceDiagram
    autonumber
    participant Caller
    participant CC as ComposedCulture
    participant Cache as Cache (up to 512 entries)
    participant ISO as Iso4217

    Caller->>CC: GetOrBuild(culture, code, date, grouping)
    CC->>Cache: TryGetValue(key)
    alt cached
        Cache-->>Caller: same instance
    else not cached
        CC->>CC: clone the source culture
        CC->>ISO: MinorUnits(code)
        CC->>CC: CurrencyDecimalDigits = minor units
        alt currency is not the culture's home currency
            CC->>CC: CurrencySymbol = ISO code
            CC->>CC: spaced positive and negative patterns
        end
        opt grouping is Thousands or Lakh
            CC->>CC: number, currency and percent group sizes
        end
        opt date style is not Culture
            CC->>CC: ShortDatePattern = fixed pattern
        end
        CC->>CC: CultureInfo.ReadOnly
        alt cache has fewer than 512 entries
            CC->>Cache: GetOrAdd(key, built)
        end
        CC-->>Caller: culture
    end
```

The key is (culture name, currency code, date style, grouping). Past 512 combinations a culture is still built, just
not kept, so a bug that creates endless combinations cannot grow memory without bound.

## The rules applied

| Rule | Detail |
| --- | --- |
| **Symbol or code** | The home currency is read from `RegionInfo` of the culture's two-letter region. If it matches, the culture keeps its own symbol (`en-PK` + `PKR` = `Rs`). If not, or the culture has no country region (`en-150`), the ISO code replaces the symbol. |
| **Spacing the code** | When the code replaces a symbol, patterns that glue the symbol to the number (`$n`, `n$`) switch to their spaced versions (`USD n`, `n USD`). Already spaced patterns stay. |
| **Decimals** | Always the ISO 4217 minor units, never ICU's value, which differs between ICU versions. |
| **Lakh grouping** | Group sizes `[3, 2]`: 1,23,45,678. Applied to number, currency and percent formats. |
| **Thousands grouping** | Group sizes `[3]`: 1,234,567. Useful on `en-IN`, which groups in lakhs by default. |
| **Date styles** | Replace only the short date pattern (`"d"`). Separators are quoted, so they stay the same whatever the culture. |

| `DateFormatStyle` | Pattern | Example |
| --- | --- | --- |
| `Culture` | culture's own | varies |
| `Iso` | `yyyy-MM-dd` | 2026-10-15 |
| `DayMonthYear` | `dd/MM/yyyy` | 15/10/2026 |
| `MonthDayYear` | `MM/dd/yyyy` | 10/15/2026 |
| `DayMonthNameYear` | `d MMM yyyy` | 15 Oct 2026 (month name in the culture's language) |

## Using it per request

```mermaid
sequenceDiagram
    participant MW as Request middleware
    participant DB as Settings store
    participant CC as ComposedCulture
    participant Page as Pages, emails, PDFs

    MW->>DB: organization's culture, currency, date style, grouping
    MW->>CC: CreateOrDefault(...)
    CC-->>MW: cached culture
    MW->>MW: CultureInfo.CurrentCulture = culture
    Page->>Page: amount.ToString("C"), date.ToString("d")
```

`CreateOrDefault` is the right call here: a stale or edited row still renders, with the default culture or currency,
instead of failing the request.

---

<!-- nav -->
- Previous: [Look up a currency](look-up-currency.md)
- [Documentation home](../README.md)
- Next: [Handle money amounts](handle-money.md)

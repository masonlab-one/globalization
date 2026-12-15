# Look up a currency

_Step 2 of 8 in the [reading order](../README.md#reading-order)._

`Iso4217` answers questions about currency codes from a table compiled into the package, so it works the same on every
machine, including containers with `InvariantGlobalization` on.

## Example

Validating a currency typed into a form, then reading its details.

```csharp
using MasonLab.Globalization;

string input = " pkr ";

// Trims and upper-cases, then checks the code is in the table.
if (!Iso4217.TryNormalize(input, out var code))
{
    Console.WriteLine($"'{input}' is not an ISO 4217 currency code.");
    return;
}

Iso4217Currency pkr = Iso4217.Get(code!);                // throws for an unknown code
Console.WriteLine(pkr);                                  // PKR
Console.WriteLine($"{pkr.EnglishName}, number {pkr.Number}, {pkr.MinorUnits} minor units"); // Pakistan Rupee, number 586, 2 minor units

Console.WriteLine(Iso4217.IsCode("JPY"));                // True
Console.WriteLine(Iso4217.MinorUnits("JPY"));            // 0
Console.WriteLine(Iso4217.MinorUnits("KWD"));            // 3

if (Iso4217.TryGet("XYZ", out var unknown) is false)
{
    Console.WriteLine("XYZ is not in the table");
}

// A currency dropdown, without fund codes such as CLF or USN.
var options = Iso4217.All.Where(c => !c.IsFund).OrderBy(c => c.Code).Select(c => $"{c.Code} - {c.EnglishName}");
Console.WriteLine($"{options.Count()} currencies, list published {Iso4217.ListPublished:yyyy-MM-dd}"); // 160 currencies, list published 2024-06-25
```

## Flow

```mermaid
flowchart TD
    IN["code from code, a form or a database"] --> Q{"What do you need?"}
    Q -->|"Is it exactly a real code?"| IS["IsCode(code)<br/>3 letters, listed, exact case"]
    Q -->|"Clean up user input"| N["TryNormalize(input, out code)<br/>trim, ignore case, return the listed spelling"]
    Q -->|"Details, maybe missing"| TG["TryGet(code, out currency)<br/>ignore case"]
    Q -->|"Details, must exist"| G["Get(code)<br/>throws ArgumentException if unknown"]
    Q -->|"Decimal places"| MU["MinorUnits(code)<br/>= Get(code).MinorUnits"]
    TG --> CUR["Iso4217Currency:<br/>Code, Number, MinorUnits, EnglishName, IsFund"]
    G --> CUR
```

| Call | `"PKR"` | `" pkr "` | `"pkr"` | `"XYZ"` |
| --- | --- | --- | --- | --- |
| `IsCode` | true | false | false | false |
| `TryNormalize` | true, `PKR` | true, `PKR` | true, `PKR` | false |
| `TryGet` | found | not found | found | not found |
| `Get` | PKR | throws | PKR | throws |

Use `IsCode` to validate a stored value, and `TryNormalize` for what a user typed before you store it.

## What the table holds

- Every code in ISO 4217 "list one" that has numeric minor units: current currencies and funds.
- Codes added by amendments after the list the table was built from (for example `XCG`).
- Withdrawn codes (such as `ANG` and `BGN`) stay, so amounts already stored in them still round and format.
- Precious metals, the SDR, test codes and "no currency" are left out: they are not money amounts.

`Iso4217.ListPublished` gives the publication date of the list used. New codes arrive in package releases, listed in the
[changelog](https://github.com/masonlab-one/globalization/blob/main/CHANGELOG.md).

---

<!-- nav -->
- Previous: [Getting started](../getting-started.md)
- [Documentation home](../README.md)
- Next: [Compose a culture](compose-culture.md)

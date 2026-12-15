# Look up a currency

_Step 2 of 8 in the [reading order](../README.md#reading-order)._

`Iso4217` answers questions about currency codes from a table compiled into the package, so it works the same on every
machine, including containers with `InvariantGlobalization` on.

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

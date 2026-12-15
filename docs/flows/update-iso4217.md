# Update the ISO 4217 table

_Step 8 of 9 in the [reading order](../README.md#reading-order)._

The currency table is generated C#, so the package needs no data file and works without culture data. A maintainer
regenerates it when ISO publishes a new list.

## Flow

```mermaid
sequenceDiagram
    autonumber
    actor M as Maintainer
    participant Tool as tools/UpdateIso4217.cs
    participant SIX as ISO 4217 maintenance agency
    participant File as Iso4217.Data.cs

    M->>Tool: dotnet run tools/UpdateIso4217.cs [list-one.xml]
    alt no argument
        Tool->>SIX: download list one (XML)
    else saved copy
        Tool->>Tool: read the file
    end
    Tool->>Tool: read the publication date
    Tool->>Tool: keep entries with numeric minor units, one row per code
    Tool->>Tool: add amendments the list does not carry yet
    Tool->>File: write the table (code, number, minor units, name, fund flag) and the published date
    M->>M: dotnet test, review the diff, add a CHANGELOG line
```

## Rules

- **One row per code.** The list repeats a currency for each country that uses it.
- **Money only.** Entries without numeric minor units (gold, silver, SDR, test codes, "no currency") are skipped.
- **Amendments overlay.** Codes ISO added after the list was published are listed in the tool with their amendment
  number. An overlay entry is skipped once the list itself contains the code, so it can stay until the next clean-up.
- **Withdrawn codes.** The tool writes only what the list (plus the overlay) contains. A code ISO has withdrawn but
  still lists during its transition period stays; once a newer list drops it, add it to the overlay before
  regenerating, or it disappears from the table. Check the diff for removed rows.
- Run it from the repository root with the .NET 10 SDK or later (file-based `dotnet run`).

New currencies reach users through a package release; see [Release a version](release.md).

---

<!-- nav -->
- Previous: [Architecture](../architecture.md)
- [Documentation home](../README.md)
- Next: [Release a version](release.md)

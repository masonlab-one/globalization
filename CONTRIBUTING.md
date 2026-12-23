# Contributing

Thanks for helping. A few rules keep the package small and dependable:

1. **No dependencies.** The package depends only on the .NET base library and must stay trim- and AOT-safe. Open an
   issue before adding a dependency.
2. **Tests first.** Every behaviour change comes with a test in `tests/`, run on every target framework. Behaviour that
   must hold without culture data goes in `tests/MasonLab.Globalization.InvariantTests`, which runs with
   `InvariantGlobalization` on.
3. **Culture data varies.** Culture strings come from ICU (CLDR) and change between ICU versions. Where a test checks a
   culture's own format, compare with what the culture itself produces rather than a hard-coded string, unless the
   behaviour under test is ours (a spaced code, a date style, a grouping).
4. **Public API.** The public surface is tracked in `src/MasonLab.Globalization/PublicAPI.Shipped.txt` and
   `PublicAPI.Unshipped.txt`. A build fails if you add, change or remove a public member without updating them (run
   `dotnet format analyzers src/MasonLab.Globalization --diagnostics RS0016` to add new entries). Removing or changing a
   shipped entry is a breaking change.
5. **Changelog.** Add a line under `[Unreleased]` in `CHANGELOG.md`.
6. **Link the issue.** Write `For #16` on its own line in the pull request, not `Fixes #16`: an issue closes when the
   release with its fix is published, not at merge.

No contributor licence agreement is needed: contributions are accepted under the project's MIT OR Apache-2.0 licence.

## Updating the ISO 4217 table

`src/MasonLab.Globalization/Iso4217.Data.cs` is generated; don't edit it by hand. Download "List one" (current
currency and funds) from the [ISO 4217 maintenance agency](https://www.six-group.com/en/products-services/financial-information/data-standards.html),
then run from the repository root:

```sh
dotnet run tools/UpdateIso4217.cs -- path/to/list-one.xml
```

Run the tests, and note the new list date and any added or withdrawn codes in `CHANGELOG.md`.

## Reporting security issues

See [SECURITY.md](SECURITY.md). Please don't open a public issue.

## Build and test

You need the .NET 11 SDK (it builds the .NET 10 target too).

```sh
dotnet test
```

The build treats warnings as errors, and `dotnet format --verify-no-changes` must be clean.

## Releasing (maintainers)

The full release flow, with the checks each step runs, is in [RELEASING.md](https://github.com/masonlab-one/globalization/blob/main/RELEASING.md).

1. Move every line from `PublicAPI.Unshipped.txt` into `PublicAPI.Shipped.txt` (keep the `#nullable enable` header in
   both). Previews before 1.0.0 may keep them unshipped.
2. Rename `[Unreleased]` in `CHANGELOG.md` to the new version and date, and add a fresh `[Unreleased]` section.
3. Merge to `main`, then create a release with a tag `vX.Y.Z` on `main`. The `release` workflow tests and packs,
   then publishes to nuget.org after the `nuget` environment approval.

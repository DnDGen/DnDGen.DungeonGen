# Quickstart: Validating the Change

Run from the repository root. Each model's commit must pass all of this before the next begins.

## Tests

```powershell
dotnet test DnDGen.DungeonGen.Tests.Unit
dotnet test DnDGen.DungeonGen.Tests.Integration.IoC
dotnet test DnDGen.DungeonGen.Tests.Integration.Tables
dotnet test DnDGen.DungeonGen.Tests.Integration
dotnet test DnDGen.DungeonGen.Tests.Integration.Stress -c Stress
```

Expected: all pass. The integration and stress tests are unchanged (SC-002).

## Coverage (SC-004)

Collect each tier with `--collect "Code Coverage" --settings CodeCoverage.runsettings`, merge the
five reports with `dotnet-coverage merge -f cobertura`, and compare the merged line and branch
rates for `DnDGen.DungeonGen.dll` with the baseline recorded in `tasks.md`. Neither may drop.

## No hand-rolled parsing left (SC-001)

```powershell
git grep -n "IndexOf('\|Split('/')" -- DnDGen.DungeonGen/Selectors DnDGen.DungeonGen/Generators
```

Expected after the last model: no output. Also, none of these may remain in the generators (each is a
repurposed field this change removes):

```powershell
git grep -n "Width--\|Break DC\|Miscellaneous.First()\|Miscellaneous.Skip(1)" -- DnDGen.DungeonGen/Generators
```

## Same values (SC-003)

Every table's tables test asserts every row through `DataHelper.Parse` of the new selection. A row
that differs from the old value fails by name and roll.

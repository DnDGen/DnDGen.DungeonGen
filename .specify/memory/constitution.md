# DnDGen.DungeonGen Constitution

> **Read the [DnDGen constitution](https://github.com/DnDGen/.github/blob/main/constitution/CONSTITUTION.md)
> first, in full, every time this file is read.** Fetch it from
> https://raw.githubusercontent.com/DnDGen/.github/main/constitution/CONSTITUTION.md rather than
> relying on memory or an earlier copy. Its principles, constraints, workflow, and governance apply
> to this repository, and every plan, task list, analysis, and review is checked against it as well
> as against this file. This file adds only what is specific to this repository, under the DnDGen
> constitution's labels. If the DnDGen constitution can't be read, stop and say so: don't continue
> from this file alone.
<!-- Keep the pointer above exactly as written: it is what makes every Spec Kit command read the
DnDGen constitution. See https://github.com/DnDGen/.github/tree/main/constitution -->

## Core Principles

### I. Consistency Is King

No additions.

### II. Tests Are the Spec

**II.2.c (DungeonGen)** Coverage is the line and branch coverage of `DnDGen.DungeonGen.dll`,
combined across the unit, IoC, tables, integration, and stress test projects, excluding generated
code (`*.g.cs`). It never decreases.

### III. Leave It Better Than You Found It

No additions.

## Technology & Release Constraints

- **Stack**: C# on the latest .NET LTS, currently `net10.0`. Dungeons are generated from XML
  percentile tables embedded in the assembly and read through DnDGen.Infrastructure, dice are rolled
  with DnDGen.RollGen, encounters come from DnDGen.EncounterGen (and so characters from
  DnDGen.CharacterGen), treasure from DnDGen.TreasureGen, and Ninject wires up the generators, in
  the consumer's kernel or DungeonGen's own. NUnit, with Moq for test doubles and DnDGen.Stress for
  the stress tests.
- **Versioning and release**: A NuGet package, versioned and released as the DnDGen constitution
  describes. The tables are internal, so changing one is never MAJOR by itself: only the public
  surface it feeds counts. MAJOR also covers changing a public constant's value so that it means
  something else (correcting a spelling is a PATCH), changing whether a model member is null or
  empty by default, and raising the minimum target framework (such as `net10.0` to `net11.0`) or
  the major version of Ninject, DnDGen.Infrastructure, DnDGen.RollGen, DnDGen.CharacterGen,
  DnDGen.EncounterGen, or DnDGen.TreasureGen, because consumers load DungeonGen into their own
  kernel and must move to the same versions. Updating a dependency within its major version is a
  PATCH. A table change is a PATCH, or a MINOR when it comes with a new public constant.
  `.github/workflows/build.yml` checks every pull request with the DnDGen organisation's shared `nuget-build.yml`: it builds and runs the unit, IoC, tables, integration, and stress tests
  in that order (the stress tests in the `Stress` configuration) with code coverage, merges their
  coverage reports into one, and fails if `<Version>` isn't greater than the latest release's, or
  if the merged coverage is lower than the latest release's coverage report. On every push to
  `main`, `.github/workflows/release.yml` runs the same check, publishes to NuGet.org with Trusted
  Publishing using the shared `nuget-publish` action, then the shared `nuget-release.yml` creates a
  GitHub release, tagged with `<Version>`, with the package and merged coverage report attached.
  The package icon is the DnDGen avatar, `avatar-128.png`, from DnDGen/.github.
- **README as contract**: The README documents every public type of `DnDGen.DungeonGen.dll`: every
  public member of `IDungeonGenerator` and `DungeonGenModuleLoader`, and the models (`Area`,
  `Contents`, `DungeonTreasure`, `Pool`, `Trap`), including every overload, property, and optional
  parameter with its default. The `*Constants` classes (and the classes nested in them) are
  documented one row per class, with what its constants name and how they are spelled; their
  individual constants are not listed, but their methods and properties are. It states which .NET
  version each major version requires. The theme song, once written, is in `docs/theme-song`.

## Governance

This repository follows the DnDGen constitution's Governance. The additions in this file are
amended by pull request to this repository and versioned the same way.

**Version**: 1.1.0 | **Ratified**: 2026-12-14 | **Last Amended**: 2026-12-17

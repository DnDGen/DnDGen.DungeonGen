# Public API Contract

**Unchanged.** No public type or member is added, changed, or removed, and no default changes.

Verified against the public surface on `main` (`ba5e3ea`): `IDungeonGenerator`,
`DungeonGenModuleLoader`, `Area`, `Contents`, `DungeonTreasure`, `Pool`, `Trap`, and the
`*Constants` classes (`AreaTypeConstants`, `ContentsConstants`, `ContentsTypeConstants`,
`DescriptionConstants`, `SidePassageConstants`). Everything this change touches is `internal`
(selectors, selections, `DataIndexConstants`) or an embedded resource.

So: PATCH (6.0.1), no README change, no MAJOR trigger (no minimum version of .NET, Ninject, or a
DnDGen dependency changes). The plan's `tasks.md` includes a final check that the public surface is
identical (a reflection comparison of exported types and members before and after).

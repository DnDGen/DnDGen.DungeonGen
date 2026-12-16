# Public API Contract

**One addition.** `AreaTypeConstants.EntranceExit = "Entrance/Exit"` is added (2026-12-15, for stairs and chimneys that reach the surface). No public type or member is changed or removed, and no default changes.

Verified against the public surface on `main` (`ba5e3ea`): `IDungeonGenerator`,
`DungeonGenModuleLoader`, `Area`, `Contents`, `DungeonTreasure`, `Pool`, `Trap`, and the
`*Constants` classes (`AreaTypeConstants`, `ContentsConstants`, `ContentsTypeConstants`,
`DescriptionConstants`, `SidePassageConstants`). Everything this change touches is `internal`
(selectors, selections, `DataIndexConstants`) or an embedded resource.

So: MINOR (6.1.0) for the added constant, no MAJOR trigger (no minimum version of .NET, Ninject, or a
DnDGen dependency changes). The plan's `tasks.md` includes a final check that the public surface is
identical (a reflection comparison of exported types and members before and after).

**Title:** 6.1.0: Read every table through Infrastructure 8 data selections, and match the DMGs

Moves DungeonGen's table rows onto DnDGen.Infrastructure 8 data selections. Each meaning gets its own named field, where Length, Width, and Contents used to be reused for other things. Tables that had drifted from the Dungeon Master's Guides are corrected.

**Public change:** `AreaTypeConstants.EntranceExit`. Stairs and chimneys that lead up past level 1 return an Entrance/Exit area instead of a dead end. Nothing else public changes (surface diffed against `main`), so 6.1.0.

**Behaviour fixes**, checked against the AD&D 1e and 3.5 DMG PDFs: the repeated door check from a hall, the full stairs table (dead-end stairs, chutes, chimney down 2), room features, river and chasm obstacles, hidden treasure, cave sizes, magic pools, and trap and feature names and details.

**Internal:** nine selections (areas, traps, doors, stairs, contents, feature quantities, exits, special sizes, caves); interfaces renamed with an `I` prefix and the `Domain` prefix dropped; table tests cite their book, table, and page.

**Verified:** all five test tiers pass (583 table, 767 unit, 30 IoC, 1 integration, 2 stress); line and block coverage 100% (1,055 lines, from 821); stress time unchanged (2 s); mutation checks in each phase.

**Not verified:** downstream use of the new area type (for example DnDGen.Web), and which 3.5 DMG random tables are in the SRD (see the license issues).

Review aids: the `//INFO:` notes in the table tests, and `specs/001-infrastructure-selections/`.

🤖 Generated with [Claude Code](https://claude.com/claude-code)

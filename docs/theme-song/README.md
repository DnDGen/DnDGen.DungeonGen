# What Lies Behind the Door -DnDGen.DungeonGen Theme-

[![What Lies Behind the Door album art](cover.png)](SUNO_LINK)

The DnDGen.DungeonGen theme song: a slow dungeon synth piece for the dungeon crawl, with a hushed voice that reads the README like a Dungeon Master describing what you find as you walk.
Its lyrics come from the [DnDGen.DungeonGen README](https://github.com/DnDGen/DnDGen.DungeonGen/blob/main/README.md), sung in plain English,
and the dungeon is *Ongen Gunde*, DungeonGen's leitmotif from the [DnDGen main theme](https://github.com/DnDGen/.github/blob/main/theme-song/README.md).

**Listen on [Suno](SUNO_LINK).**

## Updating

This song follows the [DnDGen.DungeonGen README](https://github.com/DnDGen/DnDGen.DungeonGen/blob/main/README.md).
Every pull request that changes the README gets a song check:

1. If the change rewords or removes a phrase in the Sources table below, the song needs updating.
   The tests catch this one: they fail and list every quoted phrase that is no longer in the README.
2. Otherwise, if the change alters the README's high-level ideas or vibe, the song needs updating.
3. Otherwise, it doesn't. Changes to the README's Theme Song badge or section never need a song update.

When the song needs updating, it happens in the same pull request:

1. The contributor updates the Lyrics and Sources here to match the new README.
   Names are sung as words, never as code. Keep the form: a few short lines in the low voice, with the refrain between.
2. The maintainer makes the new song in Suno:
   - **Cover the current song**, so the theme stays recognizably the same song as it evolves.
   - Use the Title, Style, and Lyrics from this page. **Leave the Style as it is**: only the lyrics change.
   - **Turn Variety all the way down**, so Suno keeps to the Style instead of straying from it.
   - Pick the take. The new take replaces the old one.
   - **Publish it**, so anyone with the link can find and hear it.
3. The maintainer updates the Suno link here and in the README, and adds anything learned to the Suno Notes.

## Title

```
What Lies Behind the Door -DnDGen.DungeonGen Theme-
```

## Style

```
Dungeon synth, slow and lo-fi, played on a cheap old keyboard with tape hiss. A cold choir-pad synth holds a long low drone, a thin synth flute plays a stately minor-key melody, and a church-organ patch and a slow harpsichord patch answer it, keyboards only. A low male voice, hushed and almost spoken, like a Dungeon Master reading by candlelight, sings each short line slowly, with long pauses between lines. Between the verses the keyboards play alone, and the refrain returns in the same hushed, almost whispered voice. Dark, cavernous, patient, and unhurried, ending with the flute alone fading into the hiss.
```

## Lyrics

```
[Intro - slow and lo-fi, a cold synth pad rises out of tape hiss, a lone synth flute, keyboards only]

[Verse 1 - the low voice, hushed and almost spoken, slow, with long pauses between lines]
A dungeon is built one step at a time
You stand at a door or in a hall
And the generator rolls what comes next

[Refrain - the same low voice, almost whispered, slow]
Ongen Gunde
In the order you meet them

[Verse 2 - the low voice, hushed and almost spoken, slow, with long pauses between lines]
Halls and turns and side passages
Rooms and chambers and caves
Stairs and dead ends
Each with its size and its description

[Verse 3 - the low voice, hushed and almost spoken, slow, with long pauses between lines]
Encounters and treasure and traps
Pools and other features
Whatever waits inside

[Instrumental - the keyboards play alone, the flute carries the melody over the drone, the organ answers, no voice]

[Refrain - the same low voice, almost whispered, slow]
Ongen Gunde
In the order you meet them

[Verse 4 - the low voice, hushed and almost spoken, slow, with long pauses between lines]
The rules are old
They come from the Dungeon Master's Guide of nineteen seventy-nine
Doors are unlocked, or stuck, or locked
And some doors slide
A hundred and five traps

[Verse 5 - the low voice, hushed and almost spoken, slow, with long pauses between lines]
The periodic check finds what is on the way
Stairs that lead up past the first level
Reach the surface
Where a dead end used to be

[Refrain - the same low voice, almost whispered, slow]
Ongen Gunde
In the order you meet them

[Outro - the keyboards play alone, the flute fades into the hiss, no voice]
```

*Ongen Gunde* is the dungeon, and the dungeon is DungeonGen itself: it is the leitmotif from the main theme, an anagram of the repository's name (the main theme glosses it as old High German *gund*, battle). The refrain is the same every time: the leitmotif, then the areas "in the order you meet them", the way the generator hands them back.

## Sources

| Lyric | From the README |
|---|---|
| A dungeon is built one step at a time | Introduction: "A dungeon is built one step at a time" |
| You stand at a door or in a hall | Introduction: "you stand at a door or in a hall" |
| And the generator rolls what comes next | Introduction: "DungeonGen rolls what comes next" |
| Ongen Gunde | Not from the README: DungeonGen's leitmotif from the DnDGen main theme |
| In the order you meet them | Generating: "Both methods return the areas in the order you meet them" |
| Halls and turns and side passages | Introduction: "halls, turns, side passages, rooms, chambers, caves, stairs, and dead ends" |
| Rooms and chambers and caves | Introduction: "halls, turns, side passages, rooms, chambers, caves, stairs, and dead ends" |
| Stairs and dead ends | Introduction: "halls, turns, side passages, rooms, chambers, caves, stairs, and dead ends" |
| Each with its size and its description | Introduction: "with their sizes and descriptions" |
| Encounters and treasure and traps | Introduction: "encounters, treasure, traps, pools, and other features" |
| Pools and other features | Introduction: "encounters, treasure, traps, pools, and other features" |
| Whatever waits inside | Introduction: "with whatever is in them" |
| The rules are old | Not from the README: sets up the line after it, since the README dates its source to 1979 |
| They come from the Dungeon Master's Guide of nineteen seventy-nine | Where the Rules Come From: "Dungeon Master's Guide" and "(1979)" |
| Doors are unlocked, or stuck, or locked | Where the Rules Come From: "each unlocked, stuck, or locked" |
| And some doors slide | Where the Rules Come From: "special doors that slide" |
| A hundred and five traps | Where the Rules Come From: "105 traps" |
| The periodic check finds what is on the way | Generating: "anything the periodic check finds on the way" |
| Stairs that lead up past the first level | Use: "Stairs and chimneys that lead up past level 1 reach the surface" |
| Reach the surface | Use: "Stairs and chimneys that lead up past level 1 reach the surface" |
| Where a dead end used to be | Use: "where a dead end used to be" |

## Suno Notes

Not generated yet. The first generation is a fresh one that Samples the main theme's "Rogante Marendor" snippet (3:00.0 to 3:17.1) with Variety all the way down, per the main theme's [New Theme Songs](https://github.com/DnDGen/.github/blob/main/theme-song/README.md#new-theme-songs). Record here what it dropped, drifted from, or added, and the real length.

### Genre choices and assumptions

**Researched** means a source describes it; **assumed** means it is my reading or a house pattern, for review.

- **Researched: dungeon synth is dark, lo-fi, synthesizer-only music inspired by medieval fantasy.** Mortiis and Burzum are generally treated as its progenitors, from the early-1990s Norwegian black metal scene ([Wikipedia](https://en.wikipedia.org/wiki/Dungeon_synth); [Grammy.com scene report](https://www.grammy.com/news/dungeon-synth-scene-report-mortiis-fen-walker-siege-malfet-black-metal)). So the Style names cheap keyboards, tape hiss, pads, flute, organ, and harpsichord patches, and leaves out drums and guitars.
- **Not found: how the genre handles vocals or lyrics.** The sources I read say nothing about it, and the genre is largely instrumental. The vocal approach here (a hushed, nearly spoken low voice, a few short lines at a time, long instrumental stretches) is **assumed**: it is how I think a README can be carried without breaking the genre.
- **Assumed: the form.** No source found for sections. The shape (verse, refrain, verse, verse, instrumental, refrain, and so on) follows the house pattern of returning to the refrain after every one or two verses, with the instrumental passage placed where the genre would linger.
- **Assumed: the refrain.** The leitmotif plus "in the order you meet them" is a house choice (a repeated name, as in the other generators' songs), not a convention of the genre.
- **Choice: vibes over technical detail.** The song sings what a dungeon is built from, what is in it, where the rules come from, and the surface exit. It leaves out the installation, the module loader, and the parameters.
- **Untested: the Style.** Every clause is new. The risk is the Sample's pull toward the main theme's orchestra and choir, so the Style names keyboards only. If strings or a choir arrive anyway, try a shorter Style before adding emphasis. Naming "choir-pad" may itself invite a real choir: if so, say "pad" alone.
- **Length.** About 1,650 lyric characters. Short, because most of the song should be keyboards: expect around five minutes, to be measured.

## Album Art

[cover.png](cover.png) is rendered from [cover.html](cover.html), which you can open in any browser.
To render it again at 1500 × 1500, from this folder:

```
msedge --headless --hide-scrollbars --allow-file-access-from-files --window-size=1500,1500 --screenshot=cover.png cover.html
```

If Edge reads `cover.html` as a web address, pass it as a full `file:///` URL instead.

- It is the main theme's [cover](https://github.com/DnDGen/.github/blob/main/theme-song/cover.html), recoloured for the dungeon.
  The d20 is a cold green light in a stone doorway, and the ghost copies behind it are the rolls that came before.
  The title is the song's, *What Lies Behind the Door*.
- The d20 is the dndgen.com loading spinner, from [DnDGen.Web](https://github.com/DnDGen/DnDGen.Web/blob/main/dndgen-web/src/assets/loadingDice.svg), originally from [a gist by hperantunes](https://gist.github.com/hperantunes/f4c2fd407c2ea74c6c9d).
- The title is set in [Cinzel](https://github.com/NDISCOVER/Cinzel), included as [Cinzel.ttf](Cinzel.ttf) under the [SIL Open Font License](Cinzel-OFL.txt).

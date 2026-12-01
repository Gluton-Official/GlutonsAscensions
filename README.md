![Mod Banner](assets/mod_banner.png)

# Gluton's Ascensions

STS2 mod that adds 10 new ascensions and 5 new Blitz ascensions.

*Should work for both branches.*

[Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3747530530)  

## Ascensions

| Level | Ascension       | Description                                                        | Notes                                                                                                                            |
|-------|-----------------|--------------------------------------------------------------------|----------------------------------------------------------------------------------------------------------------------------------|
| 11    | Torn Rug        | The Merchant offers 1 less attack and skill, and no on-sale cards. |                                                                                                                                  |
| 12    | Out-of-Business | Each act only has 1 marked Merchant room.                          |                                                                                                                                  |
| 13    | Barren          | Unknown rooms are less common.                                     | Mean and range changed from 12, 10–14 to 10, 8–12                                                                                |
| 14    | Volatile Vials  | Potions become Inert after a few combats.                          | Inert potions have no effect when used. Number of combats depends on potion rarity: Event - 6, Rare - 5, Uncommon - 4, Other - 3 |
| 15    | Short Supply    | Ancients only offer 2 relics.                                      | Randomly removes 1 of the 3 options. If a mod adds a 4th option, 2 options will be removed. (i.e. until 2 remain)                |
| 16    | Slim Pickings   | Rewards from Elites have 1 less card.                              |                                                                                                                                  |
| 17    | Plundered       | Marked Treasure rooms are empty.                                   | Spoils chest still contains bonus gold, Silver Crucible will only affect non-marked Treasure rooms                               |
| 18    | Cold Comfort    | Ancients only heal up to 30% of your max HP between acts.          | Max heal is equivalent to base rest site healing                                                                                 |
| 19    | Unprepared      | Draw 1 less card at the start of each combat.                      |                                                                                                                                  |
| 20    | Locked-In       | Your deck becomes Eternal after Neow.                              | Cards can be removed or transformed during Neow, some events or their options are disabled if your entire deck is eternal        |

> [!IMPORTANT]
> 
> **Unlocking Ascensions**
> 1. Win a run on the previous ascension.
> 2. If you have already beaten A10, click the ascension increment arrow with a lock in an ascension selection menu and confirm unlocking A11
> 3. If those methods don't work, run `unlock ascensions [<level:int>] [<character>|multiplayer|blitz]` in the dev console
> 
> Once unlocked, your progress will be saved even when unsubscribing.
> To remove your progress, delete the files in `<profile>/saves/mods/GlutonsAscensions/`

### Blitz Ascensions

| Level | Ascension                 | Description                                                                              | Notes                                                                                                                                                               |
|-------|---------------------------|------------------------------------------------------------------------------------------|---------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| 6     | Torn Rug                  | The Merchant offers 1 less standard ware and allows 1 less choice.                       |                                                                                                                                                                     |
| 7     | Volatile Vials            | Potions become Inert after a combat or so.                                               | Inert potions have no effect when used. Number of combats depends on potion rarity: Rare/Event - 3, Uncommon - 2, Other - 1                                         |
| 8     | Short Supply/Cold Comfort | Ancients only offer 2 relics and only heal up to 30% of your max HP between acts.        | Randomly removes 1 of the 3 options. If a mod adds a 4th option, 2 options will be removed. (i.e. until 2 remain). Max heal is equivalent to base rest site healing |
| 9     | Unprepared/Rushed         | Draw 1 less card at the start of each combat and pick only 1 relic from Treasure Chests. |                                                                                                                                                                     |                                                                                                                                          |
| 10    | Locked-In                 | Your deck becomes Eternal after Neow.                                                    | Some events or their options are disabled if your entire deck is eternal                                                                                            |

## Console Commands

```
unlock ascensions [<level:int>] [<character>|multiplayer|blitz]
```

> [!WARNING]
> 
> Ascensions can be locked if the ascension level is less than what is already unlocked. If no target is specified, it will be applied to all characters and gamemodes.

## Disclaimers

- Balance has not been thoroughly tested for ascensions 17+.

## Requirements

- [BaseLib](https://github.com/Alchyr/BaseLib-StS2/releases)

## Installation

1. Download the `GlutonsAscensions.<version>.zip` from [latest release](https://github.com/Gluton-Official/GlutonsAscensions/releases/latest)
2. Place the unzipped contents in `Slay the Spire 2/mods/GlutonsAscensions/`
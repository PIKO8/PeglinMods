# MoreRelics

MoreRelics adds **25 relics** to Peglin’s common and rare pools. A reload can set up your next shot, a board refresh can put a bounty on every enemy, and a single kill can leave the nearest survivor vulnerable to bombs.

## Regular and critical damage

**Ballrenaline** boosts regular damage per peg. **Spinrush** boosts critical damage per peg. Both normally expire after you attack, so when you gain them matters.

| Relic | What triggers it |
| --- | --- |
| **Heavy Burden** | The first shot after a reload gains Ballrenaline. |
| **Ace in the Hole** | The first shot after a reload gains Spinrush. |
| **Battle Cry** | Discard an orb to gain Ballrenaline. |
| **Cold Calculation** | Start each battle with Spinrush. |
| **Lucky Face** | Every shot has a chance to gain Spinrush as you fire. |
| **Reflected Gleam** | A non-critical shot grants Spinrush on your next shot. |
| **Hot Pepper** | Take damage from an enemy attack to gain Ballrenaline on your next shot. |
| **Adrenaline** | HP loss fills a counter. Each time it reaches the threshold, you gain Ballrenaline. A large hit can trigger it more than once. |
| **Borrowed Time** | Keep half the stacks of each shot buff after attacking, rounded down separately. |
| **Rechargeable Battery** | Keep all your Spinrush after a non-critical shot, even if you also own Borrowed Time. |

Heavy Burden, Ace in the Hole, Cold Calculation, Reflected Gleam and Hot Pepper gray out while their bonuses are inactive. Adrenaline displays its countdown.

## Bomb damage

Each stack of **Explosiballity** adds flat damage to every bomb that hits the enemy.

| Relic | How it applies Explosiballity |
| --- | --- |
| **Volatile Mixture** | Affects enemies at the start of battle and as they spawn. |
| **Powder Mortar** | Applies stacks to every living enemy when you reload. |
| **Demolition Pick** | Applies to each enemy that survives an orb hit, at most once per enemy per shot. |
| **Blowtorch** | Affects your current target when the board refreshes. |
| **Domino Effect** | Each defeat adds stacks to the nearest surviving enemy. Several enemies can trigger it in the same shot. |
| **Pressure Gauge** | Adds extra stacks each time you apply Explosiballity. |

## Bounties

Defeat a marked enemy to send one coin per remaining **Bountiball** stack to the pegboard. You still need to collect the coins.

| Relic | How it changes the bounty |
| --- | --- |
| **Wanted Poster** | Marks every enemy at battle start and each new arrival. |
| **Bounty Contract** | Adds Bountiball to your attacks. |
| **Golden Mark** | Each crit activation marks your current target. |
| **Dead or Alive** | Marks the enemy that damaged you in an attack. |
| **Debt Ledger** | A board refresh marks all living enemies. |
| **Increased Bounty** | Adds an extra stack whenever you apply Bountiball. |
| **Blank Check** | Raises the stack limit for each enemy. |
| **Advance Payment** | Projectile, targeted and area attacks cash in one existing stack for a board coin before damage and on-hit effects resolve. |

Advance Payment checks the target before Bounty Contract adds its mark. The first hit on an unmarked enemy can set up a payout on the next hit.

## Crits and refreshes

**Lemon** tracks crit activations and board refreshes on two separate counters. Complete both to gain Ballance and reset the pair. Extra crits cannot substitute for missing refreshes, or vice versa.

All 18 common and 7 rare relics have icons and English and Russian tooltips.

## Installation

Install **MoreRelics** with r2modman or Thunderstore Mod Manager. The package manager will install MoreStatusEffects, ContentLib, ProfileMod, and BepInExPack for Peglin as dependencies.

For manual installation, install BepInExPack for Peglin and all required mods, then place `MoreRelics.dll` and the accompanying `Assets` folder together in their own folder under `Peglin/BepInEx/plugins/`.

## Requirements

- BepInExPack for Peglin
- MoreStatusEffects 0.1.0 or later
- ContentLib
- ProfileMod

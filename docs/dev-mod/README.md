# DevMod

DevMod provides keyboard shortcuts for inspecting Peglin data and modifying the active profile during development. It requires ContentLib and ProfileMod. Hotkeys are ignored while typing in a UI input field.

| Keys | Action |
| --- | --- |
| `H` / `J` | Unlock or lock the selected loadout entry |
| `K` | Toggle tooltip debugging |
| `L`, `O`, `P` | Export orb components, orb sprites or status effect data |
| `U` | Decode save data to `Extract/SaveDecodes/` |
| `N`, `Num 0` | Export the TMP style sheet or sprite sheets |
| `Num 1`, `Num 2`, `Num 3` | Extract map data, proceed to the map, or extract relic localization |
| `R` / `Left Shift+R` | Export relic sprites, with extra logging while holding Left Shift |
| `Y` / `I` | Unlock relics or orbs in the current profile |
| `S`, `M` | Export class data or log information about the first relic sprite |

Some shortcuts require game objects initialized by the relevant scene. [DevModMono.cs](../../DevMod/DevModMono.cs) contains the bindings and their prerequisites.

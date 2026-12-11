# Selected audio — Phase15D.1

Original user-downloaded files: `D:/THEHOLLOWaudio`. Four selected OGG files copied byte-for-byte; no additional audio downloaded. SHA256/source inventory: `Docs/Evidence/Phase15D1/audio-inventory.json` and `selected-assets.json`.

| Imported file | Author / source | License | Use |
|---|---|---|---|
| impactGeneric_light_000.ogg | Kenney, Impact Sounds 1.0 (2019-12-19), https://kenney.nl/assets/impact-sounds | CC0 1.0 | Generic confirmed Sword/Guardian hit, not metal collision simulation |
| impactPunch_heavy_000.ogg | Kenney, same pack | CC0 1.0 | Generic weighty Greatsword/Axe confirmed hit, not dedicated weapon Foley |
| dungeon_ambient_1.ogg | JaggedStone, https://opengameart.org/content/loopable-dungeon-ambience | CC0 1.0 | Low wind/water dungeon bed |
| dungeonmystic.ogg | FazeDevWater, Dungeon Themes (Grape Quest), https://opengameart.org/content/dungeon-themes | CC0 1.0 | Quiet exploration music; fades out for boss engagement |

CC0: https://creativecommons.org/publicdomain/zero/1.0/
Kenney original license retained as `KENNEY-LICENSE.txt`. OpenGameArt source pages retrieved 2026-11-07 and retained in `Docs/Evidence/Phase15D1/*-source.html`: both explicitly list CC0; Dungeon Themes says credit is not required. Attribution retained voluntarily. Local download Zone.Identifier URLs match page attachment URLs; file lengths match. No claim of remote cryptographic identity.

The original bytes are unedited; Unity importer uses mono PCM/decompressed for short impacts and streaming Vorbis/stereo for long tracks. Low playback gains retain mix headroom. Music end/start volume envelope is runtime presentation, not an edited derivative file. Human listening/mix/loop quality pending.

## Phase15D.2 additive selection — 2026-11-07

User explicitly approved Magic Spell SFX and Fantasy Sound Effects (Tinysized SFX) before acquisition. Eleven original files (556,821bytes) added; original15D.1 imports/licenses preserved. All new short clips use mono PCM, preloaded DecompressOnLoad. No original filename or source bytes changed.

| Files | Source / author | License / usage |
|---|---|---|
| footstep_concrete_000.ogg; footstep_concrete_001.ogg; impactBell_heavy_000.ogg | Kenney Impact Sounds, existing source above | CC0; default hard-floor cadence / encounter bell |
| sword-clash-03.wav; tube-plastic-whoosh-01.wav | Vehicle / Jan Schupke, https://opengameart.org/content/fantasy-sound-effects-tinysized-sfx | CC0; parry clash / movement whoosh; original readme in TINYSIZED-LICENSE.txt |
| magical_1.ogg; magical_2.ogg; magical_3.ogg; magical_4.ogg; magical_5.ogg; magical_7.ogg | JaggedStone, https://opengameart.org/content/magic-spell-sfx | CC0; Wisp cast/damage, danger warning, phase, ending transitions and defeat textures; source reference in MAGIC-SPELL-LICENSE.txt |

Official pages explicitly list CC0; no mandatory attribution, voluntary credits retained. Exact downloaded URLs, sizes and hashes: `Docs/Evidence/Phase15D2/approved-downloads.json`. Original-source metadata/hashes/import paths: `selected-assets.json`; official HTML and full approved-pack audit retained beside it. Source tree: `D:/THEHOLLOWaudio`. Selected files copied byte-for-byte. Source descriptions and signal analysis are not human listening acceptance. Wet-specific Foley and bespoke boss/ending music remain pending; spell textures are not relabeled as music or creature recordings. Full usage/limitations: `Docs/PHASE15D2_COMBAT_BOSS_AUDIO.md`.

## Phase 27 additive selection — 2026-12-10

Source tree: `D:/THEHOLLOWaudio` (already-downloaded packs listed above; nothing new downloaded). Unlike the byte-for-byte imports above, these short clips are derivatives: peak-normalised to -1 dBFS, downmixed to mono and re-encoded as Ogg Vorbis (q6) with ffmpeg, matching the Sfx21 group naming (`group_n.ogg`) read by `HollowAudioKit`. All sources CC0 1.0.

| Sfx21 files | Source files | Author / pack |
|---|---|---|
| hit_6–10 | impactGeneric_light_000–004 | Kenney, Impact Sounds |
| heavyhit_4–8 | impactPunch_heavy_000–004 | Kenney, Impact Sounds |
| guard_4–6 | impactPlate_medium_000–002 | Kenney, Impact Sounds |
| stepcarpet_1–5 | footstep_carpet_000–004 | Kenney, Impact Sounds |
| parry_6–10 | sword-clash-01–05 | Vehicle / Jan Schupke, Tinysized SFX |
| stepwet_1–5 | mud-steps-01–05 | Vehicle / Jan Schupke, Tinysized SFX |
| unlock_1–2 | keyhole-lockbox-insert-01, keyhole-lockbox-turn-01 | Vehicle / Jan Schupke, Tinysized SFX |
| acc0_1–5 (Forsaken) | floor-creak-01, handcuffs-metal-lock-01/02, handcuffs-metal-open-01, wood-twigs-break-01 | Tinysized SFX |
| acc1_1–4 (Drowned) | water-drop-01–03, water-pour-01 | Tinysized SFX |
| acc2_1–5 (Archive) | book-page-01/02, drawer-close-01, floor-creak-01, cover-paper-tear-01 | Tinysized SFX |
| acc3_1–3 (Sanctum) | chimes-wood-rattle, magical_6, handcuffs-metal-lock-02 | Tinysized SFX; JaggedStone, Magic Spell SFX |
| acc4_1–3 (Heart) | magical_6, chimes-wood-rattle, metal-knife-scrape-01 | JaggedStone; Tinysized SFX |

Music: `dungeon.ogg` and `dungeonfire.ogg` copied byte-for-byte from the same local folder as `dungeonmystic.ogg` and assumed to be from the same Dungeon Themes pack (FazeDevWater, CC0); per-file page match not re-verified. Loudness matched without gain (all three about -11 LUFS integrated). Use: exploration track per region (Forsaken/Drowned mystic, Archive/Sanctum dungeon, Heart dungeonfire). Human listening/mix acceptance pending.

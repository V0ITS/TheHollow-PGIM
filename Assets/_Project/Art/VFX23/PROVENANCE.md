# VFX23 — shaped combat effects

Combat/dungeon polish pass, 10 December 2026.

- `Resources/HollowVFX23/*.png`: byte-preserving copies from the owner's local `D:/THEHOLLOWenvironment/kenney_particle-pack/PNG (Transparent)` — Kenney Particle Pack, CC0 (bundled license retained as `KENNEY-PARTICLE-LICENSE.txt`). No download.
  - `trace_06` streaks (projectile streak/trail, hit sparks, splinters), `twirl_01` arcane swirl, `star_06` / `flare_01` cores and glints, `magic_04` cast flash, `light_02` shock ring, `scorch_01` arcane impact, `spark_04` arcane wake, `muzzle_01` torch flame, `muzzle_03` hand flash, `fire_01` Ember Flare fan, `slash_03` Ember Flare crescent, `smoke_01` bolt dust.
- Materials are created at runtime by `HollowVfx` from the existing `HollowVFX/VfxAdditive` material; textures only carry presentation. No colliders, hitboxes, damage or timing values.

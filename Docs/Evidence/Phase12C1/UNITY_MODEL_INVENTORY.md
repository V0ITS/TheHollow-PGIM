# Phase12C.1 — Unity FBX inventory

390 loose FBX imported in isolated Unity6000.6.4f1 with Generic, preserveHierarchy and readable meshes for measurement. No Humanoid compatibility is claimed. Bone count = distinct referenced skin bones, not total transforms. Triangles sum distinct render meshes at bind pose, not draw-call/pass counts. Raw clip loop flags are default loose-FBX imports, not authored JSON loop intent.

| Exact source (relative to external root) | Triangles | Vertices | Skin bones | Renderers/material slots | Bind bounds XYZ (m) | Imported clips (seconds) |
|---|---:|---:|---:|---|---|---|
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Bat@Death.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Death (2.000) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Bat@Dive.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Dive (1.500) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Bat@Fly.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Fly (0.667) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Bat@Hit.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Hit (0.500) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Bat@Hover.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Hover (1.067) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Bat@Idle.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Idle (1.600) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Bat@Screech.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Screech (1.800) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Bear@Bite.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Bite (1.000) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Bear@Death.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Death (2.000) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Bear@Hit.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Hit (0.467) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Bear@Hug.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Hug (2.000) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Bear@Idle.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Idle (3.000) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Bear@Rear.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Rear (2.700) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Bear@Roar.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Roar (2.000) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Bear@Run.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Run (0.433) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Bear@Slam.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Slam (1.400) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Bear@Sleep.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Sleep (3.000) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Bear@Swipe.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Swipe (1.000) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Bear@Wake.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Wake (1.500) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Bear@Walk.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Walk (1.067) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Chicken@Alert.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Alert (1.200) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Chicken@Call.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Call (1.200) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Chicken@Death.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Death (1.500) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Chicken@Flap.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Flap (1.000) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Chicken@Hit.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Hit (0.500) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Chicken@Idle.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Idle (3.000) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Chicken@Peck.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Peck (2.400) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Chicken@Run.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Run (0.333) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Chicken@Scratch.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Scratch (2.000) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Chicken@Sleep.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Sleep (3.000) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Chicken@Wake.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Wake (1.200) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Chicken@Walk.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Walk (0.600) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Cow@Alert.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Alert (1.533) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Cow@Call.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Call (1.533) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Cow@Death.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Death (2.267) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Cow@Graze.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Graze (5.133) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Cow@Hit.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Hit (0.500) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Cow@Idle.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Idle (4.100) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Cow@Run.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Run (0.467) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Cow@Sleep.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Sleep (4.100) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Cow@Trot.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Trot (0.700) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Cow@Wake.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Wake (2.067) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Cow@Walk.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Walk (1.233) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Deer@Alert.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Alert (1.500) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Deer@Attack.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Attack (1.200) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Deer@Death.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Death (2.200) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Deer@Graze.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Graze (5.000) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Deer@Hit.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Hit (0.500) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Deer@Idle.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Idle (4.000) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Deer@Run.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Run (0.467) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Deer@Sleep.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Sleep (4.000) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Deer@Trot.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Trot (0.667) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Deer@Wake.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Wake (2.000) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Deer@Walk.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Walk (1.200) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Dragon@Bite.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Bite (1.400) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Dragon@Claw.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Claw (1.200) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Dragon@Death.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Death (3.000) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Dragon@Fire.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Fire (2.500) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Dragon@Fly.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Fly (1.200) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Dragon@Glide.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Glide (2.000) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Dragon@Hit.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Hit (0.600) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Dragon@Idle.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Idle (4.000) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Dragon@Land.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Land (2.400) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Dragon@Roar.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Roar (2.200) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Dragon@Run.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Run (0.800) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Dragon@TailSweep.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | TailSweep (1.800) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Dragon@Takeoff.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Takeoff (2.200) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Dragon@Walk.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Walk (1.600) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Eagle@Death.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Death (2.500) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Eagle@Dive.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Dive (2.600) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Eagle@Fly.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Fly (0.800) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Eagle@Glide.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Glide (3.000) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Eagle@Hit.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Hit (0.600) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Eagle@Idle.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Idle (6.000) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Eagle@Land.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Land (2.200) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Eagle@Screech.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Screech (2.000) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Eagle@TakeOff.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | TakeOff (2.000) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Eagle@Walk.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Walk (1.333) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Goat@Alert.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Alert (1.133) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Goat@Attack.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Attack (0.900) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Goat@Call.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Call (1.133) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Goat@Death.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Death (1.667) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Goat@Graze.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Graze (3.800) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Goat@Hit.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Hit (0.367) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Goat@Idle.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Idle (3.033) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Goat@Run.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Run (0.367) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Goat@Sleep.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Sleep (3.033) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Goat@Trot.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Trot (0.500) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Goat@Wake.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Wake (1.533) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Goat@Walk.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Walk (0.900) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Horse@Alert.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Alert (1.633) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Horse@Call.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Call (1.633) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Horse@Death.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Death (2.400) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Horse@Graze.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Graze (5.467) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Horse@Hit.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Hit (0.533) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Horse@Idle.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Idle (4.367) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Horse@Run.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Run (0.500) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Horse@Sleep.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Sleep (4.367) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Horse@Trot.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Trot (0.733) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Horse@Wake.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Wake (2.200) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Horse@Walk.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Walk (1.300) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Hydra@Bite.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Bite (1.400) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Hydra@Death.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Death (3.000) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Hydra@Hit.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Hit (0.600) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Hydra@Idle.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Idle (4.000) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Hydra@Roar.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Roar (2.200) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Hydra@Run.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Run (0.667) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Hydra@TailSweep.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | TailSweep (1.800) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Hydra@TripleBite.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | TripleBite (2.400) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Hydra@Walk.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Walk (1.333) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Leech@Crawl.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Crawl (2.000) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Leech@Death.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Death (2.000) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Leech@Hit.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Hit (0.500) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Leech@Idle.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Idle (3.000) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Leech@Lunge.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Lunge (2.200) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Mammoth@Charge.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Charge (0.667) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Mammoth@Death.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Death (2.500) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Mammoth@Graze.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Graze (4.000) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Mammoth@Hit.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Hit (0.500) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Mammoth@Idle.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Idle (3.000) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Mammoth@Run.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Run (0.800) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Mammoth@Sleep.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Sleep (4.000) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Mammoth@Stomp.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Stomp (1.600) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Mammoth@Trumpet.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Trumpet (2.000) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Mammoth@TuskSwipe.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | TuskSwipe (1.200) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Mammoth@Wake.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Wake (2.000) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Mammoth@Walk.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Walk (1.600) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Ooze@Crawl.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Crawl (2.000) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Ooze@Death.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Death (2.333) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Ooze@Engulf.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Engulf (2.667) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Ooze@Grab.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Grab (1.467) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Ooze@Hit.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Hit (0.800) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Ooze@Idle.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Idle (3.000) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Ooze@Lash.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Lash (1.333) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Ooze@Puddle.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Puddle (3.000) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Ooze@Reform.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Reform (1.667) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Ooze@Rise.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Rise (1.667) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Ooze@Spit.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Spit (1.467) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Ooze@Split.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Split (2.500) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Pig@Alert.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Alert (1.000) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Pig@Call.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Call (1.000) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Pig@Death.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Death (1.433) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Pig@Graze.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Graze (3.300) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Pig@Hit.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Hit (0.333) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Pig@Idle.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Idle (2.633) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Pig@Run.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Run (0.300) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Pig@Sleep.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Sleep (2.633) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Pig@Trot.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Trot (0.433) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Pig@Wake.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Wake (1.300) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Pig@Walk.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Walk (0.800) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Rat@Bite.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Bite (0.800) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Rat@Death.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Death (1.800) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Rat@GetUp.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | GetUp (1.100) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Rat@Hit.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Hit (0.400) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Rat@Idle.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Idle (3.000) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Rat@Lunge.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Lunge (1.200) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Rat@Rear.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Rear (2.800) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Rat@Run.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Run (0.333) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Rat@Threat.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Threat (2.000) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Rat@Walk.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Walk (0.533) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Rhino@Charge.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Charge (0.333) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Rhino@Daze.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Daze (2.000) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Rhino@Death.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Death (2.000) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Rhino@Gore.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Gore (1.000) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Rhino@Hit.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Hit (0.400) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Rhino@Idle.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Idle (2.500) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Rhino@Paw.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Paw (1.200) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Rhino@Roar.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Roar (1.500) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Rhino@Run.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Run (0.533) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Rhino@Sleep.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Sleep (3.000) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Rhino@Stamp.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Stamp (1.300) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Rhino@Wake.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Wake (1.500) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Rhino@Walk.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Walk (1.000) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Sheep@Alert.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Alert (1.033) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Sheep@Call.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Call (1.033) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Sheep@Death.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Death (1.533) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Sheep@Graze.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Graze (3.467) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Sheep@Hit.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Hit (0.333) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Sheep@Idle.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Idle (2.767) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Sheep@Run.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Run (0.333) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Sheep@Sleep.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Sleep (2.767) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Sheep@Trot.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Trot (0.467) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Sheep@Wake.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Wake (1.400) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Sheep@Walk.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Walk (0.833) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Turtle@Bite.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Bite (1.100) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Turtle@Death.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Death (2.500) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Turtle@Emerge.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Emerge (1.400) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Turtle@Hit.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Hit (0.500) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Turtle@Idle.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Idle (4.000) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Turtle@Walk.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Walk (1.600) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Turtle@Withdraw.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Withdraw (1.200) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Warg@Bite.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Bite (1.200) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Warg@Death.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Death (2.200) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Warg@GetUp.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | GetUp (1.500) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Warg@Hit.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Hit (0.500) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Warg@Howl.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Howl (3.500) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Warg@Idle.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Idle (4.000) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Warg@IdlePant.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | IdlePant (3.000) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Warg@Lunge.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Lunge (1.600) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Warg@Run.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Run (0.467) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Warg@Threat.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Threat (2.400) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Warg@Trot.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Trot (0.600) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Warg@Walk.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Walk (0.933) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Wolf@Bite.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Bite (1.100) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Wolf@Death.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Death (2.200) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Wolf@GetUp.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | GetUp (1.500) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Wolf@Hit.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Hit (0.500) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Wolf@Howl.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Howl (3.500) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Wolf@Idle.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Idle (4.000) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Wolf@IdlePant.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | IdlePant (3.000) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Wolf@Lunge.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Lunge (1.500) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Wolf@Run.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Run (0.400) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Wolf@Threat.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Threat (2.400) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Wolf@Trot.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Trot (0.533) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/Wolf@Walk.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Walk (0.800) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/ZombieWolf@Bite.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Bite (1.100) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/ZombieWolf@Death.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Death (2.200) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/ZombieWolf@GetUp.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | GetUp (1.500) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/ZombieWolf@Hit.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Hit (0.500) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/ZombieWolf@Howl.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Howl (3.500) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/ZombieWolf@Idle.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Idle (4.000) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/ZombieWolf@IdlePant.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | IdlePant (3.000) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/ZombieWolf@Lunge.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Lunge (1.500) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/ZombieWolf@Run.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Run (0.400) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/ZombieWolf@Threat.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Threat (2.400) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/ZombieWolf@Trot.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Trot (0.533) |
| `Creatures_FBX/Creatures/Beasts/Models/Anims/ZombieWolf@Walk.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Walk (0.800) |
| `Creatures_FBX/Creatures/Beasts/Models/Bat.fbx` | 5080 | 3161 | 74 | 2/2 | (2.961, 0.616, 1.082) | none |
| `Creatures_FBX/Creatures/Beasts/Models/Bear.fbx` | 4708 | 3241 | 37 | 1/1 | (1.613, 2.095, 2.818) | none |
| `Creatures_FBX/Creatures/Beasts/Models/Chicken.fbx` | 2118 | 1352 | 23 | 1/1 | (0.223, 0.439, 0.435) | none |
| `Creatures_FBX/Creatures/Beasts/Models/Cow.fbx` | 5614 | 3397 | 36 | 1/1 | (0.887, 1.644, 2.541) | none |
| `Creatures_FBX/Creatures/Beasts/Models/Deer.fbx` | 5390 | 3252 | 38 | 1/1 | (0.934, 2.515, 2.543) | none |
| `Creatures_FBX/Creatures/Beasts/Models/Dragon.fbx` | 30908 | 24579 | 102 | 2/2 | (16.125, 5.975, 12.279) | none |
| `Creatures_FBX/Creatures/Beasts/Models/Eagle.fbx` | 5884 | 4455 | 88 | 1/1 | (2.050, 0.530, 0.845) | none |
| `Creatures_FBX/Creatures/Beasts/Models/Goat.fbx` | 4564 | 2766 | 36 | 1/1 | (0.398, 1.034, 1.306) | none |
| `Creatures_FBX/Creatures/Beasts/Models/Horse.fbx` | 5032 | 2999 | 37 | 1/1 | (0.804, 2.023, 2.261) | none |
| `Creatures_FBX/Creatures/Beasts/Models/Hydra.fbx` | 42874 | 33335 | 63 | 2/2 | (4.083, 4.675, 11.329) | none |
| `Creatures_FBX/Creatures/Beasts/Models/Leech.fbx` | 2376 | 1497 | 26 | 1/1 | (0.264, 0.142, 1.850) | none |
| `Creatures_FBX/Creatures/Beasts/Models/Mammoth.fbx` | 6932 | 4462 | 45 | 2/2 | (2.566, 3.863, 5.849) | none |
| `Creatures_FBX/Creatures/Beasts/Models/Ooze.fbx` | 4914 | 4031 | 47 | 2/2 | (3.359, 1.769, 3.302) | none |
| `Creatures_FBX/Creatures/Beasts/Models/Pig.fbx` | 4700 | 2829 | 36 | 1/1 | (0.560, 1.062, 1.554) | none |
| `Creatures_FBX/Creatures/Beasts/Models/Rat.fbx` | 3164 | 2120 | 41 | 1/1 | (0.513, 0.700, 1.631) | none |
| `Creatures_FBX/Creatures/Beasts/Models/Rhino.fbx` | 4944 | 3273 | 38 | 2/2 | (1.780, 2.455, 3.804) | none |
| `Creatures_FBX/Creatures/Beasts/Models/Sheep.fbx` | 4576 | 2695 | 36 | 1/1 | (0.596, 0.950, 1.342) | none |
| `Creatures_FBX/Creatures/Beasts/Models/Turtle.fbx` | 5832 | 3537 | 35 | 1/1 | (3.215, 2.216, 4.004) | none |
| `Creatures_FBX/Creatures/Beasts/Models/Warg.fbx` | 8940 | 7331 | 41 | 3/3 | (0.992, 1.597, 2.468) | none |
| `Creatures_FBX/Creatures/Beasts/Models/Wolf.fbx` | 4851 | 3086 | 41 | 1/1 | (0.423, 1.124, 1.738) | none |
| `Creatures_FBX/Creatures/Beasts/Models/ZombieWolf.fbx` | 5076 | 3230 | 41 | 1/1 | (0.391, 1.113, 1.697) | none |
| `Creatures_FBX/Creatures/Insectoids/Models/Anims/Broodmother@Bite.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Bite (1.500) |
| `Creatures_FBX/Creatures/Insectoids/Models/Anims/Broodmother@Death.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Death (2.600) |
| `Creatures_FBX/Creatures/Insectoids/Models/Anims/Broodmother@GetUp.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | GetUp (1.600) |
| `Creatures_FBX/Creatures/Insectoids/Models/Anims/Broodmother@Hit.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Hit (0.667) |
| `Creatures_FBX/Creatures/Insectoids/Models/Anims/Broodmother@Idle.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Idle (3.900) |
| `Creatures_FBX/Creatures/Insectoids/Models/Anims/Broodmother@Spawn.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Spawn (4.200) |
| `Creatures_FBX/Creatures/Insectoids/Models/Anims/Broodmother@Threat.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Threat (3.133) |
| `Creatures_FBX/Creatures/Insectoids/Models/Anims/Broodmother@Walk.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Walk (1.333) |
| `Creatures_FBX/Creatures/Insectoids/Models/Anims/Centipede@Bite.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Bite (1.200) |
| `Creatures_FBX/Creatures/Insectoids/Models/Anims/Centipede@Burrow.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Burrow (2.500) |
| `Creatures_FBX/Creatures/Insectoids/Models/Anims/Centipede@Death.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Death (2.000) |
| `Creatures_FBX/Creatures/Insectoids/Models/Anims/Centipede@Emerge.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Emerge (2.500) |
| `Creatures_FBX/Creatures/Insectoids/Models/Anims/Centipede@GetUp.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | GetUp (1.500) |
| `Creatures_FBX/Creatures/Insectoids/Models/Anims/Centipede@Hit.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Hit (0.500) |
| `Creatures_FBX/Creatures/Insectoids/Models/Anims/Centipede@Idle.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Idle (3.000) |
| `Creatures_FBX/Creatures/Insectoids/Models/Anims/Centipede@Run.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Run (0.600) |
| `Creatures_FBX/Creatures/Insectoids/Models/Anims/Centipede@Threat.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Threat (2.500) |
| `Creatures_FBX/Creatures/Insectoids/Models/Anims/Centipede@Walk.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Walk (0.900) |
| `Creatures_FBX/Creatures/Insectoids/Models/Anims/Spider@Bite.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Bite (1.200) |
| `Creatures_FBX/Creatures/Insectoids/Models/Anims/Spider@Death.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Death (2.000) |
| `Creatures_FBX/Creatures/Insectoids/Models/Anims/Spider@GetUp.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | GetUp (1.333) |
| `Creatures_FBX/Creatures/Insectoids/Models/Anims/Spider@Hit.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Hit (0.500) |
| `Creatures_FBX/Creatures/Insectoids/Models/Anims/Spider@Idle.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Idle (3.000) |
| `Creatures_FBX/Creatures/Insectoids/Models/Anims/Spider@Run.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Run (0.400) |
| `Creatures_FBX/Creatures/Insectoids/Models/Anims/Spider@Strike.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Strike (1.333) |
| `Creatures_FBX/Creatures/Insectoids/Models/Anims/Spider@Threat.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Threat (2.400) |
| `Creatures_FBX/Creatures/Insectoids/Models/Anims/Spider@Walk.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Walk (0.800) |
| `Creatures_FBX/Creatures/Insectoids/Models/Anims/Spider@WebSpit.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | WebSpit (1.600) |
| `Creatures_FBX/Creatures/Insectoids/Models/Anims/Spiderling@Bite.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Bite (0.833) |
| `Creatures_FBX/Creatures/Insectoids/Models/Anims/Spiderling@Death.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Death (1.667) |
| `Creatures_FBX/Creatures/Insectoids/Models/Anims/Spiderling@GetUp.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | GetUp (1.000) |
| `Creatures_FBX/Creatures/Insectoids/Models/Anims/Spiderling@Hit.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Hit (0.367) |
| `Creatures_FBX/Creatures/Insectoids/Models/Anims/Spiderling@Idle.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Idle (2.100) |
| `Creatures_FBX/Creatures/Insectoids/Models/Anims/Spiderling@Run.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Run (0.200) |
| `Creatures_FBX/Creatures/Insectoids/Models/Anims/Spiderling@Walk.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Walk (0.333) |
| `Creatures_FBX/Creatures/Insectoids/Models/Anims/Wasp@Death.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Death (2.000) |
| `Creatures_FBX/Creatures/Insectoids/Models/Anims/Wasp@Dive.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Dive (1.800) |
| `Creatures_FBX/Creatures/Insectoids/Models/Anims/Wasp@Fly.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Fly (1.000) |
| `Creatures_FBX/Creatures/Insectoids/Models/Anims/Wasp@GetUp.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | GetUp (1.500) |
| `Creatures_FBX/Creatures/Insectoids/Models/Anims/Wasp@Hit.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Hit (0.500) |
| `Creatures_FBX/Creatures/Insectoids/Models/Anims/Wasp@Idle.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Idle (2.000) |
| `Creatures_FBX/Creatures/Insectoids/Models/Anims/Wasp@Sting.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Sting (1.300) |
| `Creatures_FBX/Creatures/Insectoids/Models/Anims/Wasp@Threat.fbx` | 0 | 0 | 0 | 0/0 | (1.000, 1.000, 1.000) | Threat (1.600) |
| `Creatures_FBX/Creatures/Insectoids/Models/Broodmother.fbx` | 6796 | 4713 | 59 | 1/1 | (4.225, 2.213, 4.945) | none |
| `Creatures_FBX/Creatures/Insectoids/Models/Centipede.fbx` | 5448 | 3918 | 107 | 1/1 | (0.982, 0.376, 4.540) | none |
| `Creatures_FBX/Creatures/Insectoids/Models/Spider.fbx` | 5012 | 3593 | 58 | 1/1 | (2.286, 0.948, 2.407) | none |
| `Creatures_FBX/Creatures/Insectoids/Models/SpiderEgg_Clutch.fbx` | 1410 | 861 | 0 | 1/1 | (1.315, 0.475, 1.353) | none |
| `Creatures_FBX/Creatures/Insectoids/Models/SpiderEgg_Hatched.fbx` | 316 | 209 | 0 | 1/1 | (0.593, 0.284, 0.616) | none |
| `Creatures_FBX/Creatures/Insectoids/Models/SpiderEgg_Single.fbx` | 304 | 194 | 0 | 1/1 | (0.535, 0.298, 0.554) | none |
| `Creatures_FBX/Creatures/Insectoids/Models/Spiderling.fbx` | 1996 | 1389 | 58 | 1/1 | (0.707, 0.347, 0.896) | none |
| `Creatures_FBX/Creatures/Insectoids/Models/Wasp.fbx` | 4262 | 2685 | 44 | 1/2 | (2.052, 1.100, 1.881) | none |
| `KayKit_Skeletons_1.1_FREE/KayKit_Skeletons_1.1_FREE/Animations/fbx/Rig_Medium/Rig_Medium_General.fbx` | 6916 | 6832 | 23 | 6/6 | (1.978, 2.333, 1.006) | Spawn_Air (1.300), Spawn_Ground (1.300), T-Pose (0.033), Throw (1.367), Use_Item (1.600), Death_A (0.800), Death_A_Pose (0.033), Death_B (2.633), Death_B_Pose (0.033), Hit_A (0.667), Hit_B (0.867), Idle_A (1.067), Idle_B (2.133), Interact (1.300), PickUp (1.300) |
| `KayKit_Skeletons_1.1_FREE/KayKit_Skeletons_1.1_FREE/Animations/fbx/Rig_Medium/Rig_Medium_MovementBasic.fbx` | 6916 | 6832 | 23 | 6/6 | (1.978, 2.333, 1.006) | Jump_Full_Long (2.333), Jump_Full_Short (1.167), Jump_Idle (1.067), Jump_Land (0.667), Jump_Start (0.600), Running_A (0.800), Running_B (0.800), T-Pose (0.033), Walking_A (1.067), Walking_B (1.067), Walking_C (1.600) |
| `KayKit_Skeletons_1.1_FREE/KayKit_Skeletons_1.1_FREE/assets/fbx(unity)/Skeleton_Arrow.fbx` | 52 | 86 | 0 | 1/1 | (0.117, 0.749, 0.102) | none |
| `KayKit_Skeletons_1.1_FREE/KayKit_Skeletons_1.1_FREE/assets/fbx(unity)/Skeleton_Arrow_Broken.fbx` | 72 | 114 | 0 | 1/1 | (0.318, 0.685, 0.117) | none |
| `KayKit_Skeletons_1.1_FREE/KayKit_Skeletons_1.1_FREE/assets/fbx(unity)/Skeleton_Arrow_Broken_Half.fbx` | 54 | 88 | 0 | 1/1 | (0.300, 0.585, 0.117) | none |
| `KayKit_Skeletons_1.1_FREE/KayKit_Skeletons_1.1_FREE/assets/fbx(unity)/Skeleton_Arrow_Half.fbx` | 40 | 70 | 0 | 1/1 | (0.117, 0.365, 0.102) | none |
| `KayKit_Skeletons_1.1_FREE/KayKit_Skeletons_1.1_FREE/assets/fbx(unity)/Skeleton_Axe.fbx` | 534 | 762 | 0 | 1/1 | (0.989, 1.252, 0.282) | none |
| `KayKit_Skeletons_1.1_FREE/KayKit_Skeletons_1.1_FREE/assets/fbx(unity)/Skeleton_Blade.fbx` | 457 | 599 | 0 | 1/1 | (0.573, 1.497, 0.222) | none |
| `KayKit_Skeletons_1.1_FREE/KayKit_Skeletons_1.1_FREE/assets/fbx(unity)/Skeleton_Crossbow.fbx` | 584 | 839 | 0 | 1/1 | (1.111, 0.508, 1.419) | none |
| `KayKit_Skeletons_1.1_FREE/KayKit_Skeletons_1.1_FREE/assets/fbx(unity)/Skeleton_Quiver.fbx` | 335 | 562 | 0 | 1/1 | (0.305, 0.929, 0.220) | none |
| `KayKit_Skeletons_1.1_FREE/KayKit_Skeletons_1.1_FREE/assets/fbx(unity)/Skeleton_Shield_Large_A.fbx` | 626 | 1010 | 0 | 1/1 | (0.877, 1.135, 0.362) | none |
| `KayKit_Skeletons_1.1_FREE/KayKit_Skeletons_1.1_FREE/assets/fbx(unity)/Skeleton_Shield_Large_B.fbx` | 326 | 505 | 0 | 1/1 | (0.877, 1.135, 0.387) | none |
| `KayKit_Skeletons_1.1_FREE/KayKit_Skeletons_1.1_FREE/assets/fbx(unity)/Skeleton_Shield_Small_A.fbx` | 500 | 602 | 0 | 1/1 | (0.832, 0.832, 0.156) | none |
| `KayKit_Skeletons_1.1_FREE/KayKit_Skeletons_1.1_FREE/assets/fbx(unity)/Skeleton_Shield_Small_B.fbx` | 602 | 806 | 0 | 1/1 | (0.832, 0.832, 0.506) | none |
| `KayKit_Skeletons_1.1_FREE/KayKit_Skeletons_1.1_FREE/assets/fbx(unity)/Skeleton_Staff.fbx` | 1519 | 2151 | 0 | 1/1 | (0.598, 2.102, 0.753) | none |
| `KayKit_Skeletons_1.1_FREE/KayKit_Skeletons_1.1_FREE/assets/fbx/Skeleton_Arrow.fbx` | 52 | 86 | 0 | 1/1 | (0.117, 0.749, 0.102) | none |
| `KayKit_Skeletons_1.1_FREE/KayKit_Skeletons_1.1_FREE/assets/fbx/Skeleton_Arrow_Broken.fbx` | 72 | 114 | 0 | 1/1 | (0.318, 0.685, 0.117) | none |
| `KayKit_Skeletons_1.1_FREE/KayKit_Skeletons_1.1_FREE/assets/fbx/Skeleton_Arrow_Broken_Half.fbx` | 54 | 88 | 0 | 1/1 | (0.300, 0.585, 0.117) | none |
| `KayKit_Skeletons_1.1_FREE/KayKit_Skeletons_1.1_FREE/assets/fbx/Skeleton_Arrow_Half.fbx` | 40 | 70 | 0 | 1/1 | (0.117, 0.365, 0.102) | none |
| `KayKit_Skeletons_1.1_FREE/KayKit_Skeletons_1.1_FREE/assets/fbx/Skeleton_Axe.fbx` | 534 | 762 | 0 | 1/1 | (0.989, 1.252, 0.282) | none |
| `KayKit_Skeletons_1.1_FREE/KayKit_Skeletons_1.1_FREE/assets/fbx/Skeleton_Blade.fbx` | 457 | 599 | 0 | 1/1 | (0.573, 1.497, 0.222) | none |
| `KayKit_Skeletons_1.1_FREE/KayKit_Skeletons_1.1_FREE/assets/fbx/Skeleton_Crossbow.fbx` | 584 | 839 | 0 | 1/1 | (1.111, 0.508, 1.419) | none |
| `KayKit_Skeletons_1.1_FREE/KayKit_Skeletons_1.1_FREE/assets/fbx/Skeleton_Quiver.fbx` | 335 | 562 | 0 | 1/1 | (0.305, 0.929, 0.220) | none |
| `KayKit_Skeletons_1.1_FREE/KayKit_Skeletons_1.1_FREE/assets/fbx/Skeleton_Shield_Large_A.fbx` | 626 | 1010 | 0 | 1/1 | (0.877, 1.135, 0.362) | none |
| `KayKit_Skeletons_1.1_FREE/KayKit_Skeletons_1.1_FREE/assets/fbx/Skeleton_Shield_Large_B.fbx` | 326 | 505 | 0 | 1/1 | (0.877, 1.135, 0.387) | none |
| `KayKit_Skeletons_1.1_FREE/KayKit_Skeletons_1.1_FREE/assets/fbx/Skeleton_Shield_Small_A.fbx` | 500 | 602 | 0 | 1/1 | (0.832, 0.832, 0.156) | none |
| `KayKit_Skeletons_1.1_FREE/KayKit_Skeletons_1.1_FREE/assets/fbx/Skeleton_Shield_Small_B.fbx` | 602 | 806 | 0 | 1/1 | (0.832, 0.832, 0.506) | none |
| `KayKit_Skeletons_1.1_FREE/KayKit_Skeletons_1.1_FREE/assets/fbx/Skeleton_Staff.fbx` | 1519 | 2151 | 0 | 1/1 | (0.598, 2.102, 0.753) | none |
| `KayKit_Skeletons_1.1_FREE/KayKit_Skeletons_1.1_FREE/characters/fbx/Skeleton_Mage.fbx` | 4588 | 4684 | 23 | 9/9 | (1.938, 2.809, 1.735) | none |
| `KayKit_Skeletons_1.1_FREE/KayKit_Skeletons_1.1_FREE/characters/fbx/Skeleton_Minion.fbx` | 5288 | 5634 | 23 | 9/9 | (1.938, 2.345, 0.912) | none |
| `KayKit_Skeletons_1.1_FREE/KayKit_Skeletons_1.1_FREE/characters/fbx/Skeleton_Rogue.fbx` | 5278 | 5911 | 23 | 10/10 | (1.943, 2.520, 1.153) | none |
| `KayKit_Skeletons_1.1_FREE/KayKit_Skeletons_1.1_FREE/characters/fbx/Skeleton_Warrior.fbx` | 5934 | 6923 | 23 | 10/10 | (1.943, 2.803, 1.459) | none |
| `Knight by @Quaternius-20261026T005218Z-1-001/Knight by @Quaternius/FBX/Club.fbx` | 456 | 958 | 0 | 1/2 | (0.821, 2.831, 0.808) | none |
| `Knight by @Quaternius-20261026T005218Z-1-001/Knight by @Quaternius/FBX/Helmet1.fbx` | 568 | 1091 | 0 | 1/2 | (1.595, 1.675, 1.578) | none |
| `Knight by @Quaternius-20261026T005218Z-1-001/Knight by @Quaternius/FBX/Helmet2.fbx` | 772 | 1440 | 0 | 1/1 | (1.490, 2.047, 1.614) | none |
| `Knight by @Quaternius-20261026T005218Z-1-001/Knight by @Quaternius/FBX/Helmet3.fbx` | 656 | 1269 | 0 | 1/3 | (1.336, 1.968, 1.530) | none |
| `Knight by @Quaternius-20261026T005218Z-1-001/Knight by @Quaternius/FBX/Katana.fbx` | 496 | 992 | 0 | 1/3 | (0.316, 3.771, 0.587) | none |
| `Knight by @Quaternius-20261026T005218Z-1-001/Knight by @Quaternius/FBX/KnightCharacter.fbx` | 956 | 1973 | 31 | 1/3 | (3.170, 5.707, 1.534) | HumanArmature / Idle (3.333), HumanArmature / Idle_swordLeft (3.333), HumanArmature / Idle_swordRight (3.333), HumanArmature / Jump (1.208), HumanArmature / Roll (1.250), HumanArmature / Roll_sword (1.250), HumanArmature / Run (0.833), HumanArmature / Run_swordAttack (0.833), HumanArmature / Run_swordRight (0.833), HumanArmature / swordAttackJump (1.167), HumanArmature / Walking (1.250), HumanArmature / Death (1.417) |
| `Knight by @Quaternius-20261026T005218Z-1-001/Knight by @Quaternius/FBX/ShortSword.fbx` | 510 | 953 | 0 | 1/4 | (0.802, 3.450, 0.216) | none |
| `Knight by @Quaternius-20261026T005218Z-1-001/Knight by @Quaternius/FBX/ShoulderPads.fbx` | 96 | 196 | 0 | 1/1 | (2.608, 0.459, 1.027) | none |
| `Knight by @Quaternius-20261026T005218Z-1-001/Knight by @Quaternius/FBX/Sword.fbx` | 524 | 936 | 0 | 1/4 | (0.771, 4.353, 0.229) | none |
| `Ultimate Monsters-20261026T005110Z-1-001/Ultimate Monsters/Big/FBX/Alien.fbx` | 7676 | 4227 | 43 | 1/1 | (3.579, 3.657, 2.467) | CharacterArmature / Idle (1.000), CharacterArmature / Jump (0.367), CharacterArmature / Jump_Idle (0.500), CharacterArmature / Jump_Land (0.367), CharacterArmature / No (1.667), CharacterArmature / Punch (0.867), CharacterArmature / Run (0.567), CharacterArmature / Walk (1.000), CharacterArmature / Wave (1.667), CharacterArmature / Weapon (0.867), CharacterArmature / Yes (1.667), CharacterArmature / Death (0.767), CharacterArmature / Duck (1.667), CharacterArmature / HitReact (0.600) |
| `Ultimate Monsters-20261026T005110Z-1-001/Ultimate Monsters/Big/FBX/Birb.fbx` | 5704 | 3322 | 43 | 1/1 | (3.387, 3.354, 2.440) | CharacterArmature / Death (0.767), CharacterArmature / Duck (1.667), CharacterArmature / HitReact (0.600), CharacterArmature / Idle (1.000), CharacterArmature / Jump (0.367), CharacterArmature / Jump_Idle (0.500), CharacterArmature / Jump_Land (0.367), CharacterArmature / No (1.667), CharacterArmature / Punch (0.867), CharacterArmature / Run (0.567), CharacterArmature / Walk (1.000), CharacterArmature / Wave (1.667), CharacterArmature / Weapon (0.867), CharacterArmature / Yes (1.667) |
| `Ultimate Monsters-20261026T005110Z-1-001/Ultimate Monsters/Big/FBX/BlueDemon.fbx` | 5800 | 3221 | 43 | 1/1 | (3.509, 3.020, 2.508) | CharacterArmature / Death (0.767), CharacterArmature / Duck (1.667), CharacterArmature / HitReact (0.600), CharacterArmature / Idle (1.000), CharacterArmature / Jump (0.367), CharacterArmature / Jump_Idle (0.500), CharacterArmature / Jump_Land (0.367), CharacterArmature / No (1.667), CharacterArmature / Punch (0.867), CharacterArmature / Run (0.567), CharacterArmature / Walk (1.000), CharacterArmature / Wave (1.667), CharacterArmature / Weapon (0.867), CharacterArmature / Yes (1.667) |
| `Ultimate Monsters-20261026T005110Z-1-001/Ultimate Monsters/Big/FBX/Bunny.fbx` | 8284 | 4573 | 49 | 2/2 | (3.878, 3.648, 2.290) | CharacterArmature / Death (0.767), CharacterArmature / Duck (1.667), CharacterArmature / HitReact (0.600), CharacterArmature / Idle (1.000), CharacterArmature / Jump (0.367), CharacterArmature / Jump_Idle (0.500), CharacterArmature / Jump_Land (0.367), CharacterArmature / No (1.667), CharacterArmature / Punch (0.867), CharacterArmature / Run (0.567), CharacterArmature / Walk (1.000), CharacterArmature / Wave (1.667), CharacterArmature / Weapon (0.867), CharacterArmature / Yes (1.667) |
| `Ultimate Monsters-20261026T005110Z-1-001/Ultimate Monsters/Big/FBX/Cactoro.fbx` | 6398 | 3810 | 43 | 1/1 | (3.613, 4.204, 2.824) | CharacterArmature / Death (0.767), CharacterArmature / Duck (1.667), CharacterArmature / HitReact (0.600), CharacterArmature / Idle (1.000), CharacterArmature / Jump (0.367), CharacterArmature / Jump_Idle (0.500), CharacterArmature / Jump_Land (0.367), CharacterArmature / No (1.667), CharacterArmature / Punch (0.867), CharacterArmature / Run (0.567), CharacterArmature / Walk (1.000), CharacterArmature / Wave (1.667), CharacterArmature / Weapon (0.867), CharacterArmature / Yes (1.667) |
| `Ultimate Monsters-20261026T005110Z-1-001/Ultimate Monsters/Big/FBX/Demon.fbx` | 6712 | 4167 | 43 | 2/2 | (3.854, 3.231, 2.446) | CharacterArmature / Death (0.767), CharacterArmature / Duck (1.667), CharacterArmature / HitReact (0.600), CharacterArmature / Idle (1.000), CharacterArmature / Jump (0.367), CharacterArmature / Jump_Idle (0.500), CharacterArmature / Jump_Land (0.367), CharacterArmature / No (1.667), CharacterArmature / Punch (0.867), CharacterArmature / Run (0.567), CharacterArmature / Walk (1.000), CharacterArmature / Wave (1.667), CharacterArmature / Weapon (0.867), CharacterArmature / Yes (1.667) |
| `Ultimate Monsters-20261026T005110Z-1-001/Ultimate Monsters/Big/FBX/Dino.fbx` | 5414 | 3113 | 43 | 1/1 | (3.385, 3.274, 2.494) | CharacterArmature / Death (0.767), CharacterArmature / Duck (1.667), CharacterArmature / HitReact (0.600), CharacterArmature / Idle (1.000), CharacterArmature / Jump (0.367), CharacterArmature / Jump_Idle (0.500), CharacterArmature / Jump_Land (0.367), CharacterArmature / No (1.667), CharacterArmature / Punch (0.867), CharacterArmature / Run (0.567), CharacterArmature / Walk (1.000), CharacterArmature / Wave (1.667), CharacterArmature / Weapon (0.867), CharacterArmature / Yes (1.667) |
| `Ultimate Monsters-20261026T005110Z-1-001/Ultimate Monsters/Big/FBX/Fish.fbx` | 6854 | 3667 | 43 | 1/1 | (3.436, 3.923, 3.355) | CharacterArmature / Death (0.767), CharacterArmature / Duck (1.667), CharacterArmature / HitReact (0.600), CharacterArmature / Idle (1.000), CharacterArmature / Jump (0.367), CharacterArmature / Jump_Idle (0.500), CharacterArmature / Jump_Land (0.367), CharacterArmature / No (1.667), CharacterArmature / Punch (0.867), CharacterArmature / Run (0.567), CharacterArmature / Walk (1.000), CharacterArmature / Wave (1.667), CharacterArmature / Weapon (0.867), CharacterArmature / Yes (1.667) |
| `Ultimate Monsters-20261026T005110Z-1-001/Ultimate Monsters/Big/FBX/Frog.fbx` | 5016 | 2734 | 43 | 1/1 | (3.373, 2.845, 2.204) | CharacterArmature / Death (0.767), CharacterArmature / Duck (1.667), CharacterArmature / HitReact (0.600), CharacterArmature / Idle (1.000), CharacterArmature / Jump (0.367), CharacterArmature / Jump_Idle (0.500), CharacterArmature / Jump_Land (0.367), CharacterArmature / No (1.667), CharacterArmature / Punch (0.867), CharacterArmature / Run (0.567), CharacterArmature / Walk (1.000), CharacterArmature / Wave (1.667), CharacterArmature / Weapon (0.867), CharacterArmature / Yes (1.667) |
| `Ultimate Monsters-20261026T005110Z-1-001/Ultimate Monsters/Big/FBX/Monkroose.fbx` | 5824 | 3402 | 43 | 1/1 | (3.378, 3.076, 2.302) | CharacterArmature / Death (0.767), CharacterArmature / Duck (1.667), CharacterArmature / HitReact (0.600), CharacterArmature / Idle (1.000), CharacterArmature / Jump (0.367), CharacterArmature / Jump_Idle (0.500), CharacterArmature / Jump_Land (0.367), CharacterArmature / No (1.667), CharacterArmature / Punch (0.867), CharacterArmature / Run (0.567), CharacterArmature / Walk (1.000), CharacterArmature / Wave (1.667), CharacterArmature / Weapon (0.867), CharacterArmature / Yes (1.667) |
| `Ultimate Monsters-20261026T005110Z-1-001/Ultimate Monsters/Big/FBX/MushroomKing.fbx` | 6044 | 3369 | 43 | 2/2 | (3.664, 3.831, 2.763) | CharacterArmature / Death (0.767), CharacterArmature / Duck (1.667), CharacterArmature / HitReact (0.600), CharacterArmature / Idle (1.000), CharacterArmature / Jump (0.367), CharacterArmature / Jump_Idle (0.500), CharacterArmature / Jump_Land (0.367), CharacterArmature / No (1.667), CharacterArmature / Punch (0.867), CharacterArmature / Run (0.567), CharacterArmature / Walk (1.000), CharacterArmature / Wave (1.667), CharacterArmature / Weapon (0.867), CharacterArmature / Yes (1.667) |
| `Ultimate Monsters-20261026T005110Z-1-001/Ultimate Monsters/Big/FBX/Ninja.fbx` | 5964 | 3742 | 43 | 1/1 | (3.506, 3.279, 3.407) | CharacterArmature / Death (0.767), CharacterArmature / Duck (1.667), CharacterArmature / HitReact (0.600), CharacterArmature / Idle (1.000), CharacterArmature / Jump (0.367), CharacterArmature / Jump_Idle (0.500), CharacterArmature / Jump_Land (0.367), CharacterArmature / No (1.667), CharacterArmature / Punch (0.867), CharacterArmature / Run (0.567), CharacterArmature / Walk (1.000), CharacterArmature / Wave (1.667), CharacterArmature / Weapon (0.867), CharacterArmature / Yes (1.667) |
| `Ultimate Monsters-20261026T005110Z-1-001/Ultimate Monsters/Big/FBX/Orc.fbx` | 7344 | 4382 | 43 | 2/2 | (3.779, 3.347, 2.296) | CharacterArmature / Death (0.767), CharacterArmature / Duck (1.667), CharacterArmature / HitReact (0.600), CharacterArmature / Idle (1.000), CharacterArmature / Jump (0.367), CharacterArmature / Jump_Idle (0.500), CharacterArmature / Jump_Land (0.367), CharacterArmature / No (1.667), CharacterArmature / Punch (0.867), CharacterArmature / Run (0.567), CharacterArmature / Walk (1.000), CharacterArmature / Wave (1.667), CharacterArmature / Weapon (0.867), CharacterArmature / Yes (1.667) |
| `Ultimate Monsters-20261026T005110Z-1-001/Ultimate Monsters/Big/FBX/Orc_Skull.fbx` | 7364 | 4465 | 43 | 2/2 | (3.637, 3.404, 2.324) | CharacterArmature / Death (0.767), CharacterArmature / Duck (1.667), CharacterArmature / HitReact (0.600), CharacterArmature / Idle (1.000), CharacterArmature / Jump (0.367), CharacterArmature / Jump_Idle (0.500), CharacterArmature / Jump_Land (0.367), CharacterArmature / No (1.667), CharacterArmature / Punch (0.867), CharacterArmature / Run (0.567), CharacterArmature / Walk (1.000), CharacterArmature / Wave (1.667), CharacterArmature / Weapon (0.867), CharacterArmature / Yes (1.667) |
| `Ultimate Monsters-20261026T005110Z-1-001/Ultimate Monsters/Big/FBX/Tribal.fbx` | 6620 | 4628 | 43 | 1/1 | (3.505, 3.959, 2.485) | CharacterArmature / Death (0.767), CharacterArmature / Duck (1.667), CharacterArmature / HitReact (0.600), CharacterArmature / Idle (1.000), CharacterArmature / Jump (0.367), CharacterArmature / Jump_Idle (0.500), CharacterArmature / Jump_Land (0.367), CharacterArmature / No (1.667), CharacterArmature / Punch (0.867), CharacterArmature / Run (0.567), CharacterArmature / Walk (1.000), CharacterArmature / Wave (1.667), CharacterArmature / Weapon (0.867), CharacterArmature / Yes (1.667) |
| `Ultimate Monsters-20261026T005110Z-1-001/Ultimate Monsters/Big/FBX/Yeti.fbx` | 6094 | 3349 | 43 | 1/1 | (3.432, 2.995, 2.203) | CharacterArmature / Death (0.767), CharacterArmature / Duck (1.667), CharacterArmature / HitReact (0.600), CharacterArmature / Idle (1.000), CharacterArmature / Jump (0.367), CharacterArmature / Jump_Idle (0.500), CharacterArmature / Jump_Land (0.367), CharacterArmature / No (1.667), CharacterArmature / Punch (0.867), CharacterArmature / Run (0.567), CharacterArmature / Walk (1.000), CharacterArmature / Wave (1.667), CharacterArmature / Weapon (0.867), CharacterArmature / Yes (1.667) |
| `Ultimate Monsters-20261026T005110Z-1-001/Ultimate Monsters/Blob/FBX/Alien.fbx` | 2616 | 1430 | 4 | 2/2 | (3.885, 3.263, 1.941) | CharacterArmature / Bite_Front (0.400), CharacterArmature / Dance (0.667), CharacterArmature / Death (0.367), CharacterArmature / HitRecieve (0.300), CharacterArmature / Idle (2.000), CharacterArmature / Jump (0.433), CharacterArmature / No (1.000), CharacterArmature / Walk (0.433), CharacterArmature / Yes (0.967) |
| `Ultimate Monsters-20261026T005110Z-1-001/Ultimate Monsters/Blob/FBX/Birb.fbx` | 3164 | 2171 | 4 | 1/1 | (2.809, 2.630, 2.757) | CharacterArmature / Bite_Front (0.400), CharacterArmature / Dance (0.667), CharacterArmature / Death (0.367), CharacterArmature / HitRecieve (0.300), CharacterArmature / Idle (2.000), CharacterArmature / Jump (0.433), CharacterArmature / No (1.000), CharacterArmature / Walk (0.433), CharacterArmature / Yes (0.967) |
| `Ultimate Monsters-20261026T005110Z-1-001/Ultimate Monsters/Blob/FBX/Cactoro.fbx` | 2388 | 1657 | 4 | 2/2 | (4.088, 3.593, 3.669) | CharacterArmature / Bite_Front (0.400), CharacterArmature / Dance (0.667), CharacterArmature / Death (0.367), CharacterArmature / HitRecieve (0.300), CharacterArmature / Idle (2.000), CharacterArmature / Jump (0.433), CharacterArmature / No (1.000), CharacterArmature / Walk (0.433), CharacterArmature / Yes (0.967) |
| `Ultimate Monsters-20261026T005110Z-1-001/Ultimate Monsters/Blob/FBX/Cat.fbx` | 1772 | 1270 | 4 | 1/1 | (2.099, 1.958, 1.724) | CharacterArmature / Bite_Front (0.400), CharacterArmature / Dance (0.667), CharacterArmature / Death (0.367), CharacterArmature / HitRecieve (0.300), CharacterArmature / Idle (2.000), CharacterArmature / Jump (0.433), CharacterArmature / No (1.000), CharacterArmature / Walk (0.433), CharacterArmature / Yes (0.967) |
| `Ultimate Monsters-20261026T005110Z-1-001/Ultimate Monsters/Blob/FBX/Chicken.fbx` | 2904 | 1651 | 4 | 1/1 | (2.349, 2.362, 2.102) | CharacterArmature / Bite_Front (0.400), CharacterArmature / Dance (0.667), CharacterArmature / Death (0.367), CharacterArmature / HitRecieve (0.300), CharacterArmature / Idle (2.000), CharacterArmature / Jump (0.433), CharacterArmature / No (1.000), CharacterArmature / Walk (0.433), CharacterArmature / Yes (0.967) |
| `Ultimate Monsters-20261026T005110Z-1-001/Ultimate Monsters/Blob/FBX/Dog.fbx` | 1392 | 843 | 4 | 1/1 | (2.141, 1.844, 1.721) | CharacterArmature / Bite_Front (0.400), CharacterArmature / Dance (0.667), CharacterArmature / Death (0.367), CharacterArmature / HitRecieve (0.300), CharacterArmature / Idle (2.000), CharacterArmature / Jump (0.433), CharacterArmature / No (1.000), CharacterArmature / Walk (0.433), CharacterArmature / Yes (0.967) |
| `Ultimate Monsters-20261026T005110Z-1-001/Ultimate Monsters/Blob/FBX/Fish.fbx` | 3346 | 1827 | 4 | 3/3 | (2.795, 2.745, 2.823) | CharacterArmature / Bite_Front (0.400), CharacterArmature / Dance (0.667), CharacterArmature / Death (0.367), CharacterArmature / HitRecieve (0.300), CharacterArmature / Idle (2.000), CharacterArmature / Jump (0.433), CharacterArmature / No (1.000), CharacterArmature / Walk (0.433), CharacterArmature / Yes (0.967) |
| `Ultimate Monsters-20261026T005110Z-1-001/Ultimate Monsters/Blob/FBX/GreenBlob.fbx` | 1520 | 821 | 4 | 2/2 | (2.256, 1.869, 2.195) | CharacterArmature / Bite_Front (0.400), CharacterArmature / Dance (0.667), CharacterArmature / Death (0.367), CharacterArmature / HitRecieve (0.300), CharacterArmature / Idle (2.000), CharacterArmature / Jump (0.433), CharacterArmature / No (1.000), CharacterArmature / Walk (0.433), CharacterArmature / Yes (0.967) |
| `Ultimate Monsters-20261026T005110Z-1-001/Ultimate Monsters/Blob/FBX/GreenSpikyBlob.fbx` | 4888 | 2690 | 4 | 2/2 | (3.518, 4.162, 4.159) | CharacterArmature / Bite_Front (0.400), CharacterArmature / Dance (0.667), CharacterArmature / Death (0.367), CharacterArmature / HitRecieve (0.300), CharacterArmature / Idle (2.000), CharacterArmature / Jump (0.433), CharacterArmature / No (1.000), CharacterArmature / Walk (0.433), CharacterArmature / Yes (0.967) |
| `Ultimate Monsters-20261026T005110Z-1-001/Ultimate Monsters/Blob/FBX/Mushnub.fbx` | 1248 | 690 | 4 | 1/1 | (2.763, 3.314, 2.751) | CharacterArmature / Bite_Front (0.400), CharacterArmature / Dance (0.667), CharacterArmature / Death (0.367), CharacterArmature / HitRecieve (0.300), CharacterArmature / Idle (2.000), CharacterArmature / Jump (0.433), CharacterArmature / No (1.000), CharacterArmature / Walk (0.433), CharacterArmature / Yes (0.967) |
| `Ultimate Monsters-20261026T005110Z-1-001/Ultimate Monsters/Blob/FBX/Mushnub_Evolved.fbx` | 3072 | 2010 | 4 | 3/3 | (3.417, 4.430, 3.520) | CharacterArmature / Bite_Front (0.400), CharacterArmature / Dance (0.667), CharacterArmature / Death (0.367), CharacterArmature / HitRecieve (0.300), CharacterArmature / Idle (2.000), CharacterArmature / Jump (0.433), CharacterArmature / No (1.000), CharacterArmature / Walk (0.433), CharacterArmature / Yes (0.967) |
| `Ultimate Monsters-20261026T005110Z-1-001/Ultimate Monsters/Blob/FBX/Ninja.fbx` | 2160 | 1332 | 4 | 1/1 | (2.490, 3.011, 2.663) | CharacterArmature / Bite_Front (0.400), CharacterArmature / Dance (0.667), CharacterArmature / Death (0.367), CharacterArmature / HitRecieve (0.300), CharacterArmature / Idle (2.000), CharacterArmature / Jump (0.433), CharacterArmature / No (1.000), CharacterArmature / Walk (0.433), CharacterArmature / Yes (0.967) |
| `Ultimate Monsters-20261026T005110Z-1-001/Ultimate Monsters/Blob/FBX/Orc.fbx` | 2296 | 1771 | 4 | 1/1 | (2.645, 2.364, 1.653) | CharacterArmature / Bite_Front (0.400), CharacterArmature / Dance (0.667), CharacterArmature / Death (0.367), CharacterArmature / HitRecieve (0.300), CharacterArmature / Idle (2.000), CharacterArmature / Jump (0.433), CharacterArmature / No (1.000), CharacterArmature / Walk (0.433), CharacterArmature / Yes (0.967) |
| `Ultimate Monsters-20261026T005110Z-1-001/Ultimate Monsters/Blob/FBX/Pigeon.fbx` | 2184 | 1232 | 4 | 1/1 | (2.349, 1.817, 2.012) | CharacterArmature / Bite_Front (0.400), CharacterArmature / Dance (0.667), CharacterArmature / Death (0.367), CharacterArmature / HitRecieve (0.300), CharacterArmature / Idle (2.000), CharacterArmature / Jump (0.433), CharacterArmature / No (1.000), CharacterArmature / Walk (0.433), CharacterArmature / Yes (0.967) |
| `Ultimate Monsters-20261026T005110Z-1-001/Ultimate Monsters/Blob/FBX/PinkBlob.fbx` | 1030 | 583 | 4 | 2/2 | (1.841, 2.024, 1.738) | CharacterArmature / Bite_Front (0.400), CharacterArmature / Dance (0.667), CharacterArmature / Death (0.367), CharacterArmature / HitRecieve (0.300), CharacterArmature / Idle (2.000), CharacterArmature / Jump (0.433), CharacterArmature / No (1.000), CharacterArmature / Walk (0.433), CharacterArmature / Yes (0.967) |
| `Ultimate Monsters-20261026T005110Z-1-001/Ultimate Monsters/Blob/FBX/Wizard.fbx` | 1674 | 1050 | 4 | 2/2 | (2.338, 2.618, 2.309) | CharacterArmature / Bite_Front (0.400), CharacterArmature / Dance (0.667), CharacterArmature / Death (0.367), CharacterArmature / HitRecieve (0.300), CharacterArmature / Idle (2.000), CharacterArmature / Jump (0.433), CharacterArmature / No (1.000), CharacterArmature / Walk (0.433), CharacterArmature / Yes (0.967) |
| `Ultimate Monsters-20261026T005110Z-1-001/Ultimate Monsters/Blob/FBX/Yeti.fbx` | 2136 | 1410 | 4 | 1/1 | (2.560, 2.454, 2.592) | CharacterArmature / Bite_Front (0.400), CharacterArmature / Dance (0.667), CharacterArmature / Death (0.367), CharacterArmature / HitRecieve (0.300), CharacterArmature / Idle (2.000), CharacterArmature / Jump (0.433), CharacterArmature / No (1.000), CharacterArmature / Walk (0.433), CharacterArmature / Yes (0.967) |
| `Ultimate Monsters-20261026T005110Z-1-001/Ultimate Monsters/Flying/FBX/Alpaking.fbx` | 2508 | 1308 | 13 | 1/1 | (4.586, 3.078, 3.055) | CharacterArmature / Death (0.667), CharacterArmature / Fast_Flying (0.833), CharacterArmature / Flying_Idle (1.167), CharacterArmature / Headbutt (1.167), CharacterArmature / HitReact (0.467), CharacterArmature / No (1.167), CharacterArmature / Punch (1.167), CharacterArmature / Yes (1.167) |
| `Ultimate Monsters-20261026T005110Z-1-001/Ultimate Monsters/Flying/FBX/Alpaking_Evolved.fbx` | 4684 | 3128 | 13 | 1/1 | (4.586, 3.689, 3.815) | CharacterArmature / Death (0.667), CharacterArmature / Fast_Flying (0.833), CharacterArmature / Flying_Idle (1.167), CharacterArmature / Headbutt (1.167), CharacterArmature / HitReact (0.467), CharacterArmature / No (1.167), CharacterArmature / Punch (1.167), CharacterArmature / Yes (1.167) |
| `Ultimate Monsters-20261026T005110Z-1-001/Ultimate Monsters/Flying/FBX/Armabee.fbx` | 2280 | 1256 | 13 | 1/1 | (4.586, 2.462, 2.767) | CharacterArmature / Death (0.667), CharacterArmature / Fast_Flying (0.833), CharacterArmature / Flying_Idle (1.167), CharacterArmature / Headbutt (1.167), CharacterArmature / HitReact (0.467), CharacterArmature / No (1.167), CharacterArmature / Punch (1.167), CharacterArmature / Yes (1.167) |
| `Ultimate Monsters-20261026T005110Z-1-001/Ultimate Monsters/Flying/FBX/Armabee_Evolved.fbx` | 3200 | 1938 | 13 | 1/1 | (4.586, 2.547, 2.810) | CharacterArmature / Death (0.667), CharacterArmature / Fast_Flying (0.833), CharacterArmature / Flying_Idle (1.167), CharacterArmature / Headbutt (1.167), CharacterArmature / HitReact (0.467), CharacterArmature / No (1.167), CharacterArmature / Punch (1.167), CharacterArmature / Yes (1.167) |
| `Ultimate Monsters-20261026T005110Z-1-001/Ultimate Monsters/Flying/FBX/Demon.fbx` | 4784 | 2886 | 43 | 3/3 | (5.101, 2.794, 3.127) | CharacterArmature / Death (0.667), CharacterArmature / Fast_Flying (0.833), CharacterArmature / Flying_Idle (1.167), CharacterArmature / Headbutt (1.167), CharacterArmature / HitReact (0.467), CharacterArmature / No (1.167), CharacterArmature / Punch (1.167), CharacterArmature / Yes (1.167) |
| `Ultimate Monsters-20261026T005110Z-1-001/Ultimate Monsters/Flying/FBX/Dragon.fbx` | 4562 | 2740 | 13 | 1/1 | (5.101, 2.161, 3.093) | CharacterArmature / Death (0.667), CharacterArmature / Fast_Flying (0.833), CharacterArmature / Flying_Idle (1.167), CharacterArmature / Headbutt (1.167), CharacterArmature / HitReact (0.467), CharacterArmature / No (1.167), CharacterArmature / Punch (1.167), CharacterArmature / Yes (1.167) |
| `Ultimate Monsters-20261026T005110Z-1-001/Ultimate Monsters/Flying/FBX/Dragon_Evolved.fbx` | 7440 | 4352 | 46 | 1/1 | (5.104, 3.210, 3.119) | CharacterArmature / Death (0.667), CharacterArmature / Fast_Flying (0.833), CharacterArmature / Flying_Idle (1.500), CharacterArmature / Headbutt (1.500), CharacterArmature / HitReact (0.667), CharacterArmature / No (1.167), CharacterArmature / Punch (1.333), CharacterArmature / Yes (1.167) |
| `Ultimate Monsters-20261026T005110Z-1-001/Ultimate Monsters/Flying/FBX/Ghost.fbx` | 3192 | 1768 | 38 | 1/1 | (5.296, 3.305, 2.380) | CharacterArmature / Death (0.667), CharacterArmature / Fast_Flying (0.833), CharacterArmature / Flying_Idle (1.167), CharacterArmature / Headbutt (1.167), CharacterArmature / HitReact (0.467), CharacterArmature / No (1.167), CharacterArmature / Punch (1.167), CharacterArmature / Yes (1.167) |
| `Ultimate Monsters-20261026T005110Z-1-001/Ultimate Monsters/Flying/FBX/Ghost_Skull.fbx` | 3146 | 2407 | 38 | 1/1 | (5.300, 3.235, 2.398) | CharacterArmature / No (1.167), CharacterArmature / Punch (1.167), CharacterArmature / Yes (1.167), CharacterArmature / Death (0.667), CharacterArmature / Fast_Flying (0.833), CharacterArmature / Flying_Idle (1.167), CharacterArmature / Headbutt (1.167), CharacterArmature / HitReact (0.467) |
| `Ultimate Monsters-20261026T005110Z-1-001/Ultimate Monsters/Flying/FBX/Glub.fbx` | 2528 | 1350 | 13 | 1/1 | (4.586, 2.475, 2.873) | CharacterArmature / Death (0.667), CharacterArmature / Fast_Flying (0.833), CharacterArmature / Flying_Idle (1.167), CharacterArmature / Headbutt (1.167), CharacterArmature / HitReact (0.467), CharacterArmature / No (1.167), CharacterArmature / Punch (1.167), CharacterArmature / Yes (1.167) |
| `Ultimate Monsters-20261026T005110Z-1-001/Ultimate Monsters/Flying/FBX/Glub_Evolved.fbx` | 4452 | 2426 | 13 | 1/1 | (4.586, 3.778, 2.691) | CharacterArmature / Death (0.667), CharacterArmature / Fast_Flying (0.833), CharacterArmature / Flying_Idle (1.167), CharacterArmature / Headbutt (1.167), CharacterArmature / HitReact (0.467), CharacterArmature / No (1.167), CharacterArmature / Punch (1.167), CharacterArmature / Yes (1.167) |
| `Ultimate Monsters-20261026T005110Z-1-001/Ultimate Monsters/Flying/FBX/Goleling.fbx` | 3696 | 2230 | 13 | 1/1 | (5.101, 2.013, 2.611) | CharacterArmature / Death (0.667), CharacterArmature / Fast_Flying (0.833), CharacterArmature / Flying_Idle (1.167), CharacterArmature / Headbutt (1.167), CharacterArmature / HitReact (0.467), CharacterArmature / No (1.167), CharacterArmature / Punch (1.167), CharacterArmature / Yes (1.167) |
| `Ultimate Monsters-20261026T005110Z-1-001/Ultimate Monsters/Flying/FBX/Goleling_Evolved.fbx` | 5864 | 3609 | 13 | 1/1 | (5.101, 2.823, 3.063) | CharacterArmature / Death (0.667), CharacterArmature / Fast_Flying (0.833), CharacterArmature / Flying_Idle (1.167), CharacterArmature / Headbutt (1.167), CharacterArmature / HitReact (0.467), CharacterArmature / No (1.167), CharacterArmature / Punch (1.167), CharacterArmature / Yes (1.167) |
| `Ultimate Monsters-20261026T005110Z-1-001/Ultimate Monsters/Flying/FBX/Hywirl.fbx` | 3296 | 1704 | 38 | 1/1 | (3.593, 3.328, 2.525) | CharacterArmature / Death (0.667), CharacterArmature / Fast_Flying (0.833), CharacterArmature / Flying_Idle (1.167), CharacterArmature / Headbutt (1.167), CharacterArmature / HitReact (0.467), CharacterArmature / No (1.167), CharacterArmature / Punch (1.167), CharacterArmature / Yes (1.167) |
| `Ultimate Monsters-20261026T005110Z-1-001/Ultimate Monsters/Flying/FBX/Pigeon.fbx` | 3512 | 2081 | 13 | 1/1 | (4.565, 1.877, 2.531) | CharacterArmature / Death (0.667), CharacterArmature / Fast_Flying (0.833), CharacterArmature / Flying_Idle (1.167), CharacterArmature / Headbutt (1.167), CharacterArmature / HitReact (0.467), CharacterArmature / No (1.167), CharacterArmature / Punch (1.167), CharacterArmature / Yes (1.167) |
| `Ultimate Monsters-20261026T005110Z-1-001/Ultimate Monsters/Flying/FBX/Squidle.fbx` | 4880 | 2790 | 43 | 1/1 | (4.913, 2.722, 3.127) | CharacterArmature / Death (0.667), CharacterArmature / Fast_Flying (0.833), CharacterArmature / Flying_Idle (1.167), CharacterArmature / Headbutt (1.167), CharacterArmature / HitReact (0.467), CharacterArmature / No (1.167), CharacterArmature / Punch (1.167), CharacterArmature / Yes (1.167) |
| `Ultimate Monsters-20261026T005110Z-1-001/Ultimate Monsters/Flying/FBX/Tribal.fbx` | 5252 | 3490 | 38 | 1/1 | (4.050, 4.308, 2.724) | CharacterArmature / Death (0.667), CharacterArmature / Fast_Flying (0.833), CharacterArmature / Flying_Idle (1.167), CharacterArmature / Headbutt (1.167), CharacterArmature / HitReact (0.467), CharacterArmature / No (1.167), CharacterArmature / Punch (1.167), CharacterArmature / Yes (1.167) |
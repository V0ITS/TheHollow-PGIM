# Phase12C.1 — Creatures animation metadata

Source JSON authoring intent; loop/root-motion/events require importer settings and are not automatically embedded in loose FBX. Events are NOT authorized to drive game damage.

| Exact JSON | Clip | Seconds | Loop | Root motion | Authored event seconds |
|---|---|---:|---|---|---|
| `Creatures_FBX\Creatures\Beasts\Models\Anims\bat_clips.json` | Idle | 1.600 | True | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\bat_clips.json` | Hover | 1.067 | True | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\bat_clips.json` | Fly | 0.667 | True | True |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\bat_clips.json` | Dive | 1.500 | False | False | {'name': 'Bite', 'time': 0.73} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\bat_clips.json` | Screech | 1.800 | False | False | {'name': 'Screech', 'time': 0.5} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\bat_clips.json` | Hit | 0.500 | False | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\bat_clips.json` | Death | 2.000 | False | False | {'name': 'Dead', 'time': 1.3} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\bear_clips.json` | Sleep | 3.000 | True | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\bear_clips.json` | Wake | 1.500 | False | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\bear_clips.json` | Idle | 3.000 | True | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\bear_clips.json` | Walk | 1.067 | True | True |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\bear_clips.json` | Run | 0.433 | True | True |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\bear_clips.json` | Swipe | 1.000 | False | False | {'name': 'Bite', 'time': 0.42} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\bear_clips.json` | Bite | 1.000 | False | False | {'name': 'Bite', 'time': 0.4} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\bear_clips.json` | Slam | 1.400 | False | False | {'name': 'Bite', 'time': 0.77} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\bear_clips.json` | Hug | 2.000 | False | False | {'name': 'Bite', 'time': 0.73} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\bear_clips.json` | Rear | 2.700 | False | False | {'name': 'Roar', 'time': 0.9} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\bear_clips.json` | Roar | 2.000 | False | False | {'name': 'Roar', 'time': 0.3} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\bear_clips.json` | Hit | 0.467 | False | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\bear_clips.json` | Death | 2.000 | False | False | {'name': 'Dead', 'time': 1.6} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\chicken_clips.json` | Idle | 3.000 | True | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\chicken_clips.json` | Peck | 2.400 | True | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\chicken_clips.json` | Scratch | 2.000 | True | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\chicken_clips.json` | Alert | 1.200 | False | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\chicken_clips.json` | Call | 1.200 | False | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\chicken_clips.json` | Walk | 0.600 | True | True |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\chicken_clips.json` | Run | 0.333 | True | True |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\chicken_clips.json` | Flap | 1.000 | False | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\chicken_clips.json` | Hit | 0.500 | False | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\chicken_clips.json` | Death | 1.500 | False | False | {'name': 'Dead', 'time': 1.2} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\chicken_clips.json` | Sleep | 3.000 | True | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\chicken_clips.json` | Wake | 1.200 | False | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\cow_clips.json` | Idle | 4.100 | True | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\cow_clips.json` | Graze | 5.133 | True | True |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\cow_clips.json` | Alert | 1.533 | False | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\cow_clips.json` | Call | 1.533 | False | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\cow_clips.json` | Walk | 1.233 | True | True |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\cow_clips.json` | Trot | 0.700 | True | True |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\cow_clips.json` | Run | 0.467 | True | True |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\cow_clips.json` | Hit | 0.500 | False | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\cow_clips.json` | Death | 2.267 | False | False | {'name': 'Dead', 'time': 1.9543234123348159} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\cow_clips.json` | Sleep | 4.100 | True | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\cow_clips.json` | Wake | 2.067 | False | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\deer_clips.json` | Idle | 4.000 | True | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\deer_clips.json` | Graze | 5.000 | True | True |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\deer_clips.json` | Alert | 1.500 | False | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\deer_clips.json` | Walk | 1.200 | True | True |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\deer_clips.json` | Trot | 0.667 | True | True |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\deer_clips.json` | Run | 0.467 | True | True |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\deer_clips.json` | Attack | 1.200 | False | False | {'name': 'Bite', 'time': 0.5} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\deer_clips.json` | Hit | 0.500 | False | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\deer_clips.json` | Death | 2.200 | False | False | {'name': 'Dead', 'time': 1.9} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\deer_clips.json` | Sleep | 4.000 | True | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\deer_clips.json` | Wake | 2.000 | False | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\dragon_clips.json` | Idle | 4.000 | True | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\dragon_clips.json` | Walk | 1.600 | True | True |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\dragon_clips.json` | Run | 0.800 | True | True |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\dragon_clips.json` | Bite | 1.400 | False | False | {'name': 'Bite', 'time': 0.63} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\dragon_clips.json` | Claw | 1.200 | False | False | {'name': 'Bite', 'time': 0.53} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\dragon_clips.json` | TailSweep | 1.800 | False | False | {'name': 'Bite', 'time': 0.8} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\dragon_clips.json` | Fire | 2.500 | False | False | {'name': 'Fire', 'time': 0.9}, {'name': 'FireEnd', 'time': 2.0} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\dragon_clips.json` | Roar | 2.200 | False | False | {'name': 'Roar', 'time': 0.6} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\dragon_clips.json` | Hit | 0.600 | False | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\dragon_clips.json` | Death | 3.000 | False | False | {'name': 'Dead', 'time': 2.0} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\dragon_clips.json` | Takeoff | 2.200 | False | True | {'name': 'TakeOff', 'time': 0.63} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\dragon_clips.json` | Fly | 1.200 | True | True |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\dragon_clips.json` | Glide | 2.000 | True | True |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\dragon_clips.json` | Land | 2.400 | False | True | {'name': 'Land', 'time': 1.4} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\eagle_clips.json` | Idle | 6.000 | True | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\eagle_clips.json` | Walk | 1.333 | True | True |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\eagle_clips.json` | TakeOff | 2.000 | False | True |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\eagle_clips.json` | Fly | 0.800 | True | True |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\eagle_clips.json` | Glide | 3.000 | True | True |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\eagle_clips.json` | Dive | 2.600 | False | True | {'name': 'Strike', 'time': 1.2666666666666666} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\eagle_clips.json` | Land | 2.200 | False | True |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\eagle_clips.json` | Screech | 2.000 | False | False | {'name': 'Screech', 'time': 0.5333333333333333} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\eagle_clips.json` | Hit | 0.600 | False | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\eagle_clips.json` | Death | 2.500 | False | False | {'name': 'Dead', 'time': 1.0} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\goat_clips.json` | Idle | 3.033 | True | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\goat_clips.json` | Graze | 3.800 | True | True |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\goat_clips.json` | Alert | 1.133 | False | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\goat_clips.json` | Call | 1.133 | False | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\goat_clips.json` | Walk | 0.900 | True | True |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\goat_clips.json` | Trot | 0.500 | True | True |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\goat_clips.json` | Run | 0.367 | True | True |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\goat_clips.json` | Attack | 0.900 | False | False | {'name': 'Bite', 'time': 0.3807886552931954} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\goat_clips.json` | Hit | 0.367 | False | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\goat_clips.json` | Death | 1.667 | False | False | {'name': 'Dead', 'time': 1.4469968901141423} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\goat_clips.json` | Sleep | 3.033 | True | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\goat_clips.json` | Wake | 1.533 | False | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\horse_clips.json` | Idle | 4.367 | True | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\horse_clips.json` | Graze | 5.467 | True | True |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\horse_clips.json` | Alert | 1.633 | False | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\horse_clips.json` | Call | 1.633 | False | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\horse_clips.json` | Walk | 1.300 | True | True |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\horse_clips.json` | Trot | 0.733 | True | True |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\horse_clips.json` | Run | 0.500 | True | True |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\horse_clips.json` | Hit | 0.533 | False | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\horse_clips.json` | Death | 2.400 | False | False | {'name': 'Dead', 'time': 2.081345718519631} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\horse_clips.json` | Sleep | 4.367 | True | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\horse_clips.json` | Wake | 2.200 | False | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\hydra_clips.json` | Idle | 4.000 | True | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\hydra_clips.json` | Walk | 1.333 | True | True |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\hydra_clips.json` | Run | 0.667 | True | True |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\hydra_clips.json` | Bite | 1.400 | False | False | {'name': 'Bite', 'time': 0.6} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\hydra_clips.json` | TripleBite | 2.400 | False | False | {'name': 'Bite', 'time': 0.6}, {'name': 'Bite2', 'time': 1.2}, {'name': 'Bite3', 'time': 1.8} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\hydra_clips.json` | TailSweep | 1.800 | False | False | {'name': 'Bite', 'time': 0.8} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\hydra_clips.json` | Roar | 2.200 | False | False | {'name': 'Roar', 'time': 0.6} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\hydra_clips.json` | Hit | 0.600 | False | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\hydra_clips.json` | Death | 3.000 | False | False | {'name': 'Dead', 'time': 2.3} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\leech_clips.json` | Idle | 3.000 | True | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\leech_clips.json` | Crawl | 2.000 | True | True |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\leech_clips.json` | Lunge | 2.200 | False | False | {'name': 'Bite', 'time': 0.6}, {'name': 'Drain', 'time': 1.1}, {'name': 'Drain2', 'time': 1.5} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\leech_clips.json` | Hit | 0.500 | False | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\leech_clips.json` | Death | 2.000 | False | False | {'name': 'Dead', 'time': 1.6} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\mammoth_clips.json` | Sleep | 4.000 | True | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\mammoth_clips.json` | Wake | 2.000 | False | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\mammoth_clips.json` | Idle | 3.000 | True | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\mammoth_clips.json` | Walk | 1.600 | True | True |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\mammoth_clips.json` | Run | 0.800 | True | True |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\mammoth_clips.json` | Charge | 0.667 | True | True |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\mammoth_clips.json` | Trumpet | 2.000 | False | False | {'name': 'Roar', 'time': 0.6} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\mammoth_clips.json` | TuskSwipe | 1.200 | False | False | {'name': 'Bite', 'time': 0.5} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\mammoth_clips.json` | Stomp | 1.600 | False | False | {'name': 'Bite', 'time': 1.03} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\mammoth_clips.json` | Graze | 4.000 | True | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\mammoth_clips.json` | Hit | 0.500 | False | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\mammoth_clips.json` | Death | 2.500 | False | False | {'name': 'Dead', 'time': 2.2} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\ooze_clips.json` | Idle | 3.000 | True | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\ooze_clips.json` | Crawl | 2.000 | True | True |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\ooze_clips.json` | Lash | 1.333 | False | False | {'name': 'Hit', 'time': 0.6666666666666666} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\ooze_clips.json` | Grab | 1.467 | False | False | {'name': 'Hit', 'time': 0.6} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\ooze_clips.json` | Engulf | 2.667 | False | False | {'name': 'Grab', 'time': 0.7333333333333333}, {'name': 'Engulf', 'time': 1.5333333333333334} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\ooze_clips.json` | Spit | 1.467 | False | False | {'name': 'Spit', 'time': 0.7} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\ooze_clips.json` | Hit | 0.800 | False | False | {'name': 'Hurt', 'time': 0.06666666666666667} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\ooze_clips.json` | Death | 2.333 | False | False | {'name': 'Dead', 'time': 1.8666666666666667} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\ooze_clips.json` | Puddle | 3.000 | True | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\ooze_clips.json` | Rise | 1.667 | False | False | {'name': 'Risen', 'time': 1.0} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\ooze_clips.json` | Split | 2.500 | False | False | {'name': 'Split', 'time': 1.9333333333333333} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\ooze_clips.json` | Reform | 1.667 | False | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\pig_clips.json` | Idle | 2.633 | True | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\pig_clips.json` | Graze | 3.300 | True | True |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\pig_clips.json` | Alert | 1.000 | False | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\pig_clips.json` | Call | 1.000 | False | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\pig_clips.json` | Walk | 0.800 | True | True |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\pig_clips.json` | Trot | 0.433 | True | True |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\pig_clips.json` | Run | 0.300 | True | True |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\pig_clips.json` | Hit | 0.333 | False | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\pig_clips.json` | Death | 1.433 | False | False | {'name': 'Dead', 'time': 1.2505406830647292} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\pig_clips.json` | Sleep | 2.633 | True | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\pig_clips.json` | Wake | 1.300 | False | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\rat_clips.json` | Idle | 3.000 | True | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\rat_clips.json` | Rear | 2.800 | False | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\rat_clips.json` | Walk | 0.533 | True | True |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\rat_clips.json` | Run | 0.333 | True | True |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\rat_clips.json` | Bite | 0.800 | False | False | {'name': 'Bite', 'time': 0.4} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\rat_clips.json` | Lunge | 1.200 | False | True | {'name': 'Bite', 'time': 0.73} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\rat_clips.json` | Threat | 2.000 | False | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\rat_clips.json` | Hit | 0.400 | False | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\rat_clips.json` | Death | 1.800 | False | False | {'name': 'Dead', 'time': 1.6} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\rat_clips.json` | GetUp | 1.100 | False | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\rhino_clips.json` | Sleep | 3.000 | True | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\rhino_clips.json` | Wake | 1.500 | False | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\rhino_clips.json` | Idle | 2.500 | True | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\rhino_clips.json` | Walk | 1.000 | True | True |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\rhino_clips.json` | Run | 0.533 | True | True |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\rhino_clips.json` | Charge | 0.333 | True | True |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\rhino_clips.json` | Gore | 1.000 | False | False | {'name': 'Bite', 'time': 0.45} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\rhino_clips.json` | Paw | 1.200 | True | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\rhino_clips.json` | Daze | 2.000 | True | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\rhino_clips.json` | Stamp | 1.300 | False | False | {'name': 'Bite', 'time': 1.0} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\rhino_clips.json` | Roar | 1.500 | False | False | {'name': 'Roar', 'time': 0.3} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\rhino_clips.json` | Hit | 0.400 | False | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\rhino_clips.json` | Death | 2.000 | False | False | {'name': 'Dead', 'time': 1.6} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\sheep_clips.json` | Idle | 2.767 | True | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\sheep_clips.json` | Graze | 3.467 | True | True |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\sheep_clips.json` | Alert | 1.033 | False | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\sheep_clips.json` | Call | 1.033 | False | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\sheep_clips.json` | Walk | 0.833 | True | True |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\sheep_clips.json` | Trot | 0.467 | True | True |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\sheep_clips.json` | Run | 0.333 | True | True |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\sheep_clips.json` | Hit | 0.333 | False | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\sheep_clips.json` | Death | 1.533 | False | False | {'name': 'Dead', 'time': 1.3163586137523466} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\sheep_clips.json` | Sleep | 2.767 | True | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\sheep_clips.json` | Wake | 1.400 | False | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\turtle_clips.json` | Idle | 4.000 | True | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\turtle_clips.json` | Walk | 1.600 | True | True |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\turtle_clips.json` | Bite | 1.100 | False | False | {'name': 'Bite', 'time': 0.53} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\turtle_clips.json` | Withdraw | 1.200 | False | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\turtle_clips.json` | Emerge | 1.400 | False | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\turtle_clips.json` | Hit | 0.500 | False | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\turtle_clips.json` | Death | 2.500 | False | False | {'name': 'Dead', 'time': 2.0} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\warg_clips.json` | Idle | 4.000 | True | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\warg_clips.json` | IdlePant | 3.000 | True | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\warg_clips.json` | Walk | 0.933 | True | True |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\warg_clips.json` | Trot | 0.600 | True | True |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\warg_clips.json` | Run | 0.467 | True | True |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\warg_clips.json` | Bite | 1.200 | False | False | {'name': 'Bite', 'time': 0.5} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\warg_clips.json` | Lunge | 1.600 | False | True | {'name': 'Bite', 'time': 0.93} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\warg_clips.json` | Threat | 2.400 | False | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\warg_clips.json` | Howl | 3.500 | False | False | {'name': 'Howl', 'time': 0.8} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\warg_clips.json` | Hit | 0.500 | False | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\warg_clips.json` | Death | 2.200 | False | False | {'name': 'Dead', 'time': 1.9} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\warg_clips.json` | GetUp | 1.500 | False | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\wolf_clips.json` | Idle | 4.000 | True | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\wolf_clips.json` | IdlePant | 3.000 | True | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\wolf_clips.json` | Walk | 0.800 | True | True |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\wolf_clips.json` | Trot | 0.533 | True | True |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\wolf_clips.json` | Run | 0.400 | True | True |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\wolf_clips.json` | Bite | 1.100 | False | False | {'name': 'Bite', 'time': 0.47} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\wolf_clips.json` | Lunge | 1.500 | False | True | {'name': 'Bite', 'time': 0.87} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\wolf_clips.json` | Threat | 2.400 | False | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\wolf_clips.json` | Howl | 3.500 | False | False | {'name': 'Howl', 'time': 0.8} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\wolf_clips.json` | Hit | 0.500 | False | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\wolf_clips.json` | Death | 2.200 | False | False | {'name': 'Dead', 'time': 1.9} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\wolf_clips.json` | GetUp | 1.500 | False | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\zombiewolf_clips.json` | Idle | 4.000 | True | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\zombiewolf_clips.json` | IdlePant | 3.000 | True | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\zombiewolf_clips.json` | Walk | 0.800 | True | True |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\zombiewolf_clips.json` | Trot | 0.533 | True | True |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\zombiewolf_clips.json` | Run | 0.400 | True | True |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\zombiewolf_clips.json` | Bite | 1.100 | False | False | {'name': 'Bite', 'time': 0.47} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\zombiewolf_clips.json` | Lunge | 1.500 | False | True | {'name': 'Bite', 'time': 0.87} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\zombiewolf_clips.json` | Threat | 2.400 | False | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\zombiewolf_clips.json` | Howl | 3.500 | False | False | {'name': 'Howl', 'time': 0.8} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\zombiewolf_clips.json` | Hit | 0.500 | False | False |  |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\zombiewolf_clips.json` | Death | 2.200 | False | False | {'name': 'Dead', 'time': 1.9} |
| `Creatures_FBX\Creatures\Beasts\Models\Anims\zombiewolf_clips.json` | GetUp | 1.500 | False | False |  |
| `Creatures_FBX\Creatures\Insectoids\Models\Anims\broodmother_clips.json` | Idle | 3.900 | True | False |  |
| `Creatures_FBX\Creatures\Insectoids\Models\Anims\broodmother_clips.json` | Walk | 1.333 | True | True |  |
| `Creatures_FBX\Creatures\Insectoids\Models\Anims\broodmother_clips.json` | Hit | 0.667 | False | False |  |
| `Creatures_FBX\Creatures\Insectoids\Models\Anims\broodmother_clips.json` | Death | 2.600 | False | False | {'name': 'Dead', 'time': 2.2} |
| `Creatures_FBX\Creatures\Insectoids\Models\Anims\broodmother_clips.json` | GetUp | 1.600 | False | False |  |
| `Creatures_FBX\Creatures\Insectoids\Models\Anims\broodmother_clips.json` | Bite | 1.500 | False | False | {'name': 'Bite', 'time': 0.625} |
| `Creatures_FBX\Creatures\Insectoids\Models\Anims\broodmother_clips.json` | Threat | 3.133 | False | False |  |
| `Creatures_FBX\Creatures\Insectoids\Models\Anims\broodmother_clips.json` | Spawn | 4.200 | False | False | {'name': 'Spawn', 'time': 3.0} |
| `Creatures_FBX\Creatures\Insectoids\Models\Anims\centipede_clips.json` | Idle | 3.000 | True | False |  |
| `Creatures_FBX\Creatures\Insectoids\Models\Anims\centipede_clips.json` | Walk | 0.900 | True | True |  |
| `Creatures_FBX\Creatures\Insectoids\Models\Anims\centipede_clips.json` | Run | 0.600 | True | True |  |
| `Creatures_FBX\Creatures\Insectoids\Models\Anims\centipede_clips.json` | Threat | 2.500 | False | False |  |
| `Creatures_FBX\Creatures\Insectoids\Models\Anims\centipede_clips.json` | Bite | 1.200 | False | False | {'name': 'Bite', 'time': 0.55} |
| `Creatures_FBX\Creatures\Insectoids\Models\Anims\centipede_clips.json` | Burrow | 2.500 | False | True | {'name': 'Burrow', 'time': 0.567} |
| `Creatures_FBX\Creatures\Insectoids\Models\Anims\centipede_clips.json` | Emerge | 2.500 | False | True | {'name': 'Emerge', 'time': 0.583} |
| `Creatures_FBX\Creatures\Insectoids\Models\Anims\centipede_clips.json` | Hit | 0.500 | False | False |  |
| `Creatures_FBX\Creatures\Insectoids\Models\Anims\centipede_clips.json` | Death | 2.000 | False | False | {'name': 'Dead', 'time': 1.85} |
| `Creatures_FBX\Creatures\Insectoids\Models\Anims\centipede_clips.json` | GetUp | 1.500 | False | False |  |
| `Creatures_FBX\Creatures\Insectoids\Models\Anims\spiderling_clips.json` | Idle | 2.100 | True | False |  |
| `Creatures_FBX\Creatures\Insectoids\Models\Anims\spiderling_clips.json` | Walk | 0.333 | True | True |  |
| `Creatures_FBX\Creatures\Insectoids\Models\Anims\spiderling_clips.json` | Run | 0.200 | True | True |  |
| `Creatures_FBX\Creatures\Insectoids\Models\Anims\spiderling_clips.json` | Hit | 0.367 | False | False |  |
| `Creatures_FBX\Creatures\Insectoids\Models\Anims\spiderling_clips.json` | Death | 1.667 | False | False | {'name': 'Dead', 'time': 1.4} |
| `Creatures_FBX\Creatures\Insectoids\Models\Anims\spiderling_clips.json` | GetUp | 1.000 | False | False |  |
| `Creatures_FBX\Creatures\Insectoids\Models\Anims\spiderling_clips.json` | Bite | 0.833 | False | False | {'name': 'Bite', 'time': 0.34722222222222227} |
| `Creatures_FBX\Creatures\Insectoids\Models\Anims\spider_clips.json` | GetUp | 1.333 | False | False |  |
| `Creatures_FBX\Creatures\Insectoids\Models\Anims\spider_clips.json` | Idle | 3.000 | True | False |  |
| `Creatures_FBX\Creatures\Insectoids\Models\Anims\spider_clips.json` | Walk | 0.800 | True | True |  |
| `Creatures_FBX\Creatures\Insectoids\Models\Anims\spider_clips.json` | Run | 0.400 | True | True |  |
| `Creatures_FBX\Creatures\Insectoids\Models\Anims\spider_clips.json` | Hit | 0.500 | False | False |  |
| `Creatures_FBX\Creatures\Insectoids\Models\Anims\spider_clips.json` | Death | 2.000 | False | False | {'name': 'Dead', 'time': 1.75} |
| `Creatures_FBX\Creatures\Insectoids\Models\Anims\spider_clips.json` | Bite | 1.200 | False | False | {'name': 'Bite', 'time': 0.5} |
| `Creatures_FBX\Creatures\Insectoids\Models\Anims\spider_clips.json` | Strike | 1.333 | False | False | {'name': 'Strike', 'time': 0.73} |
| `Creatures_FBX\Creatures\Insectoids\Models\Anims\spider_clips.json` | WebSpit | 1.600 | False | False | {'name': 'Spit', 'time': 0.67} |
| `Creatures_FBX\Creatures\Insectoids\Models\Anims\spider_clips.json` | Threat | 2.400 | False | False |  |
| `Creatures_FBX\Creatures\Insectoids\Models\Anims\wasp_clips.json` | Idle | 2.000 | True | False |  |
| `Creatures_FBX\Creatures\Insectoids\Models\Anims\wasp_clips.json` | Fly | 1.000 | True | True |  |
| `Creatures_FBX\Creatures\Insectoids\Models\Anims\wasp_clips.json` | Threat | 1.600 | False | False |  |
| `Creatures_FBX\Creatures\Insectoids\Models\Anims\wasp_clips.json` | Sting | 1.300 | False | False | {'name': 'Sting', 'time': 0.6} |
| `Creatures_FBX\Creatures\Insectoids\Models\Anims\wasp_clips.json` | Dive | 1.800 | False | False | {'name': 'Sting', 'time': 0.9} |
| `Creatures_FBX\Creatures\Insectoids\Models\Anims\wasp_clips.json` | Hit | 0.500 | False | False |  |
| `Creatures_FBX\Creatures\Insectoids\Models\Anims\wasp_clips.json` | Death | 2.000 | False | False | {'name': 'Dead', 'time': 1.75} |
| `Creatures_FBX\Creatures\Insectoids\Models\Anims\wasp_clips.json` | GetUp | 1.500 | False | False |  |
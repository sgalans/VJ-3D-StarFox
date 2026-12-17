# Sons i música que cal trobar

Tots els fitxers van a `Assets/Resources/Audio/`, els efectes a `SFX` i les músiques a `Music`. El nom ha de ser exactament el de la taula; l'extensió pot ser `.wav`, `.ogg` o `.mp3`. Si un fitxer encara no hi és, aquell so no sona i surt un avís a la consola, però el joc funciona. El volum de cada so es pot ajustar a la taula de `AudioManager.cs`.

**Estat:** els 24 efectes ja hi són, en `.wav`. Són sons sintetitzats per codi, d'estil retro (ones quadrades, escombrades de to i soroll filtrat), i es poden substituir per uns altres amb el mateix nom. Les músiques del menú, el nivell i el boss són fitxers `.mp3` triats per l'equip, i les tonades de victòria i de game over s'han compost i sintetitzat per codi com els efectes. Ja no en falta cap.

## Música (`Assets/Resources/Audio/Music`)

| Fitxer | Quan sona | Com hauria de ser |
|---|---|---|
| `music_menu` | Al menú principal | En bucle, tranquil·la, 1–2 min |
| `music_level` | Durant el nivell (ciutat i bosc) | En bucle, èpica i amb ritme, 2–3 min |
| `music_boss` | Des que comença la persecució del boss fins que mor | En bucle, més tensa i ràpida |
| `music_victory` | Quan surt el panell de VICTORY | Tonada curta d'una sola vegada, 3–8 s |
| `music_game_over` | Quan surt el panell de GAME OVER | Tonada curta i trista, d'una sola vegada, 3–8 s |

## Menús (`Assets/Resources/Audio/SFX`)

| Fitxer | Quan sona | Com hauria de ser |
|---|---|---|
| `ui_hover` | En passar el ratolí per un botó o moure's amb les fletxes | Clic molt curt i suau |
| `ui_click` | En prémer un botó (i Esc als panells de controls i crèdits) | Clic de confirmació |
| `ui_pause` | En posar i treure la pausa amb Esc | "Bip" curt |

## Nau del jugador

| Fitxer | Quan sona | Com hauria de ser |
|---|---|---|
| `laser_shot` | Cada tret de làser (nivells 0 i 1) | "Piu" molt curt, sona moltes vegades seguides |
| `laser_shot_strong` | Cada tret de làser al nivell 2 | Com l'anterior, però més greu i potent |
| `bomb_launch` | En llançar una bomba | "Fiuu" de llançament |
| `bomb_explosion` | Quan la bomba explota | Explosió gran |
| `barrel_roll` | En fer el barrel roll (Espai) | "Whoosh" ràpid |
| `shot_deflect` | Quan un tret enemic rebota en el barrel roll | "Ting" metàl·lic |
| `player_hit` | Quan la nau rep mal (tret, obstacle, cartell, mazo) | Cop sec o impacte |
| `shield_low` | Quan l'escut baixa del 25 % | Alarma curta, 2–3 bips |
| `player_explosion` | Quan la nau es destrueix | Explosió gran |

## Enemics i objectius

| Fitxer | Quan sona | Com hauria de ser |
|---|---|---|
| `enemy_shot` | Quan dispara un enemic (naus, torretes, boss) | Tret curt, diferent del làser del jugador |
| `target_hit` | Quan un tret toca un enemic però no el mata | Impacte curt |
| `enemy_explosion` | Quan es destrueix un enemic | Explosió mitjana i curta |

## Ítems i nivell

| Fitxer | Quan sona | Com hauria de ser |
|---|---|---|
| `pickup_shield` | En recollir el Supply Ring | So de recuperació, ascendent |
| `pickup_laser` | En recollir el Laser upgrade | So de millora, "power up" |
| `pickup_bomb` | En recollir una bomba extra | So de recollir |
| `checkpoint` | Quan surt el cartell CHECKPOINT | Campaneta o tonada molt curta |

## Boss

| Fitxer | Quan sona | Com hauria de ser |
|---|---|---|
| `boss_weakpoint_appear` | Quan surt un orbe o s'encenen els ulls | So màgic que puja |
| `boss_weakpoint_destroyed` | Quan es destrueix un orbe o un ull | Explosió màgica, més forta que la d'un enemic |
| `boss_mace_raise` | Quan el mazo s'aixeca (l'avís) | So greu de càrrega |
| `boss_mace_swing` | Quan el mazo escombra | "Whoosh" pesat |
| `boss_explosion` | Quan el boss mor | Explosió molt gran i llarga |

En total: 5 músiques i 24 efectes.

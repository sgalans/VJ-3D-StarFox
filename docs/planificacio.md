# Planificació

El projecte es divideix en quatre sprints curts, un per cada part del desenvolupament. Cada sprint és un milestone de GitHub i cada tasca una issue del tauler "StarFox - Issue board".

| Sprint | Dates | Objectiu |
|---|---|---|
| Sprint 1 - Base jugable | 10/12 – 12/12 | Raïl amb corbes, nau, làsers, bombes, escut, vides, mort i game over |
| Sprint 2 - Joc complet | 13/12 – 14/12 | 3 enemics, obstacles, edificis, nivell de 5 min, checkpoints, boss, victòria i tecles 0–3 |
| Sprint 3 - Part bàsica i feedback | 15/12 – 16/12 | Menú, crèdits, HUD, pausa, 3 ítems, barrel roll, partícules, sons, música i transicions |
| Sprint 4 - Polir i entrega | 17/12 – 18/12 | Bugs, art coherent, neteja, build final, vídeo, memòria i zip |

## Diagrama de Gantt (planificat)

```mermaid
gantt
    title Planificació del projecte
    dateFormat YYYY-MM-DD
    axisFormat %d/%m

    section Sprint 1
    Raïl amb rectes i corbes        :s1a, 2026-12-10, 1d
    Nau, apuntat i càmera           :s1b, 2026-12-11, 1d
    Làsers i bombes                 :s1c, 2026-12-12, 1d
    Escut, vides, mort i game over  :s1d, 2026-12-12, 1d

    section Sprint 2
    3 enemics                       :s2a, 2026-12-13, 1d
    Obstacles i edificis            :s2b, 2026-12-13, 1d
    Nivell, checkpoints i tecles 0-3:s2c, 2026-12-14, 1d
    Boss i victòria                 :s2d, 2026-12-14, 1d

    section Sprint 3
    Menú, crèdits, HUD i pausa      :s3a, 2026-12-15, 1d
    Ítems i barrel roll             :s3b, 2026-12-15, 1d
    Partícules, so i transicions    :s3c, 2026-12-16, 1d

    section Sprint 4
    Bugs, art i build final         :s4a, 2026-12-17, 1d
    Vídeo demo                      :s4b, 2026-12-17, 1d
    Memòria i entrega               :s4c, 2026-12-18, 1d

    section Builds
    Build joc jugable               :milestone, b1, 2026-12-14, 0d
    Build part bàsica               :milestone, b2, 2026-12-15, 0d
    Build final                     :milestone, b3, 2026-12-17, 0d
```

## Seguiment real

Es completa en tancar cada sprint.

| Sprint | Estat | Notes |
|---|---|---|
| Sprint 1 | Fet l'11/12 (un dia abans del previst) | Seguit amb branques i PRs (#2–#9). Les issues es van crear després per tenir-ho tot al tauler. Primera build (v0.1) l'11/12, abans del previst. |
| Sprint 2 | En curs | Enemic 1 i torreta fets l'11/12, abans de començar el sprint. |
| Sprint 3 | Pendent | |
| Sprint 4 | Pendent | |

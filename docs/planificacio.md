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

## Diagrama de Gantt (real)

Cada tasca surt el dia que es va fusionar la seva PR a `develop`.

```mermaid
gantt
    title Seguiment real del projecte
    dateFormat YYYY-MM-DD
    axisFormat %d/%m

    section Sprint 1
    Raïl, nau, làsers i bombes        :done, r1a, 2026-12-10, 1d
    Escut, vides, mort i game over    :done, r1b, 2026-12-11, 1d

    section Sprint 2
    Enemic de cara i torreta          :done, r2a, 2026-12-11, 1d
    Ziga-zaga, obstacles i edificis   :done, r2b, 2026-12-12, 1d
    Nivell complet                    :done, r2c, 2026-12-12, 1d
    Boss, checkpoints i victòria      :done, r2d, 2026-12-13, 1d
    Tecles 0-3                        :done, r2e, 2026-12-13, 1d

    section Sprint 3
    Ítems i barrel roll               :done, r3a, 2026-12-14, 1d
    HUD, menú principal i pausa       :done, r3b, 2026-12-14, 1d
    Partícules i transicions          :done, r3c, 2026-12-16, 1d
    Sons i música                     :done, r3d, 2026-12-17, 1d

    section Sprint 4
    Millores del boss                 :done, r4a, 2026-12-17, 1d
    Cel i castell del tercer tram     :done, r4b, 2026-12-17, 1d

    section Builds
    v0.1                              :milestone, done, rb1, 2026-12-11, 0d
    v0.2                              :milestone, done, rb2, 2026-12-13, 0d
```

## Seguiment real

Es completa en tancar cada sprint.

| Sprint | Previst | Real | Notes |
|---|---|---|---|
| Sprint 1 | 10/12 – 12/12 | 10/12 – 11/12 | Acabat un dia abans del previst. Seguit amb branques i PRs (#2–#7). Les issues es van crear l'11/12, quan la feina ja estava feta, per tenir-ho tot al tauler. |
| Sprint 2 | 13/12 – 14/12 | 11/12 – 13/12 | Acabat un dia abans. Els dos primers enemics (#8 i #9) i la primera build (v0.1) es van fer l'11/12. La build v0.2, amb el joc jugable de principi a final, és del 13/12. |
| Sprint 3 | 15/12 – 16/12 | 14/12 – 17/12 | Començat un dia abans i acabat un dia tard. Els ítems, el barrel roll, el HUD i els menús es van fer el 14/12, i les partícules i les transicions el 16/12. Els sons i la música es van fusionar el 17/12. El contingut dels crèdits encara falta. |
| Sprint 4 | 17/12 – 18/12 | En curs | Fetes les millores del boss (#80), el cel (#86) i el castell (#87), que no eren a la planificació inicial. Es van afegir perquè el tercer tram del nivell no tenia decoració. |

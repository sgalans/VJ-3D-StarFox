# Registre de desenvolupament

Una entrada per funcionalitat: què fa, com funciona, quin concepte de teoria aplica i quines decisions s'han pres o descartat. Les seccions "Descripció del projecte" i "Metodologia" de la memòria surten d'aquí.

Estat: **pas 1 (nucli jugable)**, amb art i sons provisionals. Les seccions marcades amb *(pendent)* encara no estan fetes.

---

## Estructura general

- **Què fa:** el joc té tres escenes (`Menu`, `Game`, `Credits`). Cada escena només conté un objecte `Bootstrap`, que guarda les referències als assets i construeix la pantalla per codi.
- **Com funciona:** el codi està dividit en dues parts:
  - `Logic/`: regles en C# pur (escut, vides, raïl, checkpoints, barrel roll), sense dependre d'Unity. Es pot provar amb tests automàtics (`Assets/Tests`).
  - `Runtime/`: els `MonoBehaviour` que fan servir aquestes regles dins del joc.
- **Decisions:** construir-ho per codi permet canviar el nivell sense tocar l'escena i evita conflictes de git amb els fitxers `.unity`. S'ha descartat muntar el nivell a mà a l'editor.

## Raïl amb corbes

- **Què fa:** la nau segueix un camí fix d'uns 8 km, amb trams rectes i girs de 30° a 90° a dreta i esquerra.
- **Com funciona:** `RailPath` encadena trams rectes i arcs de circumferència sobre el pla XZ. Donada una distància recorreguda, retorna la posició i l'orientació en aquell punt. Un "anchor" avança a velocitat constant (28 m/s); la nau i la càmera en són fills. El traçat es defineix a `LevelLayout.BuildPath()`.
- **Teoria:** §4 Física, cinemàtica bàsica (p = p0 + v·Δt aplicat a la distància sobre el camí).
- **Decisions:** el professor valora les corbes, i per això s'ha descartat el raïl recte en +Z. Parametritzar per distància fa que els checkpoints, els enemics i les tecles de depuració funcionin igual a les corbes i als trams rectes.

## Nau del jugador: moviment i apuntat

- **Què fa:** amb WASD, la nau es mou dins d'un rectangle al voltant del raïl. Amb el ratolí s'apunta amb una retícula.
- **Com funciona:** `PlayerShip` limita l'offset local (X, Y) als límits `HalfBounds`. El punt d'apuntat és el punt a 70 m sobre el raig que passa pel cursor. La nau s'inclina (*bank*) en moure's de costat i s'encabrita en moure's amunt o avall.
- **Teoria:** §6 Animació. La inclinació i l'orientació s'interpolen amb `Lerp`/`Slerp` (quaternions) i un factor `1 - e^(-k·dt)`, que dona un *ease-out* independent dels FPS.
- **Decisions:** s'ha triat el nou Input System (`Keyboard.current`, `Mouse.current`).

## Càmera

- **Què fa:** és una càmera en tercera persona que segueix el raïl i s'inclina lleugerament cap a la nau.
- **Com funciona:** `ShipCamera` interpola la posició (`Lerp`) i la rotació (`Slerp`) cap a la posició desitjada. Després d'una mort o d'un salt de depuració, hi salta directament.
- **Teoria:** §6 Animació (interpolació de quaternions, SLERP).

## Armes: làsers i bombes

- **Què fa:**
  - Clic esquerre: làsers. Tenen tres nivells: simple, doble i *hyper*.
  - Clic dret: bomba. Vola fins a la retícula, explota fent mal en un radi de 14 m i esborra els trets enemics.
- **Com funciona:** `Projectile` és un tret recte que detecta els impactes amb triggers. `Bomb` fa servir `Physics.OverlapSphere` en explotar.
- **Teoria:** §4 Física. Trajectòria fixa; detecció de col·lisions amb volums envolupants (esfera i capsa).

## Escut, vides, mort i game over

- **Què fa:**
  - L'escut (100) baixa en rebre mal. Si arriba a 0, es perd una vida.
  - Amb vides restants, es reprèn des de l'últim checkpoint. Sense vides, és game over.
  - La millora del làser es perd en morir.
- **Com funciona:** `ShipStats` guarda l'escut, les vides, les bombes i el nivell de làser. `GameManager` és una màquina d'estats (`Playing`, `Dying`, `GameOver`, `Victory`), amb un fos a negre entre estats.
- **Teoria:** §5 IA, màquines d'estats finits (també fan servir per a la lògica del joc).
- **Decisions:** després de reaparèixer hi ha 1,5 s d'invulnerabilitat, per no morir en bucle.

## Checkpoints i tecles de depuració

- **Què fa:**
  - Hi ha dos checkpoints, a un 36 % i a un 68 % del raïl.
  - Tecles `0`–`3`: inici, checkpoint 1, checkpoint 2 i boss.
  - `F1`: invencibilitat, útil per gravar la demo.
- **Com funciona:** `CheckpointTracker` guarda distàncies sobre el raïl i recorda l'últim checkpoint superat. `LevelLayout.JumpDistance` tradueix cada tecla a una distància, i `GameManager` reinicia el nivell des d'aquella distància. Els objectes d'abans d'aquest punt no es creen, perquè la nau no reaparegui dins d'un obstacle.

## Nivell i elements decoratius

- **Què fa:** el nivell té tres zones amb colors propis (camps i ciutat, canyó desèrtic, base industrial), amb edificis laterals sòlids, ponts i asteroides decoratius. Dura una mica menys de 5 minuts, més el boss.
- **Com funciona:** `LevelBuilder` munta el terra, els edificis i els esdeveniments de `LevelEvents`. Fa servir una llavor fixa, de manera que el nivell és sempre igual, tal com demana l'enunciat. Els edificis i obstacles porten `Obstacle`, que fa mal a la nau en tocar-los.
- **Decisions:** la llavor aleatòria és fixa perquè el disseny no pot ser procedural, però així no cal col·locar centenars d'objectes a mà.

## Enemics

- **Fighter** (esquadrons en V): venen de cara pel raïl, fan ziga-zaga i disparen de tant en tant. Es mouen en coordenades del raïl, i per això segueixen les corbes.
  - **Teoria:** §5 IA, patrons de moviment (trajectòria fixa més oscil·lació).
- **Turret** (canó a terra): gira cap al jugador i dispara apuntant on serà, és a dir, anticipant el seu moviment.
  - **Teoria:** §5 IA, *tracking* que té en compte el moviment de l'objectiu (substituir J per J + V·Δt).
- **Chaser** (as enemic): avança el jugador per darrere, es queda al davant fent ràfegues i escapa si no l'abats a temps. Deixa caure una millora de làser.
  - **Teoria:** §5 IA, màquina d'estats (`Entering`, `Fighting`, `Leaving`); §6, *ease-in/ease-out* en l'entrada.

## Boss final

- **Què fa:** quan el raïl s'atura, el boss vola davant del jugador. Té dues fases:
  - Fase 1: ràfegues de 3 trets.
  - Fase 2 (per sota del 50 % de vida): trets apuntats més ràpids i anells de trets.
  - En derrotar-lo, el jugador guanya.
- **Teoria:** §5 IA, màquina d'estats amb transició per una condició (la vida).

## Objectes recollibles

- **Supply Ring:** restaura 30 punts d'escut.
- **Laser upgrade:** puja un nivell el làser. Es perd en morir.
- **Bomba:** dona una bomba més.
- **Com funciona:** `Pickup`. Quan un enemic deixa caure un objecte, aquest es col·loca dins del carril de vol i una mica davant del jugador, perquè sempre es pugui agafar.

## Obstacles

- **SlidingWall:** una paret que llisca de costat a costat; cal passar pel forat.
- **SpinningBar:** una barra que gira al voltant del raïl, com l'aspa d'un molí.
- També hi ha **torres** (cal esquivar-les pel costat) i **blocs** (cal passar-hi per sobre).

## Barrel roll

- **Què fa:** amb Espai o Q/E, la nau fa una tonella. Té un període breu d'invulnerabilitat, un petit desplaçament lateral i un temps de recàrrega.
- **Com funciona:** `BarrelRoll` (a `Logic/`) controla els temps. `PlayerShip` fa girar el model.
- **Teoria:** §6 Animació, rotació interpolada al voltant de l'eix de la nau.

## HUD, pausa i pantalles

- **HUD:** barra d'escut, vides, bombes, nivell de làser, retícula, barra de vida del boss i missatges.
- **Pausa:** Esc obre la pausa, amb les opcions Continuar i Menú.
- **Pantalles:** el menú té les opcions Jugar, Crèdits i Sortir, amb la nau girant de fons. Els crèdits tenen text que es desplaça.
- **Com funciona:** tot està fet amb uGUI per codi (`Hud`, `Ui`, `MenuScreen`, `CreditsScreen`).

## So i música

- **Què fa:** música de fons i efectes per al làser, els trets enemics, les bombes i les explosions.
- **Com funciona:** `Sfx` sintetitza els efectes per codi en arrencar el joc: ones quadrades i sinusoïdals amb escombrat de freqüència, i soroll filtrat per a les explosions.
- **Decisions:** és provisional, per tenir so des del primer moment. *(pendent: substituir-los per sons de més qualitat si cal)*

## Retroacció visual (provisional)

- **Explosions:** una esfera que creix i es fa petita, més cubs de runa (`Explosion`, `Debris`).
- **Altres:** els enemics fan un flaix blanc en rebre un impacte (`Damageable`), la pantalla tremola amb les bombes i la nau parpelleja mentre és invulnerable.
- *(pendent: substituir les explosions per sistemes de partícules, §7)*

---

## Pendent (part 2: interactivitat i art)

- [ ] Explosions, espurnes, fum i propulsors amb sistemes de partícules (§7).
- [ ] Un estil d'art coherent per a tot el joc.
- [ ] Resposta sonora i visual en totes les interaccions (recollir objectes, xocar, rebre mal).
- [ ] Screen shake i flaix de pantalla en rebre mal.
- [ ] Música i efectes definitius.

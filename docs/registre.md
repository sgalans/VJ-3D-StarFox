# Registre de desenvolupament

Una entrada per funcionalitat: què fa, com funciona i quines decisions s'han pres o descartat. Les seccions "Descripció del projecte" i "Metodologia" de la memòria surten d'aquí.

---

## Raïl amb rectes i corbes

- **Què fa:** la càmera (i, més endavant, la nau) segueix un camí fix format per trams rectes i girs de fins a 90° a dreta i esquerra, a velocitat constant.
- **Com funciona:** `RailPath` guarda una llista de trams (`RailSegment`): una recta té una longitud; una corba és un arc de circumferència amb un angle i un radi. Donada una distància recorreguda, calcula la posició i l'orientació en aquell punt. `RailMover` suma `velocitat · Δt` a la distància a cada fotograma i hi col·loca un objecte "anchor", del qual la càmera és filla. `RailMarkers` (provisional) posa columnes als costats per veure el moviment. El traçat es dibuixa a la vista Scene amb `OnDrawGizmos`.
- **Decisions:** el professor valora les corbes, per això s'ha descartat el raïl recte en +Z. Unir rectes amb arcs fa que la direcció no faci salts a les unions, i com que la longitud d'un arc és radi · angle, es pot recórrer a velocitat constant. Tot es mesura en metres recorreguts sobre el raïl (no en coordenada Z), així els checkpoints i les tecles 0–3 funcionaran igual a les rectes i a les corbes. S'ha descartat definir el camí amb punts a l'escena i corbes suaus calculades amb polinomis perquè calcular-hi la velocitat constant és més complicat.

# Registre de desenvolupament

Una entrada per funcionalitat: què fa, com funciona i quines decisions s'han pres o descartat. Les seccions "Descripció del projecte" i "Metodologia" de la memòria surten d'aquí.

---

## Raïl amb rectes i corbes

- **Què fa:** la càmera (i, més endavant, la nau) segueix un camí fix format per trams rectes i girs de fins a 90° a dreta i esquerra, a velocitat constant.
- **Com funciona:** `RailPath` guarda una llista de trams (`RailSegment`): una recta té una longitud; una corba és un arc de circumferència amb un angle i un radi. Donada una distància recorreguda, calcula la posició i l'orientació en aquell punt. `RailMover` suma `velocitat · Δt` a la distància a cada fotograma i hi col·loca un objecte "anchor", del qual la càmera és filla. El traçat es dibuixa a la vista Scene amb `OnDrawGizmos`.
- **Decisions:** el professor valora les corbes, per això s'ha descartat el raïl recte en +Z. Unir rectes amb arcs fa que la direcció no faci salts a les unions, i com que la longitud d'un arc és radi · angle, es pot recórrer a velocitat constant. Tot es mesura en metres recorreguts sobre el raïl (no en coordenada Z), així els checkpoints i les tecles 0–3 funcionaran igual a les rectes i a les corbes. S'ha descartat definir el camí amb punts a l'escena i corbes suaus calculades amb polinomis perquè calcular-hi la velocitat constant és més complicat.

## Nau del jugador: moviment, inclinació i apuntat

- **Què fa:** amb WASD la nau es mou dins d'un rectangle al voltant del raïl i s'inclina cap al costat on va. Amb el ratolí es mou una retícula i el morro de la nau mira cap on apunta. La càmera acompanya una mica la nau perquè no surti de la pantalla.
- **Com funciona:** la nau (`PlayerShip`) és filla de l'anchor del raïl i només modifica la seva posició local X/Y, limitada amb `Mathf.Clamp`. El punt apuntat és a 60 m sobre el raig que surt de la càmera i passa pel cursor (`ScreenPointToRay`). La rotació combina "mirar cap al punt apuntat" i la inclinació lateral, i s'hi arriba suaument amb `Quaternion.Slerp`. La retícula és una imatge de la UI que segueix el cursor. `CameraFollow` desplaça la càmera la meitat del que es desplaça la nau, amb `Vector3.Lerp`.
- **Decisions:** moure la nau en coordenades locals fa que funcioni igual a les rectes i a les corbes sense cap càlcul extra. Les rotacions s'interpolen perquè la nau no faci girs bruscos en prémer o deixar anar una tecla. El model 3D és un fill separat de l'objecte que mou el codi, així es pot canviar el model sense tocar el codi.

## Làsers

- **Què fa:** amb el clic esquerre la nau dispara làsers des del morro cap al punt on apunta la retícula. Mantenint el botó premut, dispara en ràfega. Els objectes amb vida (`Target`) perden un punt per impacte i desapareixen quan arriben a 0.
- **Com funciona:** `PlayerShooting` crea una còpia del prefab `Laser` amb `Instantiate` cada `fireRate` segons, orientada cap a `GetAimPoint()` de la nau. Cada `Laser` avança en línia recta i, a cada fotograma, llança un raig (`Physics.Raycast`) de la longitud del tros que recorrerà per saber si toca alguna cosa. Si no toca res, s'esborra sol al cap de 2 segons.
- **Decisions:** s'ha descartat detectar els impactes amb col·lisionadors perquè el làser avança uns 2,5 m per fotograma i podria travessar objectes prims sense detectar-los. El raig cobreix tot el tros recorregut i no se'n perd cap. El làser no és fill de la nau, així un cop disparat va recte encara que la nau es mogui.

## Bombes

- **Què fa:** amb el clic dret la nau llança una bomba cap al punt apuntat. La bomba explota en tocar alguna cosa o en arribar a aquest punt, i fa mal a tots els objectes amb vida que hi ha dins d'un radi de 15 m. La nau en té un nombre limitat (3 al principi).
- **Com funciona:** `PlayerShooting` crea una còpia del prefab `Bomb` i li indica la distància fins al punt apuntat (`maxDistance`). `Bomb` avança comprovant els xocs amb un raig, com el làser, i en explotar fa servir `Physics.OverlapSphere` per trobar tots els col·lisionadors dins del radi i fer mal als que tenen `Target`.
- **Decisions:** la bomba explota també en arribar a la retícula, així el jugador pot fer-la esclatar en un punt concret encara que no apunti a cap objecte. Cada clic llança una sola bomba (es detecta l'instant de prémer el botó, no si està premut) perquè no se'n gastin diverses sense voler. La bomba va més lenta que el làser i és d'un color diferent per distingir les dues armes.

## Escut i vides

- **Què fa:** la nau té un escut de 100 punts que baixa quan rep mal i 3 vides. Si l'escut arriba a 0, es perd una vida i l'escut es torna a omplir. Sense vides, és game over. Després de cada cop, la nau és invulnerable durant 1 segon. Els objectes amb `DamageOnContact` (obstacles, edificis) fan mal en tocar-los, cadascun amb la seva quantitat.
- **Com funciona:** la nau té dos `BoxCollider` marcats com a trigger (un per al cos i un per a les ales) i un `Rigidbody` kinematic, que Unity necessita per avisar dels contactes. `PlayerHealth` rep l'avís a `OnTriggerEnter`, mira si l'altre objecte té `DamageOnContact` i en resta el mal. Els raigs dels làsers i les bombes ignoren els triggers per no topar amb la mateixa nau.
- **Decisions:** l'escut és en punts i no en cops comptats perquè cada perill pugui fer un mal diferent segons la seva gravetat. Escut i vides són dues escales: l'escut perdona errors petits dins d'un intent i les vides permeten reprendre des d'un checkpoint en lloc de tornar a començar el nivell. La hitbox té forma de "T" (dues capses) per ajustar-se a la forma de fletxa de la nau i no rebre mal en xocs que visualment no toquen. La invulnerabilitat breu evita perdre molt escut en un sol xoc.

## Mort de la nau i game over

- **Què fa:** quan l'escut arriba a 0, la nau esclata i el raïl s'atura. Al cap d'un segon la pantalla es fon a negre, la nau reapareix a l'inici amb l'escut ple i 2 segons d'invulnerabilitat, i la pantalla torna a aparèixer. Si no queden vides, surt un panell de GAME OVER amb un botó per tornar a començar la partida.
- **Com funciona:** el `GameManager` guarda les vides i l'estat de la partida (`enum GameState`: jugant, morint, game over). `PlayerHealth` l'avisa quan l'escut arriba a 0 i el `GameManager` fa tota la seqüència amb una corrutina (`WaitForSeconds` i bucles que avancen fotograma a fotograma). El fos és una imatge negra que ocupa tota la pantalla i a la qual es canvia la transparència amb `Mathf.SmoothStep`. El botó recarrega l'escena amb `SceneManager.LoadScene`.
- **Decisions:** les vides són al `GameManager` i no a la nau perquè són de la partida (sobreviuen a la mort de la nau) i perquè els checkpoints, el HUD i les tecles de depuració també les necessiten. La mort no reinicia el nivell de cop: hi ha una pausa, un fos i invulnerabilitat en reaparèixer perquè el jugador entengui què ha passat i no torni a morir només arribar. L'estat de la partida evita perdre dues vides si la nau rep dos avisos de mort seguits. De moment es reapareix a l'inici, i quan hi hagi checkpoints es reapareixerà a l'últim.

## Nau enemiga que ve de cara

- **Què fa:** primer enemic. Espera quiet al nivell i, quan el jugador s'apropa a menys de 120 m, s'encara cap a ell, avança en línia recta i li dispara trets que treuen 10 punts d'escut. Mor amb 3 làsers o una bomba i, si el jugador hi xoca, perd 20 punts d'escut.
- **Com funciona:** `EnemyShip` és una màquina d'estats senzilla (`enum` amb els estats esperant i atacant, i un `switch` a l'`Update`). Troba la nau del jugador per l'etiqueta `Player`. La vida és el component `Target` que ja feien servir els làsers i les bombes, i el mal per xoc el `DamageOnContact`. El tret enemic (`EnemyProjectile`) detecta els impactes amb un raig com el làser, però en aquest cas el raig sí que té en compte els triggers, perquè la hitbox de la nau ho és.
- **Decisions:** l'enemic s'encara al jugador només una vegada, en activar-se, i després va recte, així el jugador el pot esquivar movent-se. Només dispara si el jugador és al davant i a més de 15 m, per no fer trets injustos de molt a prop ni per l'esquena. Els trets enemics són d'un altre color que el làser perquè es distingeixin. S'activen per distància perquè no comencin a volar tots en començar la partida.

## Correcció de l'apuntat

- **Què fa:** el làser i la bomba van exactament cap a l'objecte que hi ha sota la retícula.
- **Com funciona:** el raig que surt de la càmera i passa pel cursor ara comprova si toca alguna cosa sòlida (fins a 200 m). Si en toca, el punt d'apuntar és el punt d'impacte. Si no, és a 60 m com abans.
- **Decisions:** com que la càmera és més amunt i més enrere que la nau, el làser i la línia de visió de la retícula només coincidien a 60 m, i els enemics més a prop o més lluny es fallaven encara que estiguessin sota la retícula. La correcció millora molt l'encert, però l'apuntat encara no és perfecte i és possible que es revisi més endavant.

## Torreta fixa

- **Què fa:** segon enemic. Una torreta posada a terra que no es mou. Quan el jugador és a menys de 90 m i encara no l'ha passada, gira el cap cap a ell i li dispara quan el canó l'apunta. Té 5 punts de vida i fa mal si el jugador hi xoca.
- **Com funciona:** `Turret` és una màquina d'estats amb dos estats (en repòs i seguint el jugador). El cap gira amb `Quaternion.RotateTowards`, que limita els graus per segon, i només dispara quan l'angle entre el canó i la direcció al jugador és menor de 10°. Els trets surten en la direcció del canó i reaprofiten `EnemyProjectile`. Per saber si la torreta ja ha quedat enrere es compara la seva posició amb la direcció del raïl.
- **Decisions:** la velocitat de gir limitada fa que el jugador la pugui esquivar movent-se ràpid de costat, en lloc d'un enemic que encerta sempre. No dispara per l'esquena perquè el jugador no pot veure els trets que li arriben per darrere. Les torretes es col·loquen girades cap a on arriba la nau, així només han de fer un ajust petit en activar-se.

## Nau enemiga que fa ziga-zaga

- **Què fa:** tercer enemic. Quan el jugador s'apropa, es col·loca uns 45 m davant seu i l'acompanya pel raïl movent-se de costat a costat mentre li dispara. Al cap de 8 segons, o si el jugador mor, marxa endavant i desapareix. Té 2 punts de vida.
- **Com funciona:** `ZigZagShip` és una màquina d'estats amb tres estats (esperant, fent ziga-zaga i marxant). En activar-se es fa filla de l'objecte que recorre el raïl, com la nau del jugador, i així avança amb ell. La posició que busca és el punt del raïl que hi ha 45 m més endavant, i per això a les corbes segueix el camí i no travessa les parets del castell. La posició lateral segueix una ona (`Mathf.Sin`) i la inclinació segueix la velocitat d'aquesta ona (`Mathf.Cos`), de manera que s'inclina més quan creua el centre i gens als extrems. S'hi acosta amb `Vector3.MoveTowards` perquè no faci salts.
- **Decisions:** els tres enemics tenen comportaments clarament diferents: un passa recte, un és fix i gira, i aquest acompanya el jugador amb un patró de moviment. Com que es mou contínuament i és més difícil d'encertar, té menys vida que els altres. En marxar es deslliga del raïl perquè, si el jugador reapareix i el raïl salta, la nau no salti amb ell.

## Obstacles a esquivar

- **Què fa:** llibreries encantades que van i venen de costat a costat i tapen part de l'espai on es pot moure la nau. N'hi ha per tota la part del castell, soles, dobles (una a sobre de l'altra) o quàdruples. A la biblioteca n'hi ha onze de seguides que es mouen com una ona. Si la nau hi xoca perd 25 punts d'escut. Els làsers s'hi aturen però no els fan res.
- **Com funciona:** `MovingObstacle` mou l'objecte al voltant de la seva posició inicial seguint una ona (`Mathf.Sin`), sobre un eix local de l'obstacle. Hi ha tres prefabs, amb una, dues o quatre llibreries. A la llista del `LevelSpawner` es pot donar un desfasament (`timeOffset`) a cada una perquè no es moguin totes alhora. El mal el fa el mateix `DamageOnContact` que fan servir els enemics. Porten un `Rigidbody` cinemàtic perquè són col·lisionadors que es mouen.
- **Decisions:** no tenen `Target` perquè la gràcia és esquivar-les, no destruir-les. El moviment amb sinus frena als extrems, i així el jugador pot llegir quan li toca passar. Al principi era una sola paret gran i llisa. Es va canviar per llibreries més petites perquè encaixen amb la màgia i perquè, combinant-ne dues, es poden fer passos diferents sense codi nou. També hi havia una hèlix que girava, però es va descartar perquè no encaixava amb la temàtica.

## Model de la nau: cotxe volador encantat

- **Què fa:** la nau del jugador ara és un cotxe volador low-poly amb runes i un fanal que brillen. És el primer pas cap a la temàtica de màgia que tindrà tot el joc.
- **Com funciona:** el model s'ha posat com a fill de `PlayerShip` en lloc de l'antic, centrat en el seu origen. Els scripts i el col·lisionador són al pare, de manera que el moviment, la inclinació, els trets i el dany funcionen igual sense tocar codi. La hitbox s'ha refet amb una sola capsa ajustada al cos del cotxe, i el punt d'on surten els trets s'ha mogut al morro.
- **Decisions:** el model fa servir colors plans en lloc de textures, cosa que encaixa amb l'estil low-poly que volem per a tot el joc. Les parts màgiques tenen emissió perquè es vegin enceses encara que siguin a l'ombra. Es va importar només el `.fbx`, perquè el `.blend` necessita Blender instal·lat i el `.glb` no el llegeix Unity sense paquets extra.

## Edificis amb col·lisió

- **Què fa:** els dos costats del raïl estan plens d'edificis de mides diferents durant tot el recorregut, també a les corbes. La majoria són decoratius, però alguns entren una mica a l'espai on es mou la nau i, si s'hi xoca, es perden 20 punts d'escut. També es poden posar edificis a mà al mig del camí perquè calgui esquivar-los.
- **Com funciona:** `BuildingRow` recorre un tros del raïl a intervals fixos i, a cada costat, crea un edifici a partir d'un prefab, fent servir la posició i l'orientació del raïl en aquell punt. L'amplada, l'alçada i la separació del raïl es trien a l'atzar dins d'uns límits. El prefab té la base al seu origen perquè en escalar-lo només creixi cap amunt, i porta `DamageOnContact`.
- **Decisions:** col·locar centenars d'edificis a mà seguint les corbes hauria estat molt lent. L'atzar fa servir una llavor fixa, de manera que la ciutat surt sempre igual i el nivell continua sent un disseny fix. La distància mínima al raïl s'ha ajustat perquè només els edificis més amples envaeixin la vora de l'espai de joc i castiguin el jugador que hi va enganxat.

## Model de la nau enemiga: mag volador

- **Què fa:** l'enemic que ve de cara ara és un mag encaputxat que vola sobre una escombra, en lloc de la nau feta amb un cub.
- **Com funciona:** només ha canviat el model, que és un fill del prefab `EnemyShip`. El moviment, la vida i els trets són els mateixos. La hitbox s'ha ajustat perquè cobreixi el mag i l'escombra, i el punt d'on surten els trets queda davant seu perquè es vegi d'on venen.
- **Decisions:** segueix la temàtica de màgia i l'estil low-poly de colors plans del cotxe. La figura és més gran que la nau anterior, i això també fa que sigui més fàcil d'encertar.

## Model de la nau que fa ziga-zaga: segon mag volador

- **Què fa:** l'enemic que fa ziga-zaga també és ara un mag que vola amb una escombra, amb un model propi.
- **Com funciona:** el model substitueix les peces antigues dins del prefab, sense canviar cap script. Com que és fill de l'objecte que es mou, el mag s'inclina cap als costats amb l'escombra quan fa el ziga-zaga. La hitbox i el punt d'on surten els trets tenen els mateixos valors que a l'altre mag.
- **Decisions:** els dos mags formen part de la mateixa família visual, però cada tipus d'enemic té el seu model perquè es comporten de manera diferent.

## Model de la torreta: mag dret

- **Què fa:** la torreta ara és un mag encaputxat que està dret a terra, es gira cap al jugador i li llança els trets amb la vareta.
- **Com funciona:** el gir s'ha separat en dues parts. `Head` és un punt invisible que apunta al jugador en totes direccions, i `Body`, que porta el model, només en copia el gir horitzontal. El tret surt de la punta de la vareta en la direcció on apunta `Head`.
- **Decisions:** si tot el model seguís el jugador, el mag es tombaria enrere quan el cotxe li vola per sobre. Amb el gir separat es manté dret i continua podent disparar cap amunt. Es va valorar deixar la base de la torreta com a pedestal, però es va treure perquè el mag quedés directament a terra.

## Barrils i caixes flotants

- **Què fa:** barrils i caixes de fusta que floten enmig del camí i es poden destruir amb làsers o bombes. Surten en grups de 3 o de 7 peces. Si la nau hi xoca perd 10 punts d'escut.
- **Com funciona:** cada peça és un prefab que reaprofita components que ja hi havia: `Target` per a la vida, `DamageOnContact` per al mal i `MovingObstacle`, amb l'eix vertical, per flotar. Els grups són prefabs amb diverses peces a dins i un desfasament diferent perquè no floten totes alhora.
- **Decisions:** cada peça es destrueix per separat, i així el jugador es pot obrir pas a trets o gastar una bomba per eliminar tot el grup. Fan menys mal que els obstacles indestructibles perquè n'hi ha molts més.

## Nivell complet

- **Què fa:** un recorregut fix d'uns 6.250 m, que són uns 4 minuts i 10 segons, més el combat final. Té sis seccions: la vila (moure's i disparar), els carrers estrets (esquivar), els afores (combat en grup), les torres (obstacles seguits), l'assalt final (tot combinat) i una recta gairebé buida abans del boss.
- **Com funciona:** `LevelSpawner` té una llista amb els enemics i obstacles del nivell. De cada un es diu el prefab, els metres de raïl on va i el desplaçament cap als costats i en alçada. En començar, demana al raïl la posició i l'orientació d'aquell punt i el crea girat cap al jugador. A la vista Scene es dibuixa una marca on va cadascun. Els edificis els crea `BuildingRow`, amb mides i densitat diferents a cada secció.
- **Decisions:** col·locar-ho tot a mà seguint les corbes era lent i difícil de canviar, i amb la llista moure un enemic és canviar un número. El nivell presenta cada element sol abans de combinar-lo amb els altres, i alterna moments de tensió i de descans. Les corbes tenen menys perills perquè el gir ja demana atenció.

## Ponts

- **Què fa:** tres ponts d'arcs creuen el raïl al tram del bosc. Cal passar per sota dels arcs sense tocar els pilars, i si s'hi xoca es perden 20 punts d'escut. El primer està girat 30 graus, el segon té un arc just al davant i el tercer té un pilar al mig, que obliga a triar costat.
- **Com funciona:** el pont està fet amb cubs d'Unity: 17 pilars cada 11,4 m, dos esglaons sobre cada pilar que formen arcs esglaonats, el tauler, dues baranes fosques i una llanterna sobre cada pilar, la mateixa que al pont del boss. Cada cub té la seva capsa de col·lisió, i el `DamageOnContact` és a l'arrel. Els ponts es posen amb el `LevelSpawner`, que permet triar la rotació de cada objecte.
- **Decisions:** al principi el pont era un model importat, i es va refer amb cubs perquè tingués el mateix estil que el pont del boss i perquè les col·lisions coincidissin exactament amb el que es veu. Els arcs són esglaonats perquè amb cubs no es poden fer rodons. Els pilars centrals són als mateixos llocs que abans, i el nivell es juga igual. El pont fa 189 m, el mínim perquè els seus extrems quedin amagats darrere les parets de cel fins i tot al pont girat 30 graus, i així sembla que travessi tota la vall. Els esglaons queden més amunt del que pot pujar la nau.

## Anells

- **Què fa:** dotze anells sobre un pal repartits pel bosc en cinc grups de dos o tres. El jugador pot passar pel forat, que fa 6 m, o esquivar-los per fora. Si toca l'anell o el pal perd 20 punts d'escut.
- **Com funciona:** l'anell està fet amb dotze cilindres d'Unity daurats posats en cercle, cadascun girat 30 graus més que l'anterior, i un pal cilíndric fosc. Cada cilindre porta la seva capsa de col·lisió. Es posen al nivell amb el `LevelSpawner` i fan mal amb `DamageOnContact`.
- **Decisions:** al principi l'anell era un model importat, i es va refer amb cilindres perquè tingui el mateix estil que la resta del joc i perquè les col·lisions coincideixin amb el que es veu. Primer es va provar amb cubs, però quedava un octàgon massa quadrat. Van en grups perquè el jugador hagi d'encadenar moviments. Uns van en fila, separats uns 25 m i desplaçats, i demanen canviar de costat en un segon. Altres van de costat i obliguen a triar forat. L'alçada canvia enfonsant més o menys el pal a terra, i així n'hi ha prou amb un sol prefab. No n'hi ha on els enemics els travessarien.

## Escales que giren

- **Què fa:** escales de pedra repartides pel castell que giren 90 graus sobre la seva base, s'esperen un moment i tornen. En una posició queden paral·leles al camí i en l'altra el tallen. Es poden esquivar passant per sota de la part alta o per sobre de la part baixa. Si s'hi xoca es perden 20 punts d'escut.
- **Com funciona:** la base és un model quiet, i l'escala i la seva hitbox són filles d'un objecte buit que fa d'eix. `RotatingStairs` fa girar aquest eix amb una corrutina que es repeteix: espera, gir, espera i tornada. La hitbox és una capsa inclinada com els esglaons.
- **Decisions:** el gir arrenca i frena a poc a poc perquè l'escala sembli pesada i el jugador vegi venir el moviment. Entre gir i gir hi ha una pausa perquè doni temps de decidir per on passar. Van alternant de costat amb el mateix prefab, canviant-ne només la rotació.

## Supply Ring

- **Què fa:** un anell platejat que deixen alguns enemics en morir. En recollir-lo, la nau recupera 30 punts d'escut, sense passar del màxim de 100.
- **Com funciona:** a la llista del `LevelSpawner` es tria quin ítem deixa cada enemic, i `Target` el crea quan l'enemic es queda sense vida. `Pickup` té el que és comú a tots els ítems: fan un bot en aparèixer, giren i, quan la nau els toca, van cap a ella encongint-se. `SupplyRing` només hi afegeix l'efecte sobre l'escut.
- **Decisions:** es va descartar que sortissin a l'atzar perquè el nivell és sempre igual, i així hi ha escut després dels trams difícils. El primer surt al metre 975, quan el jugador ja n'ha pogut perdre. Si l'enemic mor on la nau no arriba, com els mags que són a terra, l'anell cau al punt més proper on sí que arriba. La zona per recollir-lo és més gran que el model perquè amb passar-hi molt a prop ja sigui suficient. És platejat i petit perquè no es confongui amb els anells del bosc, que fan mal.

## Canvi del model del cotxe

- **Què fa:** el cotxe del jugador té un model nou, més detallat i amb fars, que substitueix el primer.
- **Com funciona:** el model és fill de `PlayerShip`, com l'anterior, i no ha calgut canviar cap script de moviment. Els làsers surten de dos objectes buits col·locats davant dels fars.
- **Decisions:** la hitbox ha passat de tenir la mida del cotxe a ser un cub d'1,5 m de costat. El cotxe gira cap on apunta la retícula, i en passar a prop d'un obstacle mentre s'hi apuntava, el morro s'hi girava i xocava, moltes vegades sense que el jugador ho pogués evitar. Amb un cub centrat, girar no fa que la hitbox arribi més lluny.

## Laser upgrade

- **Què fa:** un cristall blau que deixen tres mags voladors en morir i que millora el làser. Hi ha dos nivells de millora: amb el primer la nau dispara dos làsers alhora, i amb el segon els dos làsers són blaus i fan el doble de mal. Quan la nau és destruïda es perden les millores.
- **Com funciona:** `LaserUpgrade` hereta de `Pickup`, com el Supply Ring, i només avisa `PlayerShooting` perquè pugi un nivell. `PlayerShooting` tria quin làser crea i des de quins fars segons el nivell. Cada tret apunta des del seu far al punt de la retícula, i per això els dos es troben just on apunta el jugador.
- **Decisions:** els làsers surten dels fars del cotxe i no del morro, perquè així el làser doble té sentit amb el model. Sense cap millora surt un tret cada vegada d'un far diferent. El làser més potent té un altre color, el mateix que el cristall, perquè es vegi de seguida que ha canviat. El primer cristall surt aviat, al metre 560, i n'hi ha un poc després de cada checkpoint perquè el jugador que ha mort pugui recuperar la millora.

## Bomba extra

- **Què fa:** un ítem amb forma de bomba que deixen cinc enemics en morir i que suma una bomba a les que porta la nau, fins a un màxim de 4. Quan la nau és destruïda, torna amb les 3 bombes del principi.
- **Com funciona:** `BombPickup` hereta de `Pickup`, com els altres ítems, i només avisa `PlayerShooting` perquè sumi una bomba. En perdre una vida, el `GameManager` li demana que reiniciï les armes: el làser torna al primer nivell i les bombes tornen a ser 3.
- **Decisions:** l'ítem és una bomba literal encara que els trets siguin màgics, perquè ha de dir a primera vista què dona. Amb un màxim tan baix, no val la pena guardar-les totes per al boss i el jugador les fa servir durant el nivell. Abans les bombes no es recuperaven en morir, i es podia arribar al boss sense cap. També es va provar de conservar les que sobressin de 3, però es va descartar perquè morir reiniciés totes les armes igual. Surten abans dels grups d'enemics més grans.

## Barrel roll

- **Què fa:** amb la tecla Espai el cotxe fa una volta sencera sobre si mateix en 0.5 segons, cap al costat on es mou, o cap a la dreta si no es mou de costat. Mentre gira no rep mal de res, es mou un 50 % més ràpid de costat i els trets enemics que el toquen reboten. Després cal esperar 3 segons per tornar-lo a fer.
- **Com funciona:** `BarrelRoll` fa el gir amb una corrutina, que comença de pressa i frena al final, i demana a `PlayerHealth` que la nau sigui invulnerable durant aquest temps. `PlayerShip` i `EnemyProjectile` li pregunten si està girant, per aplicar l'impuls lateral i el rebot. Un tret que ha rebotat ja no pot tornar a fer mal a la nau.
- **Decisions:** només gira el model del cotxe i no tota la nau, i així es pot continuar apuntant i disparant durant la volta. Es fa amb una sola tecla perquè prement dues vegades A o D es podria activar sense voler en corregir la posició. Al joc original el "cool down" és d'un segon, però ens sembla molt poc temps d'espera. Amb 3 segons el jugador ha de tenir més cura de quan utilitzar-lo.

## Partícules

- **Què fa:** tot el que es destrueix o impacta té una resposta visual. Els mags esclaten en espurnes i fum, cadascun d'un color (lila el que ve de cara, verd el dret i taronja el del ziga-zaga), i els barrils i les caixes es trenquen en trossos de fusta i pols. El làser deixa espurnes del seu color si toca una cosa que es pot destruir i grises si no. Els trets enemics deixen espurnes vermelles, i la bomba porta una estela i explota amb una ona transparent. El cotxe deixa un rastre blau, treu espurnes vermelles en rebre mal, dibuixa una espiral al barrel roll i esclata en trossos en perdre una vida. Recollir un ítem fa espurnes d'un color diferent per a cada un. Els orbes i els ulls del boss esclaten en daurat, i el boss mor amb vuit explosions petites i una de gran.
- **Com funciona:** cada efecte és un prefab a `Assets/VFX` amb un o més `ParticleSystem`, que el script corresponent crea amb `Instantiate` i que s'esborra sol quan acaba (`Stop Action: Destroy`). Els enemics, els barrils i els punts febles del boss fan servir el mateix camp `deathEffect` de `Target`. Les esteles de la bomba i del barrel roll són `TrailRenderer`.
- **Decisions:** les partícules són cubs i esferes de colors plans, i no imatges de fum o foc, perquè encaixin amb l'estil low-poly. Les peces s'encongeixen fins a desaparèixer en lloc d'esborrar-se de cop. La primera versió dels mags era molt més gran i amb formes diferents per a cada un, i es va reduir a una sola explosió de la mida del mag perquè tapava massa la pantalla. L'ona de la bomba arriba als 15 m on fa mal, i així el jugador veu fins on ha arribat. Els colors tenen significat: blau és la nau, vermell és mal i daurat és el boss.

## Trets enemics: forma i velocitat

- **Què fa:** els trets dels enemics i del boss són làsers vermells allargats que van a 150 m/s, igual que els de la nau.
- **Decisions:** primer eren esferes a 40 m/s amb una estela, però semblaven boles de foc i no màgia, i eren massa fàcils d'esquivar. Com que van cap on és la nau en el moment de disparar, es poden esquivar si el jugador no para de moure's.

## Parpelleig en rebre un cop

- **Què fa:** després d'un cop, el cotxe parpelleja durant el segon en què és invulnerable. També ho fa els 2 segons després de reaparèixer.
- **Com funciona:** `PlayerHealth` guarda fins quan ha de parpellejar i va activant i desactivant els `MeshRenderer` del cotxe cada dècima de segon.
- **Decisions:** en xocar, la nau travessa l'obstacle perquè el raïl sempre avança, i sense cap senyal semblava un error. El parpelleig explica que en aquell moment no pot rebre mal. Només s'amaga el dibuix, i la nau es pot continuar movent i disparant. Al barrel roll no parpelleja, perquè el gir ja es veu prou.

## Retícula

- **Què fa:** és una circumferència verda amb un punt al centre. Quan passa per sobre d'una cosa que es pot destruir, s'encongeix i es torna més transparent.
- **Com funciona:** `PlayerShip` ja llançava un raig per saber on apunta el jugador. Ara també mira si l'objecte tocat té un `Target` i, si en té, canvia la mida i la transparència de la imatge en una dècima de segon.
- **Decisions:** abans era un disc verd que tapava l'objectiu. Es va provar de fer-la més opaca sobre un enemic, però és millor al revés: en repòs s'ha de trobar de seguida, i sobre l'enemic no l'ha de tapar. Una vora fosca fina fa que es vegi sobre qualsevol fons, també al bosc.

## Boss final

- **Què fa:** un mag encaputxat amb dos mazos que cal derrotar al final del nivell. Primer fuig per la recta final mentre dispara, i la nau l'atrapa en uns 8 segons. Després el combat té quatre passos: es destrueix un orbe, després un segon orbe amb ràfegues més llargues, i llavors s'encenen els ulls, que són l'últim punt feble. Amb els dos ulls ataca amb un mazo cada vegada, i quan en perd un ataca amb tots dos seguits. Cada cop de mazo treu 25 punts d'escut.
- **Com funciona:** tot el combat és una corrutina que es llegeix de dalt a baix i espera que es destrueixi cada punt feble abans de passar al següent. Els orbes i els ulls reaprofiten `Target` per a la vida, i els mazos `DamageOnContact` per al mal. El cop és un arc al voltant del boss: el mazo s'aixeca, es posa a l'alçada on era la nau i escombra d'un costat a l'altre.
- **Decisions:** els punts febles surten d'un en un perquè la dificultat pugi a poc a poc. Són daurats i brillen, com les runes dels barrils, perquè s'entengui que s'hi ha de disparar. Els trets van cap on és la nau en aquell moment i el mazo s'aixeca abans de picar, així tot es pot esquivar si el jugador es mou a temps. La primera versió era un mag fet de núvols amb només dues fases, i es va descartar perquè era massa fàcil i no encaixava amb l'estil de la resta de models.

## Pont del combat final

- **Què fa:** la recta final passa per sobre d'un pont amb baranes i llanternes, damunt d'un abisme i amb illes flotants als costats. Durant el combat sembla que la nau continua volant pel pont, que no s'acaba mai.
- **Com funciona:** el pont són 22 trossos iguals de 40 m en fila. Mentre la nau avança pel raïl estan quiets. Quan s'atura davant del boss, `EndlessBridge` mou el pont i les illes cap a la nau a la mateixa velocitat que portava, i les peces que queden darrere de la càmera tornen al fons.
- **Decisions:** un raïl més llarg hauria donat un combat amb temps límit, i un raïl en cercle no deixaria veure el boss de cara. Movent el decorat, el combat pot durar el que calgui. La primera prova tenia arbres i edificis als costats, i es va canviar pel pont perquè el final fos diferent de la resta del nivell. Les llanternes donen la sensació de velocitat perquè passen a prop i a un ritme constant, i no tenen col·lisió perquè són fora de l'abast de la nau.

## Cartells publicitaris

- **Què fa:** nou cartells repartits per la ciutat que cal esquivar. N'hi ha de tres tipus, que es van repetint en el mateix ordre: un avisa que cal evitar els obstacles, un altre que no et toquin els enemics, i el tercer és un cartell de "Wanted" amb el cotxe del jugador. Si s'hi xoca es perden 20 punts d'escut.
- **Com funciona:** els tres prefabs comparteixen el model i les hitboxes, una capsa per al panell i una altra per al pal, i només canvien el material del cartell. Es posen al nivell amb el `LevelSpawner`.
- **Decisions:** els primers surten de seguida i fan de petit tutorial sense aturar el joc. El panell queda a l'alçada de la nau i no ocupa tota l'amplada, de manera que es pot passar pels costats, per sobre o per sota. Van alternant de costat perquè el jugador s'hagi de moure, i gairebé tots són en rectes perquè es puguin llegir. Només n'hi ha a la ciutat perquè al bosc no hi encaixarien.

## Ambientació: ciutat i bosc

- **Què fa:** el nivell explica un viatge. El primer quart passa per una ciutat (metres 0 a 1565) i el segon per un bosc amb arbres, roques i ponts (1575 a 3175), amb el terra verd. La resta del recorregut passa per dins d'un castell.
- **Com funciona:** `TreeRow` omple els dos costats d'un tros del raïl com fa `BuildingRow`, però tria a l'atzar un model d'una llista i li dona una rotació i una mida diferents. Es fa servir dues vegades, una per als arbres i una per a les roques. Té una llista de forats, que són els metres on hi ha un pont, perquè cap arbre el travessi. El terra del bosc és un segon pla amb un altre material.
- **Decisions:** abans hi havia edificis durant tot el recorregut i les seccions s'assemblaven massa entre elles. El canvi d'escenari coincideix amb el final d'una corba, i així el jugador descobreix el bosc en sortir del gir. Els arbres no tenen col·lisió perquè són fora de l'abast de la nau.

## Ambientació: castell

- **Què fa:** el tercer tram del nivell (metres 3175 a 5889) és un castell. En sortir del bosc es veu una muralla amb una porta, i quan el jugador s'hi acosta les reixes pugen. Es travessa un pati amb torxes i s'entra al castell per un arc. A dins hi ha tres zones: un passadís amb torxes i estendards, una biblioteca amb prestatges a les parets i un gran saló més alt amb finestrals. L'última corba és buida, per descansar, i en sortir es troba de cop el pont del boss.
- **Com funciona:** `CastleCorridor` construeix el passadís en començar la partida. Avança pel raïl cada 12 m, calcula un punt a 14 m a cada costat i posa una paret entre cada punt i el següent, estirada fins a la distància que hi ha entre tots dos. Cada 24 m hi afegeix dues columnes i una biga. `CastleDecoration` repeteix un prefab a les dues parets cada tants metres, i es fa servir una vegada per a cada tipus de decoració. La muralla, el pati i la façana són un sol prefab (`CastleEntrance`) posat a l'escena. `CastleGate` mou les reixes segons la distància al jugador.
- **Decisions:** el passadís es crea per codi perquè té més de mil peces i segueix sis corbes, mentre que l'entrada és única i es pot retocar a mà. Mesurar la paret de punt a punt evita els forats a la banda de fora de les corbes. Es va partir en tres zones perquè més d'un minut i mig de passadís igual es feia monòton. Les parets són fora de l'abast de la nau i no fan mal, però aturen els trets. Al principi el castell s'acabava abans de l'última corba, i es va allargar perquè el pont del boss sigui una sorpresa.

## Vista del nivell a l'editor

- **Què fa:** a la vista Scene es veu el model de cada enemic i obstacle al lloc on sortirà, amb el nom i els metres de raïl, sense haver d'engegar el joc.
- **Com funciona:** `OnDrawGizmos` del `LevelSpawner` recorre la llista i dibuixa les peces de cada prefab a la posició i la rotació que tindran. Durant la partida no es dibuixa res, i a la build tampoc.
- **Decisions:** abans hi havia una marca igual per a tots i costava saber què era cada cosa. Es va valorar posar tots els objectes a mà a l'escena, però amb la llista es col·loquen sols a les corbes i serà més fàcil tornar-los a crear en reaparèixer a un checkpoint.

## Checkpoints

- **Què fa:** en perdre una vida, la nau reapareix a l'últim checkpoint per on ha passat, i no a l'inici del nivell. N'hi ha quatre: a l'inici (0 m), al bosc (2110 m), més endavant (4521 m) i abans del boss (5661 m). En reaparèixer, els enemics que ja havíem destruït tornen a ser al seu lloc. Quan es passa per un checkpoint surt un moment el cartell "CHECKPOINT" a la pantalla.
- **Com funciona:** el `GameManager` té la llista de metres de cada checkpoint i, a cada fotograma, mira si la nau n'ha passat algun. En reaparèixer, amb la pantalla en negre, `ResetToDistance` posa el raïl en aquell punt, deixa la nau al centre amb l'escut ple, esborra els trets que volen i demana al `LevelSpawner` que esborri tot el nivell i el torni a crear a partir d'aquella distància. El cartell el crea `CheckpointBanner` per codi dins del Canvas, sense tocar l'escena: apareix gran i transparent, s'encongeix fins a la mida normal i al cap d'un moment s'esvaeix.
- **Decisions:** tornar a crear el nivell sencer és més senzill que recordar què s'ha destruït, i també torna el boss a l'estat inicial si morim durant el combat. Només es creen els objectes que queden davant de la nau: els de darrere no es veurien i les naus enemigues ens perseguirien per l'esquena. El checkpoint es guarda en metres de raïl, igual que la resta del nivell, i per això les tecles de depuració 0–3 poden fer servir la mateixa funció.

## Victòria i tornar a començar

- **Què fa:** quan el boss es queda sense ulls i acaba de desaparèixer, surt un panell de VICTORY amb el botó "Play again", que torna a començar la partida des de l'inici, i el botó "Main menu", que torna al menú principal. El panell de GAME OVER també té tots dos botons. Des del moment en què el boss comença a morir, la nau ja no pot perdre vides, els trets que volaven s'esborren i, quan surt el panell, la nau deixa de disparar perquè el clic al botó no llanci un làser.
- **Com funciona:** el `Boss`, en començar la seva mort, crida `Victory()` del `GameManager`, que passa a l'estat `Victory` (un nou valor de l'`enum GameState`) i, amb una corrutina, espera `victoryDelay` segons abans de mostrar el panell, amagar la retícula i ensenyar el cursor. El panell no és a l'escena: el `GameManager` el crea en començar la partida copiant el de game over amb `Instantiate` i canviant-ne el títol. El botó copiat ja crida `RestartGame`, que recarrega l'escena amb un fos a negre.
- **Decisions:** copiar el panell de game over fa que els dos tinguin el mateix estil sense haver de tocar l'escena (que també edita l'altre membre del grup). Avisar el `GameManager` al principi de la mort del boss, i no al final, evita que la nau es mori amb un tret que ja volava i reaparegui a un checkpoint amb el boss ja derrotat. Tornar a començar recarrega l'escena sencera, igual que al game over, perquè així vides, bombes, checkpoints i nivell tornen a l'estat inicial sense haver-los de reiniciar un per un. `RestartGame` ignora els clics repetits perquè no es recarregui l'escena dues vegades.

## HUD: escut, vides i bombes

- **Què fa:** a la cantonada de dalt a l'esquerra hi ha un escut amb una barra prima al costat i, a sota, una vida i una bomba, cadascuna amb el número que en queda. Les tres icones són models 3D low-poly que giren una mica endavant i enrere. La barra baixa a poc a poc i deixa un tros blanc que es buida una mica més tard, perquè es vegi quant mal ha fet cada cop. Passa de blau a vermell a mesura que l'escut baixa i, per sota del 25 %, la barra i l'escut parpellegen en vermell. Les vides i les bombes es tornen daurades un moment quan canvien, les vides es posen vermelles quan només en queda una i les bombes grises quan no en queden. En el game over el HUD s'amaga.
- **Com funciona:** el `HUD` no és a l'escena: el crea el `GameManager` en començar la partida, dins del Canvas del fos i per sota de la imatge negra, com el cartell de checkpoint. Un Canvas en mode overlay no pot dibuixar models 3D, així que `HUDModels` posa els tres models molt per sota del nivell, en una capa pròpia (la 31) que la càmera principal no veu, i una càmera ortogràfica els dibuixa amb el fons transparent en una `RenderTexture`. Cada icona del HUD és una `RawImage` que en mostra un terç (`uvRect`). Els models són prefabs a `Assets/Resources/HUD` (`shield`, `life` i `bomb`) i es carreguen amb `Resources.Load`. Es van generar amb un script d'editor que construïa les malles low-poly per codi (un vèrtex per triangle perquè l'ombrejat fos pla) amb materials Lit de l'URP amb els colors del cotxe, i després es va esborrar l'script: ara les malles i els materials són fitxers a `Meshes` i `Materials` i es poden retocar a l'editor. L'escut és una placa heràldica bombada amb vora blanca i una gemma de runa, la bomba una esfera fosca de facetes amb una franja de runa, tap, metxa i una espurna taronja, i la vida és el model del cotxe (`CotxeVolador.fbx`) vist de tres quarts. Els models s'escalen i es centren segons la seva mida i un sinus els fa girar. A cada fotograma el HUD llegeix l'escut de `PlayerHealth`, les vides del `GameManager` i les bombes de `PlayerShooting` (s'ha afegit `GetBombs`). S'han tret els `Debug.Log` provisionals.
- **Decisions:** la primera versió era tot text i ocupava massa, després es va provar amb icones planes i finalment s'han fet servir models 3D perquè encaixen amb l'estil low-poly del joc. No es van trobar models que encaixessin, així que l'escut i la bomba es van fer per codi (no calia Blender), i per a les vides es fa servir el mateix cotxe, que és el que es perd en cada vida. Primer es feien en començar la partida, però es van guardar com a fitxers perquè es puguin veure i retocar a l'editor, i el codi que els creava ja no calia. Una sola càmera i una sola textura per als tres models és més barat que una càmera per model. Els models s'escalen per codi perquè es pugui posar qualsevol model sense ajustar-lo a mà. Crear el HUD per codi i carregar els models de `Resources` evita tocar l'escena, que també edita l'altre membre del grup.

## HUD: espera del barrel roll

- **Què fa:** sota la barra de l'escut n'hi ha una de més fina que es buida en fer el barrel roll i s'omple durant els 3 segons d'espera. És grisa mentre es carrega i groga quan ja es pot tornar a fer.
- **Com funciona:** `BarrelRoll` diu quina part de l'espera ha passat, de 0 a 1, i el `HUD` ho llegeix a cada fotograma, com fa amb l'escut.
- **Decisions:** sense cap indicació, prémer Espai massa aviat no feia res i semblava que el joc no responia. Es va valorar posar la barra sota la retícula, però embrutava el centre de la pantalla.

## Menú principal

- **Què fa:** en obrir el joc surt el menú principal, amb el nom del joc en daurat i els botons Play, Controls, Settings, Credits i Quit. De fons es veu l'inici del nivell, amb el cotxe surant i la càmera que es balanceja a poc a poc al seu voltant. Play comença la partida amb un fos a negre, Controls mostra les tecles del joc, Settings obre el panell d'opcions i Credits el de crèdits (a tots tres, amb Back o Esc es torna als botons), i Quit tanca el joc. També es pot fer servir amb les fletxes i Enter. Amb "Play again" del game over o de la victòria es torna a jugar directament, sense passar pel menú.
- **Com funciona:** `MainMenu` no és a l'escena: el crea el `GameManager` en començar, dins del Canvas del fos i per sota de la imatge negra, com el HUD. Mentre és obert, el `GameManager` és en l'estat `Menu` (un nou valor de `GameState`): el raïl està aturat, la retícula amagada, el cursor visible i `PlayerShip`, `PlayerShooting` i `BarrelRoll` desactivats perquè la nau no es mogui ni dispari. El HUD també s'amaga. `MainMenu` desactiva el `CameraFollow` i mou ell la càmera. En prémer Play, `StartGame` fa el fos a negre, tanca el menú (que torna la càmera i el cotxe al seu lloc), torna a activar els controls i engega el raïl. Els botons són còpies del botó "Play again" del game over amb un `onClick` nou, i els crea `MenuUI`, que té les funcions que comparteix amb el menú de pausa. El títol és `Application.productName`, el nom del joc de la configuració del projecte. `RestartGame` posa `skipMenu` a true abans de recarregar l'escena; és static, com `RailMover.restartFromBeginning`, perquè sobreviu a la recàrrega.
- **Decisions:** el menú és dins de l'escena del joc i no en una escena a part, perquè així es veu el nivell de fons sense haver-lo de duplicar, no cal tocar la llista d'escenes de la build i no s'edita `Game.unity`, que també edita l'altre membre del grup. Copiar el botó del game over fa que tots els botons tinguin el mateix estil. El títol es llegeix de la configuració del projecte perquè, si es torna a canviar el nom del joc, el menú es posi al dia sol. El botó Credits ja hi és, però el contingut dels crèdits és una tasca a part.

## Menú de pausa

- **Què fa:** durant la partida, la tecla Esc atura el joc i mostra el panell PAUSED amb els botons Resume, Settings i Main menu. Resume, o tornar a prémer Esc, continua la partida on era. Main menu fa un fos a negre i torna al menú principal, i en prémer Play es comença de nou des de l'inici.
- **Com funciona:** `PauseMenu` el crea el `GameManager` en començar, com el menú principal, i el deixa amagat. En prémer Esc en l'estat `Playing`, el `GameManager` passa a l'estat `Paused` (un nou valor de `GameState`), posa `Time.timeScale` a 0, mostra el panell, amaga la retícula i ensenya el cursor. Amb el temps a 0 tot el que es mou amb `Time.deltaTime` (raïl, enemics, trets, ítems) i les esperes de les corrutines queden aturats, i la física tampoc avança. `PlayerShip`, `PlayerShooting` i `BarrelRoll` no fan cas de les tecles ni del ratolí mentre `Time.timeScale` és 0, perquè el clic per tornar no dispari ni l'Espai faci un barrel roll. Main menu torna `Time.timeScale` a 1 i recarrega l'escena sense posar `skipMenu`, i per això surt el menú principal.
- **Decisions:** es fa servir `Time.timeScale` perquè atura tot el joc d'un cop sense haver d'avisar cada script. No es desactiven els scripts de la nau com al menú principal, perquè desactivar `BarrelRoll` a mitja volta la cancel·laria i en tornar el cotxe ja no la faria. Només es pot posar en pausa mentre es juga, i no durant un fos, el game over o la victòria, perquè aquells moments ja tenen els seus panells i les seves corrutines. Tornar al menú recarrega l'escena, com "Play again", perquè així tot el nivell torna a l'estat inicial.

## Sons i música

- **Què fa:** el joc té música de fons i efectes de so. Al menú principal sona una música, en començar la partida canvia a la del nivell, quan arriba el boss passa a la del combat i en guanyar o perdre sona una tonada curta. En pausa la música baixa de volum. Hi ha efectes per als botons dels menús, els làsers, les bombes, els trets enemics, els cops i les explosions, el barrel roll, els ítems, el checkpoint i els atacs del boss. La llista de tots els fitxers és a `docs/sons.md`.
- **Com funciona:** `AudioManager` no és a l'escena: el crea el `GameManager` en començar, com el HUD. Qualsevol script fa sonar un efecte amb `AudioManager.Play(Sfx.LaserShot)` i canvia la música amb `AudioManager.PlayMusic(Music.Boss)`. Els sons es carreguen amb `Resources.Load` la primera vegada que es fan servir, des de `Assets/Resources/Audio/SFX` i `Assets/Resources/Audio/Music`, i el nom del fitxer ha de ser el de la taula de l'`AudioManager`. Si un fitxer no hi és, aquell so no sona i surt un avís a la consola, però el joc funciona igual. Cada efecte té a la taula el seu volum, un temps mínim entre dues vegades i una variació del to a l'atzar. Els efectes es reparteixen entre 16 `AudioSource` per torns, perquè en puguin sonar diversos alhora. La música fa servir dues fonts: la cançó nova puja mentre la vella baixa. Els botons dels menús fan so amb un `EventTrigger` (en passar-hi el ratolí o moure's amb les fletxes) i en clicar-los; `MenuUI.AddSounds` els hi posa, també als botons "Play again" de l'escena. Els orbes i els ulls del boss fan servir el mateix `Target` que els enemics, però el boss els canvia el so de mort (`deathSound`).
- **Decisions:** carregar els sons de `Resources` per nom fa que, per posar-ne un, només calgui deixar el fitxer a la carpeta, sense tocar l'escena ni l'Inspector, i que es puguin anar afegint d'un en un. Tots els sons són 2D perquè la càmera sempre va darrere la nau i un so 3D d'un enemic llunyà gairebé no se sentiria. El temps mínim entre sons evita que, per exemple, una bomba que destrueix deu enemics faci deu explosions alhora. Els efectes i les esperes de la música fan servir el temps sense escalar perquè també funcionin en pausa, amb `Time.timeScale` a 0. En tornar a començar o morir durant el combat final torna la música del nivell, i el boss torna a posar la seva quan la nau hi arriba. Els 24 efectes s'han sintetitzat amb un script (ones quadrades, de serra i sinus amb escombrades de to, soroll filtrat per a les explosions i els whoosh), perquè l'estil retro encaixa amb els models low-poly i així no depenen de llicències de tercers. Les músiques del menú, el nivell i el boss les ha triat l'equip, i les tonades de victòria (una fanfara en do major) i de game over (una melodia lenta en la menor que baixa) s'han compost i sintetitzat igual que els efectes.
## Transicions entre pantalles

- **Què fa:** els panells de GAME OVER i VICTORY apareixen en mig segon, amb el títol creixent fins a la seva mida. Al menú principal, els botons i els panells de controls i de crèdits apareixen en 0,2 segons. El menú de pausa surt a l'instant.
- **Com funciona:** el script `PanelFade` es posa en un panell i canvia la transparència del seu `CanvasGroup`, que afecta alhora el fons, els textos i els botons. Comença sol cada vegada que el panell s'activa (`OnEnable`), i per això el codi que obre els panells no ha canviat. L'afegeixen per codi el `GameManager` i el `MainMenu`.
- **Decisions:** abans els panells sortien de cop, i el final de la partida quedava brusc. Només es fa el fos del panell que entra, i el que marxa s'amaga directament, perquè en un temps tan curt no es nota i el codi queda més senzill. La pausa no en té perquè ha de respondre a l'instant.

## Medalló del boss

- **Què fa:** el boss porta un medalló penjat al coll amb dues cadenes, i els seus trets surten de la gemma vermella del mig. Abans de cada ràfega la gemma s'encén i s'infla durant mig segon, i fa un cop de llum amb cada tret. Quan no ataca, el medalló es balanceja a poc a poc. Després de destruir els dos ulls hi ha una última fase: la gemma es torna daurada i és l'últim punt feble (40 de vida). Mentre dura, cada tret de la ràfega en són tres en ventall i el boss sempre pica amb els dos mazos seguits.
- **Com funciona:** el medalló és part del prefab del boss, fet amb cilindres i esferes, i el script `BossMedallion` va a l'objecte del coll d'on penja. El `FirePoint` ara és fill del medalló, davant de la gemma, i per això els trets surten d'on és el medalló encara que es balancegi. `Boss` fa l'espera entre atacs i, al final, li demana al medalló que es carregui (`StartCharge`), dispara la ràfega avisant-lo a cada tret (`Shot`) i el torna a apagar (`EndCharge`). La llum de la gemma es canvia amb un `MaterialPropertyBlock`, que només afecta aquella gemma i no el material. La gemma té un `Target` com els orbes i els ulls, però el col·lisionador està apagat fins a l'última fase, i així abans no s'hi pot fer mal ni amb bombes. En aquesta fase `MakeWeakPoint` li posa el material daurat dels punts febles i encén el col·lisionador, i `Boss` espera que la gemma es destrueixi per morir.
- **Decisions:** abans els trets sortien d'un punt buit davant del pit i semblava que apareixien del no-res. La gemma és del mateix vermell que els trets, perquè es relacioni amb ells, i no és daurada fins a l'última fase perquè abans no sembli un punt feble com els orbes i els ulls. Que el medalló sigui l'últim punt feble allarga el combat amb una fase més difícil sense afegir cap model nou, i tanca la història: el que disparava és el que s'ha de destruir. La càrrega surt del temps d'espera que ja hi havia entre atacs, així el combat dura el mateix i ara cada ràfega s'avisa. Si el boss no pot atacar (descansa entre fases o la nau ha mort), el medalló no s'encén, perquè no avisi d'un atac que no arribarà.

## Orbe del boss que vola

- **Què fa:** després del segon orbe surt un tercer orbe daurat, igual que els altres, però que no està quiet: vola per davant del boss d'un costat a l'altre i amunt i avall, i per destruir-lo cal anar-lo seguint amb la mira. Té 25 de vida, com els altres orbes, i mentre hi és el boss ataca igual que amb el segon orbe. Quan es destrueix venen els ulls.
- **Com funciona:** és una còpia de l'orbe del prefab del boss amb el script `FloatingOrb` en lloc de `MovingObstacle`. A cada fotograma calcula la posició respecte del boss amb un sinus a cada eix, cadascun amb la seva amplada i velocitat. `Boss` el té al camp `floatingOrb` i el fa aparèixer i l'espera igual que els altres orbes.
- **Decisions:** que cada eix vagi a una velocitat diferent fa que el camí no es repeteixi de manera evident i que no es pugui deixar la mira quieta en un punt. Vola per davant del cos (a 9 m, més que el gruix del boss) perquè no quedi mai amagat darrere seu. Es manté l'atac del segon orbe perquè la dificultat nova sigui apuntar, no esquivar més trets.

## Cel i parets de cel fals

- **Què fa:** el nivell té un cel de dia, blau intens a dalt i més clar a l'horitzó, amb el sol i núvols blancs que es mouen a poc a poc. El jugador no pot veure els trams que encara han de venir: a banda i banda del raïl hi ha unes parets que no es veuen, perquè són del mateix color que el cel, però tapen tot el que hi ha darrere. Mirant endavant, el que és lluny es fon amb el cel per una boira del color de l'horitzó. Les parets van des de l'inici fins al pont del boss, on el paisatge torna a quedar obert.
- **Com funciona:** `SkyWalls` el crea el `GameManager` en començar, com el HUD. Fa una malla amb dues tires que segueixen el raïl a 75 m del centre, de 60 m sota el raïl a 150 m per sobre, amb un tall cada 5 m, que agafa la posició i l'orientació del `RailPath`. Els shaders són a `Assets/Resources/Sky`. Tots dos fan servir la funció `SkyColor` de `SkyGradient.hlsl`, que dona el color del cel en una direcció: un degradat de l'horitzó al zenit, el sol a la direcció de la llum principal i els núvols. Els núvols surten de projectar la direcció sobre un pla imaginari a dalt del cel i llegir-hi un soroll fet amb cinc capes de soroll de valors (sense textura), que es desplaça amb el temps; prop de l'horitzó s'esvaeixen perquè allà el soroll quedaria massa petit i es veurien vores dentades. El skybox (`SkyboxGradient`) la crida amb la direcció del vèrtex del cel, i la paret (`SkyWall`) amb la direcció de la càmera al píxel. Així els dos pinten exactament el mateix color i no es veu la juntura. La paret no té llum, escriu profunditat i es dibuixa just abans dels objectes opacs, i per això el que queda darrere no surt. També té les passades de profunditat perquè l'oclusió ambiental no vegi a través. El mateix script posa la boira lineal (de 200 a 420 m) i baixa la distància màxima de la càmera de 1000 a 450 m. Per mantenir la boira a la build, a Graphics Settings els modes de boira han passat d'automàtic a personalitzat (amb la lineal), perquè l'escena no té la boira activada i Unity n'eliminaria les variants dels shaders.
- **Decisions:** posar parets opaques de cel és més senzill i barat que amagar o carregar els objectes per trossos, i no cal tocar res del que ja hi ha al nivell. Les parets són a 75 m perquè els arbres i les roques arriben fins a uns 55 m del raïl, i han de quedar per sota dels 100 m del radi de la corba més tancada, si no la paret de dins de la corba es plegaria sobre ella mateixa. S'ha comprovat que cap tram del raïl passa a menys de 300 m d'un altre, i per tant cap paret talla el camí. Les parets s'acaben al metre 2987, a l'última corba abans del castell, perquè des d'allà es vegi la muralla sencera (uns 320 m d'ample). Allunyar-les només en aquell tros no es podia, perquè és una corba de 120 m de radi i la paret de dins es plegaria. A partir d'aquí la muralla i el castell ja tapen la resta del nivell. Com que en aquell tros es veu més lluny, es va afegir un pla de gespa al sud de la muralla, on abans només hi havia el terra gris de la ciutat. La paret sola no tapa el final d'una recta llarga, i per això hi ha la boira i la distància màxima de la càmera. El color de la boira és el de l'horitzó, perquè un objecte llunyà acabi exactament del color del cel que té darrere. Els colors i les distàncies són camps de `SkyWalls`: per canviar-los des de l'Inspector es pot afegir el component a un objecte de l'escena, i el `GameManager` farà servir aquell en lloc de crear-ne un. Els núvols es calculen al mateix shader i no són objectes, perquè així també surten a les parets exactament iguals que al cel. La primera versió tenia l'horitzó massa blanc i semblava boira, i es va fer el blau més intens. No es toca la llum ambient de l'escena, perquè canviaria l'aspecte de tots els models.

## Settings

- **Què fa:** des del menú principal i des del menú de pausa s'obre el panell SETTINGS, on es pot canviar el volum general, el de la música i el dels efectes, de 10 en 10 %, i posar o treure la pantalla completa. Els volums es recorden en tancar i tornar a obrir el joc.
- **Com funciona:** cada fila té el nom, un botó `<`, el valor i un botó `>`. `SettingsPanel` crea el panell per codi i el fan servir tots dos menús. Els botons criden `AudioManager.SetVolume`, que canvia el volum i el desa amb `PlayerPrefs`. En començar, l'`AudioManager` el torna a llegir. La pantalla completa es canvia amb `Screen.fullScreen`.
- **Decisions:** es van fer servir botons `<` `>` i no barres lliscants perquè són còpies del mateix botó que la resta dels menús, i així es veuen igual i també es poden fer servir amb les fletxes i Enter. No s'hi va posar la sensibilitat del ratolí ni la qualitat gràfica, perquè el joc no ho necessita. En pausa, Esc tanca primer el panell de Settings i després la pausa.

## Crèdits

- **Què fa:** el panell CREDITS del menú principal mostra els crèdits pujant a poc a poc, com al final d'una pel·lícula, i quan s'acaben tornen a començar. Hi surten els autors de cada part del joc, els models externs amb el nom del pack i del seu autor, les eines fetes servir i l'assignatura.
- **Com funciona:** `CreditsRoll` posa tot el text en un sol TextMeshPro dins d'una finestra que retalla el que en surt (`RectMask2D`) i el puja una mica a cada fotograma. Els títols de cada apartat van en daurat amb les etiquetes de text enriquit de TextMeshPro.
- **Decisions:** un sol text és més senzill que crear una línia per a cada nom. Els enllaços i les llicències dels assets no hi surten, perquè ja són a la bibliografia de la memòria.

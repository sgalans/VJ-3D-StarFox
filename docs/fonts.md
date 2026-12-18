# Fonts i recursos

Tots els recursos externs que fa servir el projecte. Aquesta llista va a la bibliografia de la memòria.

## Assets externs

| Asset | Fitxer(s) | Origen (URL) | Llicència |
|---|---|---|---|
| Arbres i roques: sis models extrets de la demo gratuïta de "986 Models - Low Poly Trees & Forest Survival", de CarrotTrain, i convertits a OBJ | `Assets/Models/TreesAndRocks/` | https://carrottrain.itch.io/986-models-low-poly-trees-forest-survival | Ús lliure en projectes personals i comercials, sense atribució. Prohibit redistribuir els models (`LICENSE.txt`) |
| Dos mazos del boss, un de bola i un de martell: "3D Maces", de TridentGame | `Assets/Maces/` | https://assetstore.unity.com/packages/3d/props/3d-maces-249089 | Standard Unity Asset Store EULA: es pot fer servir dins del joc, però no redistribuir els models per separat |
| Llanterna negra del pont final: model "Lantern_1" del paquet "Animated Candles Lanterns", de PolyKebap (sense l'script ni el shader que portava) | `Assets/PolyKebap/` | https://assetstore.unity.com/packages/3d/props/animated-candles-lanterns-358032 | Standard Unity Asset Store EULA: es pot fer servir dins del joc, però no redistribuir els models per separat |
| Cristall del Laser upgrade i bomba de la Bomba extra: models "Ruby" i "Bomb" del paquet "Simple Gems and Items Ultimate Animated Customizable Pack", de BenjaTheMaker (només els models i la textura de colors, sense l'script que portava) | `Assets/BTM_Assets/` | https://assetstore.unity.com/packages/3d/props/simple-gems-and-items-ultimate-animated-customizable-pack-73764 | Standard Unity Asset Store EULA: es pot fer servir dins del joc, però no redistribuir els models per separat |
| Cotxe del jugador: model "car_blue" del paquet "Low Poly Free Vehicles Pack", de Palmov Island (model, material i textura, sense els col·lisionadors) | `Assets/Palmov Island/` | https://assetstore.unity.com/packages/3d/vehicles/low-poly-free-vehicles-pack-228368 | Standard Unity Asset Store EULA: es pot fer servir dins del joc, però no redistribuir els models per separat |
| Muralla, porta, torres i torxes del castell: "Castle Pack by ProGru" (només les peces que es fan servir) | `Assets/CastlePack/` | https://assetstore.unity.com/packages/3d/environments/castle-pack-by-progru-185976 | Standard Unity Asset Store EULA: es pot fer servir dins del joc, però no redistribuir els models per separat |
| Edificis de la ciutat: "(HDRP) NYC-like City Buildings Set (PBR)", de Marcin's Assets (les textures són de Textures.com). Els materials s'han passat d'HDRP a URP | `Assets/(HDRP) NYC-Like City Buildings Set (PBR)/` | https://assetstore.unity.com/packages/3d/environments/urban/hdrp-nyc-like-city-buildings-set-pbr-239452 | Standard Unity Asset Store EULA: es pot fer servir dins del joc, però no redistribuir els models per separat |
| Edificis de la vila: "City Voxel Pack", de PoèMe (només els edificis, amb les finestres i les portes). Els materials s'han passat del shader Standard a l'URP | `Assets/CityVoxelPack/` | https://assetstore.unity.com/packages/3d/environments/urban/city-voxel-pack-136141 | Standard Unity Asset Store EULA: es pot fer servir dins del joc, però no redistribuir els models per separat |
| Fanals de la ciutat: model "Street_Light_A_07" del paquet "Street Lights Pack 01", de Sat Productions. Els materials s'han passat del shader Standard a l'URP | `Assets/Sat Productions/` | https://assetstore.unity.com/packages/3d/props/exterior/street-lights-pack-01-309482 | Standard Unity Asset Store EULA: es pot fer servir dins del joc, però no redistribuir els models per separat |
| Parets, columnes, arc i rajoles de l'interior del castell: "Dungeon Modular Pack" (només les peces que es fan servir, sense el shader que portava) | `Assets/DungeonModularPack/` | https://assetstore.unity.com/packages/3d/environments/dungeons/dungeon-modular-pack-295430 | Standard Unity Asset Store EULA: es pot fer servir dins del joc, però no redistribuir els models per separat |

Quan s'afegeixi un asset nou, s'hi ha d'afegir una fila.

## Assets propis

| Asset | Fitxer(s) | Com s'ha fet |
|---|---|---|
| Mag volador amb escombra (enemic que ve de cara) | `Assets/Models/EnemyFlyingMage/EnemyFlyingMage.fbx` | Modelat per nosaltres amb Blender i exportat a FBX |
| Segon mag volador (enemic que fa ziga-zaga) | `Assets/Models/EnemyZigZagMage/EnemyZigZagMage.fbx` | Modelat per nosaltres amb Blender i exportat a FBX |
| Mag dret amb vareta (torreta) | `Assets/Models/EnemyStandingMage/EnemyStandingMage.fbx` | Modelat per nosaltres amb Blender i exportat a FBX |
| Barril de fusta (obstacle destructible) | `Assets/Models/TargetBarrel/Barrel.fbx` | Modelat per nosaltres amb Blender i exportat a FBX |
| Caixa de fusta (obstacle destructible) | `Assets/Models/TargetBox/Box.fbx` | Modelat per nosaltres amb Blender i exportat a FBX |
| Estendards i finestrals del castell | `Assets/Prefabs/CastleBanner.prefab`, `CastleWindow.prefab` | Fets a Unity amb cubs i materials de color pla |

## Documentació consultada

- Unity Scripting Reference (Unity 6): https://docs.unity3d.com/ScriptReference/
- Manual d'Unity 6: https://docs.unity3d.com/Manual/
- PDFs de la teoria

## Eines

- Unity 6000.5.0f1 (URP 17.5, Input System, TextMesh Pro i uGUI per a la interfície)
- Visual Studio Code amb l'extensió Unity
- Git i GitHub
- Blender: modelatge dels models 3D propis

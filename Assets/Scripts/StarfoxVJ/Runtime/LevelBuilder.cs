using System.Collections.Generic;
using StarfoxVJ.Logic;
using UnityEngine;

namespace StarfoxVJ
{
    /// <summary>
    /// Builds the level along the rail: themed ground and side buildings (decor), floating asteroids,
    /// bridges, the checkpoint gates, and every static event of the level script
    /// (<see cref="LevelEvents"/>): turrets, towers, blocks, sliding walls, spinning bars and supply rings.
    /// Fighters and chasers are spawned later by the <see cref="GameManager"/> while flying.
    /// Objects before the restart distance are skipped so a respawn never starts inside an obstacle.
    /// </summary>
    public static class LevelBuilder
    {
        const int DecorSeed = 1964;
        const float GroundStep = 20f;
        const float GroundWidth = 90f;

        /// <summary>The level has three zones (one per checkpoint section), each with its own colours.</summary>
        struct Theme
        {
            public Color GroundA, GroundB;
            public Color[] Buildings;
        }

        static readonly Theme[] Themes =
        {
            // Zone 1: green fields and a grey city
            new Theme { GroundA = new Color(0.32f, 0.55f, 0.25f), GroundB = new Color(0.28f, 0.5f, 0.22f),
                Buildings = new[] { new Color(0.55f, 0.58f, 0.65f), new Color(0.45f, 0.5f, 0.6f), new Color(0.7f, 0.68f, 0.6f) } },
            // Zone 2: desert canyon
            new Theme { GroundA = new Color(0.78f, 0.62f, 0.38f), GroundB = new Color(0.72f, 0.56f, 0.33f),
                Buildings = new[] { new Color(0.62f, 0.4f, 0.25f), new Color(0.55f, 0.35f, 0.22f), new Color(0.7f, 0.5f, 0.3f) } },
            // Zone 3: industrial base before the boss
            new Theme { GroundA = new Color(0.3f, 0.32f, 0.36f), GroundB = new Color(0.26f, 0.28f, 0.32f),
                Buildings = new[] { new Color(0.4f, 0.42f, 0.5f), new Color(0.3f, 0.35f, 0.45f), new Color(0.5f, 0.3f, 0.3f) } }
        };

        static readonly Color ObstacleColor = new Color(0.8f, 0.45f, 0.2f);
        static readonly Color GateColor = new Color(1f, 0.85f, 0.2f);

        static int ZoneAt(CheckpointTracker checkpoints, float d)
        {
            int zone = 0;
            for (int i = 0; i < checkpoints.Count; i++) if (d >= checkpoints.GetDistance(i)) zone = i + 1;
            return Mathf.Min(zone, Themes.Length - 1);
        }

        public static Transform Build(RailPath path, CheckpointTracker checkpoints, List<LevelEvent> events, float startDistance)
        {
            var root = new GameObject("Level").transform;
            BuildDecor(root, path, checkpoints, startDistance);
            BuildEvents(root, path, events, startDistance);
            BuildGates(root, path, checkpoints);
            return root;
        }

        static void BuildDecor(Transform root, RailPath path, CheckpointTracker checkpoints, float startDistance)
        {
            var rng = new System.Random(DecorSeed);
            float R(float min, float max) => min + (float)rng.NextDouble() * (max - min);
            float end = path.Length + LevelLayout.BossArenaAhead + 120f;

            // Ground strips: always the whole level (cheap) so the horizon never has holes.
            int index = 0;
            for (float d = 0f; d < end; d += GroundStep, index++)
            {
                var theme = Themes[ZoneAt(checkpoints, d)];
                var pose = path.Evaluate(d + GroundStep * 0.5f);
                var g = GameAssets.Primitive(PrimitiveType.Cube, "Ground", index % 2 == 0 ? theme.GroundA : theme.GroundB, root,
                    Vector3.zero, new Vector3(GroundWidth, 1f, GroundStep + 0.5f), keepCollider: true);
                g.transform.SetPositionAndRotation(pose.Position + Vector3.down * 0.5f, Quaternion.Euler(0f, pose.Yaw, 0f));
                g.AddComponent<Obstacle>().contactDamage = 10;
            }

            // Side buildings: outside the flight area, but solid.
            for (float d = 40f; d < path.Length; d += 28f)
            {
                var theme = Themes[ZoneAt(checkpoints, d)];
                for (int side = -1; side <= 1; side += 2)
                {
                    float lateral = side * R(17f, 38f);
                    float height = R(6f, 32f);
                    float width = R(5f, 10f);
                    float depth = R(5f, 12f);
                    Color color = theme.Buildings[rng.Next(theme.Buildings.Length)];
                    bool skip = rng.NextDouble() < 0.25;
                    if (skip || d < startDistance - 60f) continue;
                    PlaceBox(root, path, d, lateral, width, height, depth, color, "Building");
                }
            }

            // Bridges high over the lane every ~700 m (decor, above the ship's ceiling).
            for (float d = 500f; d < path.Length - 200f; d += 700f)
            {
                if (d < startDistance - 60f) continue;
                var pose = path.Evaluate(d);
                var bridge = new GameObject("Bridge").transform;
                bridge.SetParent(root, false);
                bridge.SetPositionAndRotation(pose.Position, Quaternion.Euler(0f, pose.Yaw, 0f));
                Color c = Themes[ZoneAt(checkpoints, d)].Buildings[0];
                GameAssets.Primitive(PrimitiveType.Cube, "Deck", c, bridge, new Vector3(0f, 19f, 0f), new Vector3(46f, 1.5f, 5f));
                GameAssets.Primitive(PrimitiveType.Cube, "PierL", c * 0.85f, bridge, new Vector3(-22f, 9.5f, 0f), new Vector3(2.5f, 19f, 4f));
                GameAssets.Primitive(PrimitiveType.Cube, "PierR", c * 0.85f, bridge, new Vector3(22f, 9.5f, 0f), new Vector3(2.5f, 19f, 4f));
            }

            // Floating asteroids high on the sides (decor).
            var prefabs = GameAssets.AsteroidPrefabs;
            for (float d = 60f; d < end; d += 55f)
            {
                float lateral = (rng.NextDouble() < 0.5 ? -1f : 1f) * R(14f, 34f);
                float height = R(16f, 30f);
                float scale = R(1.5f, 4f);
                int which = rng.Next(1000);
                if (d < startDistance - 60f) continue;
                PlaceAsteroid(root, path, d, lateral, height, scale, prefabs, which);
            }
        }

        static void BuildEvents(Transform root, RailPath path, List<LevelEvent> events, float startDistance)
        {
            var rng = new System.Random(77);
            foreach (var e in events)
            {
                float h = (float)rng.NextDouble(); // drawn for every event so the layout never shifts
                if (e.IsDynamic) continue;
                float minDistance = e.Kind == EventKind.SupplyRing ? startDistance + 40f : startDistance + 120f;
                if (e.Distance < minDistance) continue;

                var pose = path.Evaluate(e.Distance);
                Quaternion facing = Quaternion.Euler(0f, pose.Yaw, 0f);
                switch (e.Kind)
                {
                    case EventKind.Turret:
                    {
                        float lat = Mathf.Abs(e.Lateral) < 3f ? 3f * Mathf.Sign(e.Lateral + 0.01f) : e.Lateral;
                        Turret.Create(root, pose.Position + pose.Right * lat, Quaternion.Euler(0f, pose.Yaw + 180f, 0f), e.Distance, lat, e.Drop);
                        break;
                    }
                    case EventKind.TurretPair:
                        Turret.Create(root, pose.Position + pose.Right * -11f, Quaternion.Euler(0f, pose.Yaw + 180f, 0f), e.Distance, -11f, e.Drop);
                        Turret.Create(root, pose.Position + pose.Right * 11f, Quaternion.Euler(0f, pose.Yaw + 180f, 0f), e.Distance, 11f, PickupKind.None);
                        break;
                    case EventKind.Tower:
                        PlaceBox(root, path, e.Distance, e.Lateral, 3f + h * 2f, 22f + h * 8f, 4f + h * 3f, ObstacleColor, "Tower");
                        break;
                    case EventKind.Block:
                        PlaceBox(root, path, e.Distance, e.Lateral * 0.5f, 10f + h * 4f, 5f + h * 3f, 5f + h * 3f, ObstacleColor, "Block");
                        break;
                    case EventKind.SlidingWall:
                        SlidingWall.Create(root, pose.Position, pose.Yaw, h * 6f);
                        break;
                    case EventKind.SpinningBar:
                        SpinningBar.Create(root, LevelLayout.PointOnRail(path, e.Distance, 0f, 0.5f), pose.Yaw, h < 0.5f ? 45f : -45f);
                        break;
                    case EventKind.SupplyRing:
                        Pickup.Spawn(PickupKind.SupplyRing, path, e.Distance, e.Lateral, -1f + h * 4f, root);
                        break;
                }
            }
        }

        static void BuildGates(Transform root, RailPath path, CheckpointTracker checkpoints)
        {
            for (int i = 0; i < checkpoints.Count; i++)
            {
                float d = checkpoints.GetDistance(i);
                var pose = path.Evaluate(d);
                var gate = new GameObject("CheckpointGate" + (i + 1)).transform;
                gate.SetParent(root, false);
                gate.SetPositionAndRotation(pose.Position, Quaternion.Euler(0f, pose.Yaw, 0f));
                GameAssets.Primitive(PrimitiveType.Cube, "PillarL", GateColor, gate, new Vector3(-12f, 8f, 0f), new Vector3(1.2f, 16f, 1.2f));
                GameAssets.Primitive(PrimitiveType.Cube, "PillarR", GateColor, gate, new Vector3(12f, 8f, 0f), new Vector3(1.2f, 16f, 1.2f));
                GameAssets.Primitive(PrimitiveType.Cube, "Top", GateColor, gate, new Vector3(0f, 16f, 0f), new Vector3(25.2f, 1.2f, 1.2f));
            }
        }

        static void PlaceBox(Transform root, RailPath path, float d, float lateral, float width, float height, float depth, Color color, string name)
        {
            var pose = path.Evaluate(d);
            var go = GameAssets.Primitive(PrimitiveType.Cube, name, color, root, Vector3.zero, new Vector3(width, height, depth), keepCollider: true);
            go.transform.SetPositionAndRotation(pose.Position + pose.Right * lateral + Vector3.up * (height * 0.5f), Quaternion.Euler(0f, pose.Yaw, 0f));
            go.AddComponent<Obstacle>().contactDamage = 10;
        }

        static void PlaceAsteroid(Transform root, RailPath path, float d, float lateral, float height, float scale, GameObject[] prefabs, int which)
        {
            var pose = path.Evaluate(d);
            Vector3 pos = pose.Position + pose.Right * lateral + Vector3.up * height;
            GameObject go;
            if (prefabs != null && prefabs.Length > 0 && prefabs[which % prefabs.Length] != null)
            {
                go = new GameObject("Asteroid");
                go.transform.SetParent(root, false);
                go.transform.position = pos;
                var model = Object.Instantiate(prefabs[which % prefabs.Length], go.transform);
                model.transform.localPosition = Vector3.zero;
                model.transform.localRotation = Quaternion.identity;
                GameAssets.StripToVisuals(model);
                GameAssets.FitToSize(model.transform, go.transform, scale * 2.5f);
            }
            else
            {
                go = GameAssets.Primitive(PrimitiveType.Sphere, "Rock", new Color(0.45f, 0.4f, 0.35f), root, Vector3.zero, Vector3.one * scale * 2f);
                go.transform.position = pos;
            }
            go.transform.rotation = Quaternion.Euler(which % 360, (which * 7) % 360, 0f);
            var spin = go.AddComponent<Spinner>();
            spin.degreesPerSecond = new Vector3(10f + which % 20, 15f, 0f);
        }
    }
}

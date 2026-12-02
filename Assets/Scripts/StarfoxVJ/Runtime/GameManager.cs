using System.Collections;
using System.Collections.Generic;
using StarfoxVJ.Logic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace StarfoxVJ
{
    /// <summary>
    /// Runs the Game scene: moves the rail anchor, tracks checkpoints, handles death/respawn,
    /// the boss fight, pause, the debug keys 0-3 and returning to the menu.
    /// </summary>
    [DefaultExecutionOrder(-50)]
    public class GameManager : MonoBehaviour
    {
        public enum State { Playing, Dying, GameOver, Victory }

        public static GameManager Instance { get; private set; }

        static Transform dynamicRoot;
        /// <summary>Parent for projectiles and effects, cleared on respawn.</summary>
        public static Transform DynamicRoot
        {
            get
            {
                if (dynamicRoot == null) dynamicRoot = new GameObject("Dynamic").transform;
                return dynamicRoot;
            }
        }

        public RailPath Path { get; private set; }
        public ShipStats Stats { get; private set; }
        public CheckpointTracker Checkpoints { get; private set; }
        public List<LevelEvent> Events { get; private set; }
        /// <summary>Enemies destroyed (shown on the HUD, like the hit counter of the original).</summary>
        public int Hits { get; private set; }
        public float Distance { get; private set; }
        public float CurrentSpeed { get; private set; }
        public State CurrentState { get; private set; }
        public bool Paused { get; private set; }
        public PlayerShip Player { get; private set; }

        /// <summary>F1 toggles invincibility (debug, handy for recording the demo).</summary>
        public bool IsInvincible { get; private set; }

        public Vector3 RailForward => rail.forward;
        public Vector3 RailVelocity => rail.forward * CurrentSpeed;
        public bool PlayerCanBeTargeted => CurrentState == State.Playing && Player != null && Player.Alive;

        Transform rail;
        Camera cam;
        ShipCamera shipCamera;
        Hud hud;
        Transform level;
        Boss boss;
        bool bossAnnounced;
        float bossStartDistance;
        int nextEvent;

        void Awake()
        {
            Instance = this;
        }

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
            Time.timeScale = 1f;
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }

        void Start()
        {
            Path = LevelLayout.BuildPath();
            Checkpoints = LevelLayout.BuildCheckpoints(Path);
            Stats = new ShipStats();
            Events = LevelEvents.Build(Path, Checkpoints);
            bossStartDistance = Path.Length - LevelLayout.BossApproach * 0.6f;

            SceneSetup.CreateLight();
            SceneSetup.ConfigureFog(true);
            cam = SceneSetup.CreateCamera("Main Camera");
            shipCamera = cam.gameObject.AddComponent<ShipCamera>();

            rail = new GameObject("Rail").transform;
            var shipGo = new GameObject("PlayerShip");
            shipGo.transform.SetParent(rail, false);
            Player = shipGo.AddComponent<PlayerShip>();
            Player.Init(this, cam);

            shipCamera.rail = rail;
            shipCamera.ship = Player;

            hud = Hud.Create(Resume, GoToMenu);
            Ui.EnsureEventSystem();

            RespawnAt(0f);
            hud.ShowMessage("MISSION START", 3f);
            hud.SetHint("WASD move  ·  Mouse aim  ·  Left click laser  ·  Right click bomb  ·  Space / Q / E barrel roll  ·  Esc pause");
            StartCoroutine(Fade(1f, 0f, 0.8f));
            StartCoroutine(HideHintLater(8f));
        }

        IEnumerator HideHintLater(float seconds)
        {
            yield return new WaitForSeconds(seconds);
            hud.SetHint("");
        }

        void Update()
        {
            var kb = Keyboard.current;
            if (kb != null && kb.escapeKey.wasPressedThisFrame)
            {
                if (CurrentState == State.GameOver || CurrentState == State.Victory) GoToMenu();
                else if (Paused) Resume();
                else Pause();
            }
            if (Paused) return;

            if (kb != null && CurrentState == State.Playing)
            {
                if (kb.digit0Key.wasPressedThisFrame || kb.numpad0Key.wasPressedThisFrame) DebugJump(0);
                if (kb.digit1Key.wasPressedThisFrame || kb.numpad1Key.wasPressedThisFrame) DebugJump(1);
                if (kb.digit2Key.wasPressedThisFrame || kb.numpad2Key.wasPressedThisFrame) DebugJump(2);
                if (kb.digit3Key.wasPressedThisFrame || kb.numpad3Key.wasPressedThisFrame) DebugJump(3);
                if (kb.f1Key.wasPressedThisFrame)
                {
                    IsInvincible = !IsInvincible;
                    hud.ShowMessage(IsInvincible ? "INVINCIBLE ON" : "INVINCIBLE OFF", 1.5f);
                }
            }

            // Move along the rail. The rail stops at its end for the boss fight; slow to a halt when dying.
            float targetSpeed = CurrentState == State.Dying ? 0f : LevelLayout.RailSpeed;
            if (Distance >= Path.Length) targetSpeed = 0f;
            CurrentSpeed = Mathf.MoveTowards(CurrentSpeed, targetSpeed, (CurrentState == State.Dying ? 20f : 40f) * Time.deltaTime);
            Distance = Mathf.Min(Path.Length, Distance + CurrentSpeed * Time.deltaTime);
            PlaceRail();

            if (CurrentState == State.Playing)
            {
                int reached = Checkpoints.Update(Distance);
                if (reached >= 0)
                {
                    hud.ShowMessage("CHECKPOINT " + (reached + 1));
                    Sfx.Play(Sfx.Checkpoint, 0.8f);
                }

                SpawnDueEvents();

                if (!bossAnnounced && Distance >= bossStartDistance && boss != null)
                {
                    bossAnnounced = true;
                    boss.Activate();
                    hud.ShowMessage("WARNING: BOSS APPROACHING", 3f);
                }
            }

            bool showReticle = CurrentState == State.Playing && Player.Alive;
            hud.SetReticle(Player.AimScreenPosition, showReticle);
            hud.SetBoss(bossAnnounced && boss != null && boss.Active, boss != null ? boss.HealthFraction : 0f);
        }

        void PlaceRail()
        {
            var pose = Path.Evaluate(Distance);
            rail.SetPositionAndRotation(pose.Position + Vector3.up * LevelLayout.AnchorHeight, Quaternion.Euler(0f, pose.Yaw, 0f));
        }

        /// <summary>Clears the level and starts flying from <paramref name="distance"/>.</summary>
        void RespawnAt(float distance)
        {
            if (level != null) Destroy(level.gameObject);
            if (dynamicRoot != null) Destroy(dynamicRoot.gameObject);
            dynamicRoot = null;

            level = LevelBuilder.Build(Path, Checkpoints, Events, distance);
            nextEvent = LevelEvents.FirstDynamicIndex(Events, distance + 30f, 0f);
            var arena = Path.Evaluate(Path.Length + LevelLayout.BossArenaAhead);
            boss = Boss.Create(level, arena.Position + Vector3.up * (LevelLayout.AnchorHeight + 2f), Quaternion.LookRotation(arena.Forward));
            bossAnnounced = false;

            Distance = distance;
            CurrentSpeed = LevelLayout.RailSpeed;
            PlaceRail();
            Player.ResetShip();
            shipCamera.Snap();

            CurrentState = State.Playing;
            hud.HideEnd();
            hud.SetFade(0f);
            RefreshHud();
            SetGameplayCursor(true);
        }

        public void RefreshHud()
        {
            if (hud != null) hud.SetStats(Stats.ShieldFraction, Stats.Lives, Stats.Bombs, Stats.LaserLevel, Hits);
        }

        /// <summary>Spawns fighters and chasers whose distance has been reached.</summary>
        void SpawnDueEvents()
        {
            while (nextEvent < Events.Count)
            {
                var e = Events[nextEvent];
                if (!e.IsDynamic) { nextEvent++; continue; }
                if (Distance < e.Distance) break;
                nextEvent++;
                if (e.Kind == EventKind.Squadron) Fighter.SpawnSquadron(190f, e.Drop, nextEvent);
                else Chaser.Spawn(e.Drop);
            }
        }

        public void AddHit()
        {
            Hits++;
            RefreshHud();
        }

        public void CollectPickup(PickupKind kind, Vector3 position)
        {
            switch (kind)
            {
                case PickupKind.SupplyRing:
                    Stats.RestoreShield(Pickup.SupplyRingShield);
                    hud.ShowMessage("SHIELD +" + Pickup.SupplyRingShield, 1.2f);
                    break;
                case PickupKind.LaserUpgrade:
                    bool upgraded = Stats.UpgradeLaser();
                    hud.ShowMessage(!upgraded ? "LASER MAX" : Stats.LaserLevel >= 2 ? "HYPER LASER!" : "TWIN LASER!", 1.5f);
                    break;
                case PickupKind.Bomb:
                    Stats.AddBombs(1);
                    hud.ShowMessage("BOMB +1", 1.2f);
                    break;
            }
            Explosion.Spawn(position, 2.5f, new Color(0.7f, 0.9f, 1f), 6);
            Sfx.Play(Sfx.Pickup, 0.8f);
            RefreshHud();
        }

        public void Shake(float amount)
        {
            if (shipCamera != null) shipCamera.AddShake(amount);
        }

        /// <summary>Debug keys: 0 = start, 1 = checkpoint 1, 2 = checkpoint 2, 3 = boss.</summary>
        public void DebugJump(int key)
        {
            key = Mathf.Clamp(key, 0, 3);
            StopAllCoroutines();
            hud.SetHint("");
            Checkpoints.SetReached(key == 0 ? -1 : key == 3 ? Checkpoints.Count - 1 : key - 1);
            float d = LevelLayout.JumpDistance(key, Path, Checkpoints);
            Stats.RestoreShield(Stats.MaxShield);
            RespawnAt(d);
            hud.ShowMessage(key == 0 ? "START" : key == 3 ? "BOSS" : "CHECKPOINT " + key, 1.5f);
        }

        /// <summary>Debug/test helper (F1 does the same from the keyboard).</summary>
        public void SetInvincible(bool on) => IsInvincible = on;

        public void OnPlayerDestroyed()
        {
            if (CurrentState != State.Playing) return;
            StartCoroutine(DeathSequence());
        }

        IEnumerator DeathSequence()
        {
            CurrentState = State.Dying;
            Player.Explode();
            Shake(1.2f);
            yield return new WaitForSeconds(1.8f);

            Stats.LoseLife();
            RefreshHud();
            yield return Fade(0f, 1f, 0.6f);

            if (Stats.IsGameOver)
            {
                CurrentState = State.GameOver;
                SetGameplayCursor(false);
                hud.SetFade(0.6f);
                hud.ShowEnd("GAME OVER", "All ships lost  ·  Hits: " + Hits, "Retry", RestartGame);
                yield break;
            }

            Stats.Respawn();
            float restart = Checkpoints.RespawnDistance;
            RespawnAt(restart);
            hud.SetFade(1f);
            hud.ShowMessage(restart > 0f ? "CONTINUE FROM CHECKPOINT" : "TRY AGAIN", 2.5f);
            yield return Fade(1f, 0f, 0.6f);
        }

        public void OnBossDefeated(Vector3 position)
        {
            if (CurrentState != State.Playing) return;
            StartCoroutine(VictorySequence(position));
        }

        IEnumerator VictorySequence(Vector3 position)
        {
            CurrentState = State.Victory;
            Player.Controllable = false;
            hud.SetBoss(false, 0f);
            for (int i = 0; i < 6; i++)
            {
                Explosion.Spawn(position + Random.insideUnitSphere * 6f, Random.Range(5f, 10f), new Color(1f, 0.6f, 0.15f), 8);
                Sfx.Play(Sfx.BigExplosion, 0.8f, Random.Range(0.8f, 1.1f));
                Shake(0.5f);
                yield return new WaitForSeconds(0.3f);
            }
            hud.ShowMessage("MISSION COMPLETE", 4f);
            yield return new WaitForSeconds(2f);
            SetGameplayCursor(false);
            hud.ShowEnd("MISSION COMPLETE", "Boss destroyed  ·  Hits: " + Hits, "Credits", () => LoadScene(SceneNames.Credits));
        }

        void RestartGame()
        {
            StopAllCoroutines();
            Stats = new ShipStats();
            Hits = 0;
            Checkpoints.Reset();
            RespawnAt(0f);
            hud.ShowMessage("MISSION START", 2f);
        }

        void Pause()
        {
            if (CurrentState != State.Playing && CurrentState != State.Dying) return;
            Paused = true;
            Time.timeScale = 0f;
            hud.ShowPause(true);
            SetGameplayCursor(false);
        }

        void Resume()
        {
            Paused = false;
            Time.timeScale = 1f;
            hud.ShowPause(false);
            SetGameplayCursor(true);
        }

        void GoToMenu() => LoadScene(SceneNames.Menu);

        void LoadScene(string sceneName)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(sceneName);
        }

        static void SetGameplayCursor(bool gameplay)
        {
            Cursor.visible = !gameplay;
            Cursor.lockState = gameplay ? CursorLockMode.Confined : CursorLockMode.None;
        }

        IEnumerator Fade(float from, float to, float seconds)
        {
            for (float t = 0f; t < seconds; t += Time.deltaTime)
            {
                hud.SetFade(Mathf.Lerp(from, to, t / seconds));
                yield return null;
            }
            hud.SetFade(to);
        }
    }
}

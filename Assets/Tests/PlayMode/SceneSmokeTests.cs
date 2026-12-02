using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace StarfoxVJ.Tests
{
    /// <summary>
    /// Loads each scene and lets it run. Any exception or error log fails the test
    /// (Unity Test Framework does that automatically).
    /// </summary>
    public class SceneSmokeTests
    {
        [TearDown]
        public void TearDown()
        {
            Time.timeScale = 1f;
        }

        [UnityTest]
        public IEnumerator Menu_Loads_WithPlayButton()
        {
            yield return LoadAndWait("Menu", 0.5f);
            Assert.IsNotNull(GameObject.Find("PlayButton"), "Play button missing");
            Assert.IsNotNull(Camera.main, "no main camera");
        }

        [UnityTest]
        public IEnumerator Credits_Loads()
        {
            yield return LoadAndWait("Credits", 0.5f);
            Assert.IsNotNull(GameObject.Find("CreditsText"));
        }

        [UnityTest]
        public IEnumerator Game_Loads_AndTheRailMovesForward()
        {
            yield return LoadAndWait("Game", 0.2f);
            var ship = GameObject.Find("PlayerShip");
            var rail = GameObject.Find("Rail");
            Assert.IsNotNull(ship, "PlayerShip missing");
            Assert.IsNotNull(rail, "Rail missing");
            Assert.IsNotNull(GameObject.Find("HUD"), "HUD missing");
            Assert.IsNotNull(GameObject.Find("Boss"), "Boss missing");

            Vector3 start = rail.transform.position;
            yield return new WaitForSeconds(1f);
            Assert.Greater(Vector3.Distance(start, rail.transform.position), 10f, "rail did not move");
        }

        [UnityTest]
        public IEnumerator Game_DebugJumpKeys_MoveTheShipForward()
        {
            yield return LoadAndWait("Game", 0.2f);
            var manager = GameObject.Find("Bootstrap");
            var rail = GameObject.Find("Rail");
            Assert.IsNotNull(manager, "Bootstrap object missing");

            Vector3 atStart = rail.transform.position;
            for (int key = 1; key <= 3; key++)
            {
                manager.SendMessage("DebugJump", key);
                yield return null;
                yield return null;
                Assert.Greater(Vector3.Distance(atStart, rail.transform.position), 100f, "jump " + key + " did not move the rail");
            }

            // Back to the start of the rail (the origin, 7 m above the ground).
            manager.SendMessage("DebugJump", 0);
            yield return null;
            Assert.Less(Vector3.Distance(new Vector3(0f, 7f, 0f), rail.transform.position), 5f);
        }

        [UnityTest]
        public IEnumerator Game_SpawnsEnemiesObstaclesAndPickups()
        {
            yield return LoadAndWait("Game", 0.2f);
            var manager = GameObject.Find("Bootstrap");
            manager.SendMessage("SetInvincible", true);
            manager.SendMessage("DebugJump", 1);
            yield return null;

            Assert.IsNotNull(GameObject.Find("Turret"), "no turrets");
            Assert.IsNotNull(GameObject.Find("SlidingWall"), "no sliding walls");
            Assert.IsNotNull(GameObject.Find("SpinningBar"), "no spinning bars");
            Assert.IsNotNull(GameObject.Find("Pickup_SupplyRing"), "no supply rings");

            bool sawFighter = false, sawChaser = false;
            for (float t = 0f; t < 14f && !(sawFighter && sawChaser); t += Time.deltaTime)
            {
                sawFighter |= GameObject.Find("Fighter") != null;
                sawChaser |= GameObject.Find("Chaser") != null;
                yield return null;
            }
            Assert.IsTrue(sawFighter, "no fighter squadron appeared");
            Assert.IsTrue(sawChaser, "no chaser appeared after checkpoint 1");
        }

        [UnityTest]
        public IEnumerator Game_RunsForAFewSeconds_WithoutErrors()
        {
            yield return LoadAndWait("Game", 4f);
            Assert.IsNotNull(GameObject.Find("PlayerShip"));
        }

        static IEnumerator LoadAndWait(string scene, float seconds)
        {
            SceneManager.LoadScene(scene);
            yield return null;
            yield return null;
            yield return new WaitForSeconds(seconds);
        }
    }
}

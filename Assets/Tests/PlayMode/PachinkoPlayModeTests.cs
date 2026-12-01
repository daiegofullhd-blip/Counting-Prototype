using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class PachinkoPlayModeTests
{
    [UnitySetUp]
    public IEnumerator LoadGame()
    {
        SceneManager.LoadScene("PachinkoGravityDrop");
        yield return null;
    }

    [UnityTest]
    public IEnumerator BoardAndHudAreComplete()
    {
        PachinkoGameManager manager = Object.FindFirstObjectByType<PachinkoGameManager>();
        PachinkoLauncher launcher = Object.FindFirstObjectByType<PachinkoLauncher>();
        Assert.NotNull(manager);
        Assert.NotNull(launcher);
        Assert.AreEqual(5, Object.FindObjectsByType<PachinkoPocket>(FindObjectsSortMode.None).Length);
        Assert.GreaterOrEqual(GameObject.Find("Peg Field").transform.childCount, 60);
        Assert.NotNull(GameObject.Find("HUD Canvas"));
        Assert.IsTrue(launcher.LaunchBall());
        yield return null;
        Assert.AreEqual(1, manager.BallsLaunched);
        Assert.AreEqual(19, manager.BallsLeft);
        Assert.AreEqual(1, Object.FindObjectsByType<PachinkoBall>(FindObjectsSortMode.None).Length);
        manager.ResetGame();
        yield return null;
    }

    [UnityTest]
    public IEnumerator EveryPocketCountsOnceAndRestartResets()
    {
        PachinkoGameManager manager = Object.FindFirstObjectByType<PachinkoGameManager>();
        int[] values = Object.FindObjectsByType<PachinkoPocket>(FindObjectsSortMode.None)
            .Select(pocket => pocket.Points).OrderBy(value => value).ToArray();
        CollectionAssert.AreEqual(new[] { 10, 10, 25, 25, 50 }, values);

        foreach (int value in values)
        {
            Assert.IsTrue(manager.TryRegisterLaunch());
            PachinkoBall ball = new GameObject("Test Ball").AddComponent<PachinkoBall>();
            ball.Initialize(manager);
            manager.RegisterResult(ball, value);
            manager.RegisterResult(ball, value);
        }

        Assert.AreEqual(5, manager.Count);
        Assert.AreEqual(120, manager.Score);
        Assert.AreEqual(5, manager.BallsResolved);
        manager.ResetGame();
        yield return null;
        Assert.AreEqual(0, manager.Count);
        Assert.AreEqual(0, manager.Score);
        Assert.AreEqual(20, manager.BallsLeft);
        Assert.IsFalse(manager.IsGameComplete);
    }

    [UnityTest]
    public IEnumerator BallsBeginDroppingAutomatically()
    {
        PachinkoGameManager manager = Object.FindFirstObjectByType<PachinkoGameManager>();
        Assert.NotNull(manager);
        Assert.AreEqual(0, manager.BallsLaunched);

        yield return new WaitForSeconds(1f);

        Assert.GreaterOrEqual(manager.BallsLaunched, 1,
            "The Counting Prototype should begin dropping balls without requiring keyboard input.");
        Assert.Less(manager.BallsLeft, manager.TotalBalls);
        manager.ResetGame();
        yield return null;
    }

    [UnityTest]
    public IEnumerator GameCompletesOnlyAfterTwentyResolvedBalls()
    {
        PachinkoGameManager manager = Object.FindFirstObjectByType<PachinkoGameManager>();
        for (int i = 0; i < manager.TotalBalls; i++)
        {
            Assert.IsTrue(manager.TryRegisterLaunch());
            PachinkoBall ball = new GameObject("Full Game Ball " + i).AddComponent<PachinkoBall>();
            ball.Initialize(manager);
            manager.RegisterResult(ball, i % 2 == 0 ? 10 : 25);
        }

        Assert.AreEqual(20, manager.BallsLaunched);
        Assert.AreEqual(20, manager.BallsResolved);
        Assert.AreEqual(20, manager.Count);
        Assert.AreEqual(350, manager.Score);
        Assert.IsTrue(manager.IsGameComplete);
        Assert.IsTrue(GameObject.Find("Game Complete Panel").activeSelf);
        Assert.IsFalse(manager.TryRegisterLaunch());
        yield return null;
    }
}

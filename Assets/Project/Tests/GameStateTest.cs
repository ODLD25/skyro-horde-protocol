using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using System;

public class GameStateTest
{
    // A Test behaves as an ordinary method
    [Test]
    public void GameStateTestSimplePasses()
    {
        GameObject testSubject = new GameObject("TestSubject");
        testSubject.AddComponent<Rigidbody>();
        RunState runState = testSubject.AddComponent<RunState>();

        runState.gameState = GameState.Run;

        Assert.IsTrue(runState.Submit(new MoveCommand()));
        //Assert.IsTrue(runState.Submit(new RotateCommand()));
        Assert.IsTrue(runState.Submit(new FireCommand()));
        Assert.IsTrue(runState.Submit(new PauseCommand()));

        Assert.IsFalse(runState.Submit(new RetryCommand(true)));

        runState.gameState = GameState.Paused;

        Assert.IsFalse(runState.Submit(new MoveCommand()));
        //Assert.IsFalse(runState.Submit(new RotateCommand()));
        Assert.IsFalse(runState.Submit(new FireCommand()));
        Assert.IsFalse(runState.Submit(new RetryCommand(true)));
        
        Assert.IsTrue(runState.Submit(new PauseCommand()));
        
        runState.gameState = GameState.GameOver;

        Assert.IsTrue(runState.Submit(new MoveCommand()));
        //Assert.IsTrue(runState.Submit(new RotateCommand()));
        Assert.IsTrue(runState.Submit(new FireCommand()));
        Assert.IsTrue(runState.Submit(new RetryCommand(true)));
        
        Assert.IsFalse(runState.Submit(new PauseCommand()));

        UnityEngine.Object.DestroyImmediate(testSubject);
    }

    // A UnityTest behaves like a coroutine in Play Mode. In Edit Mode you can use
    // `yield return null;` to skip a frame.
    [UnityTest]
    public IEnumerator GameStateTestWithEnumeratorPasses()
    {
        // Use the Assert class to test conditions.
        // Use yield to skip a frame.
        yield return null;
    }
}

using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace HordeProtocol.Tests
{
    public class ArenaSmokeTest
    {
        private const string ArenaScene = "Arena";
        private const int FramesToRun = 300;

        [UnityTest]
        public IEnumerator Arena_LoadsAndRunsWithoutErrors()
        {
            LogAssert.ignoreFailingMessages = false;

            // 1. Načítajte Arénu cez SceneManager.LoadSceneAsync a počkajte, kým sa načíta.
            var test = SceneManager.LoadSceneAsync("Arena");
            yield return test;
            
            // 2. Overte, že aktívna scéna sa volá ArenaScene.
            Assert.IsTrue(SceneManager.GetActiveScene().name == ArenaScene);

            // 3. Overte, že v scéne je objekt, ktorý má v poli Tag hodnotu Player (GameObject.FindWithTag).
            Assert.IsTrue(GameObject.FindWithTag("Player"));
            
            // 4. Nechajte hru bežať FramesToRun snímok.
            int frameCount = 0;

            while (frameCount < FramesToRun)
            {
                frameCount++;
                yield return null;
            }

            yield return null;
        }
    }
}
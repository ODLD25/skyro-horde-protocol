using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace HordeProtocol.Editor
{
    public static class HordeBuild
    {
        private const string WindowsPath = "Builds/Windows/HordeProtocol.exe";

        [MenuItem("Horde/Build/Windows")]
        public static void BuildWindowsFromMenu()
        {
            Build(BuildTarget.StandaloneWindows, WindowsPath);
        }

        public static void BuildWindowsFromCommandLine()
        {
            // Zavolajte Build pre Windows a podľa výsledku ukončite Unity kódom 0 alebo 1.
            Build(BuildTarget.StandaloneWindows, WindowsPath);
        }

        private static bool Build(BuildTarget target, string locationPathName)
        {
            // 1. Zo Scene List vezmite cesty scén, ktoré majú enabled.
            // 2. Naplňte BuildPlayerOptions.
            // 3. Zavolajte BuildPipeline.BuildPlayer a pozrite sa na report.summary.result.
            // 4. Vráťte true, len keď je výsledok BuildResult.Succeeded.

            // Zavolajte Build pre Windows. Výsledok stačí vypísať do konzoly.
            BuildPlayerOptions buildPlayerOptions = new BuildPlayerOptions();
            buildPlayerOptions.locationPathName = locationPathName;
            buildPlayerOptions.scenes = new[] { "Assets/Scenes/Arena.unity" };
            buildPlayerOptions.target = target;

            BuildPipeline.BuildPlayer(buildPlayerOptions);

            if(BuildResult.Succeeded == BuildPipeline.BuildPlayer(buildPlayerOptions).summary.result)
            {
                Debug.Log("Build succeeded!");
                return true;
            }

            Debug.LogError("Build failed!");
            return false;
        }
    }
}
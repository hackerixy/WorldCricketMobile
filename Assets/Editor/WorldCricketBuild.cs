using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace WorldCricket {
 public static class WorldCricketBuild {
  public static void PerformBuild() {
   const string scenePath = "Assets/Scenes/Main.unity";
   Directory.CreateDirectory("Assets/Scenes");
   var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
   var root = new GameObject("World Cricket Runtime");
   root.AddComponent<CricketGameBootstrap>();
   EditorSceneManager.SaveScene(scene, scenePath);
   EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(scenePath, true) };
   Directory.CreateDirectory("build/iOS");
   var options = new BuildPlayerOptions {
    scenes = new[] { scenePath },
    locationPathName = "build/iOS",
    target = BuildTarget.iOS,
    options = BuildOptions.None
   };
   var report = BuildPipeline.BuildPlayer(options);
   if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
    throw new System.Exception("iOS build failed: " + report.summary.result + " / " + report.summary.totalErrors + " errors");
  }
 }
}

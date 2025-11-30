using MelonLoader;
using UnityEngine;
using System.IO;
using System.Reflection;

// Correct assembly info
[assembly: MelonLoader.MelonInfo(typeof(MimesisTestMod.TestMod), "Mimesis Test Mod", "1.0.0", "Skoody")]
[assembly: MelonLoader.MelonGame(null, "MIMESIS")]

namespace MimesisTestMod
{
    public class TestMod : MelonMod
    {
        // This OnGUI confirms the mod is loaded and ready.
        public override void OnGUI()
        {
            GUI.Label(new Rect(10, 10, 500, 40), "Mimesis Leprechaun Mod Active.");
        }

        // This function is called whenever a new scene is loaded in the game.
        public override void OnSceneWasLoaded(int buildIndex, string sceneName)
        {
            // We only want to spawn the object in the correct scene.
            if (sceneName == "scene_Outer_a")
            {
                LoggerInstance.Msg("Correct game scene 'scene_Outer_a' detected! Spawning object...");

                string modsDirectory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
                string bundlePath = Path.Combine(modsDirectory, "leprechaunbundle");

                LoggerInstance.Msg($"Searching for AssetBundle at: {bundlePath}");

                if (File.Exists(bundlePath))
                {
                    var myLoadedAssetBundle = AssetBundle.LoadFromFile(bundlePath);
                    if (myLoadedAssetBundle == null)
                    {
                        LoggerInstance.Error("Failed to load AssetBundle!");
                        return;
                    }

                    var prefab = myLoadedAssetBundle.LoadAsset<GameObject>("Leprechaun_Pose");
                    if (prefab == null)
                    {
                        LoggerInstance.Error("Failed to load prefab 'Leprechaun_Pose' from AssetBundle!");
                        return;
                    }

                    // --- FINAL POSITION ---
                    // Using the coordinates found with the position logger.
                    Vector3 spawnPosition = new Vector3(-74.27789f, 2.280007f, -8.158507f);
                    LoggerInstance.Msg($"Spawning creature at final position: {spawnPosition}");

                    GameObject spawnedObject = GameObject.Instantiate(prefab, spawnPosition, Quaternion.identity);

                    // --- FINAL SCALE ---
                    // Re-applying the 10% scale.
                    spawnedObject.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
                    LoggerInstance.Msg("Scaled down creature to 10%.");

                    // --- SHADER FIX V2: DYNAMIC SHADER FINDER ---
                    // Find a working shader from an existing object in the scene
                    // to avoid the pink/invisible texture issue.
                    LoggerInstance.Msg("Attempting to fix shader...");
                    Shader workingShader = null;
                    var allRenderers = GameObject.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None);
                    foreach (var sceneRenderer in allRenderers)
                    {
                        if (sceneRenderer.material != null && sceneRenderer.material.shader != null)
                        {
                            workingShader = sceneRenderer.material.shader;
                            LoggerInstance.Msg($"Found a working shader: '{workingShader.name}' from object '{sceneRenderer.gameObject.name}'");
                            break; // Found a shader, no need to look further.
                        }
                    }

                    if (workingShader != null)
                    {
                        // Apply the found shader to our spawned object.
                        var customRenderers = spawnedObject.GetComponentsInChildren<Renderer>();
                        foreach (var renderer in customRenderers)
                        {
                            foreach (var material in renderer.materials)
                            {
                                material.shader = workingShader;
                            }
                        }
                        LoggerInstance.Msg("Successfully applied the found shader to the custom object.");
                    }
                    else
                    {
                        LoggerInstance.Error("Could not find a working shader in the scene!");
                    }

                    LoggerInstance.Msg("Object spawn process complete!");
                }
                else
                {
                    LoggerInstance.Error("AssetBundle file 'leprechaunbundle' not found in the Mods folder!");
                }
            }
        }
    }
}

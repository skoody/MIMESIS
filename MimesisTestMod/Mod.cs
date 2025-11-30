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

                    // --- SHADER FIX ---
                    // Applying the standard shader to prevent pink textures.
                    var renderers = spawnedObject.GetComponentsInChildren<Renderer>();
                    foreach (var renderer in renderers)
                    {
                        foreach (var material in renderer.materials)
                        {
                            material.shader = Shader.Find("Standard");
                        }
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

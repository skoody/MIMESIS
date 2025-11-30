using MelonLoader;
using UnityEngine;
using System.IO; // Required for Path operations

// Correct assembly info from previous successful debugging
[assembly: MelonLoader.MelonInfo(typeof(MimesisTestMod.TestMod), "Mimesis Test Mod", "1.0.0", "Skoody")]
[assembly: MelonLoader.MelonGame(null, "MIMESIS")] // Wildcard for developer name to improve compatibility on Proton/Wine

namespace MimesisTestMod
{
    public class TestMod : MelonMod
    {
        // This OnGUI is useful for quick debugging to see if the mod is running.
        public override void OnGUI()
        {
            GUI.Label(new Rect(10, 10, 500, 40), "Mimesis Test Mod Loaded. Attempting to spawn creature in Lobby...");
        }

        // This function is called whenever a new scene is loaded in the game.
        public override void OnSceneWasLoaded(int buildIndex, string sceneName)
        {
            // We'll target the "Lobby" scene. If this doesn't work, we might need to find the correct scene name.
            if (sceneName == "Lobby")
            {
                LoggerInstance.Msg("Lobby scene detected! Attempting to spawn creature.");

                // Construct the full path to our AssetBundle file.
                // MelonUtils.GetModsDirectory() gives us the path to the "Mods" folder.
                string bundlePath = Path.Combine(MelonUtils.GetModsDirectory(), "leprechaunbundle");

                LoggerInstance.Msg($"Searching for AssetBundle at: {bundlePath}");

                if (File.Exists(bundlePath))
                {
                    // Load the AssetBundle from the file
                    var myLoadedAssetBundle = AssetBundle.LoadFromFile(bundlePath);

                    if (myLoadedAssetBundle == null)
                    {
                        LoggerInstance.Error("ERROR: Failed to load AssetBundle! Is the file corrupt or not a valid bundle?");
                        return;
                    }

                    // Load the prefab from the AssetBundle.
                    // This name MUST match the name of the prefab asset in your Unity project.
                    var prefab = myLoadedAssetBundle.LoadAsset<GameObject>("Leprechaun_T_Pose");

                    if (prefab == null)
                    {
                        LoggerInstance.Error("ERROR: Prefab 'Leprechaun_T_Pose' could not be loaded from the AssetBundle!");
                        return;
                    }

                    LoggerInstance.Msg("Prefab loaded successfully. Instantiating in the game world...");

                    // Create an instance of the object in the game world at position (0, 5, 0) with no rotation.
                    GameObject.Instantiate(prefab, new Vector3(0, 5, 0), Quaternion.identity);

                    LoggerInstance.Msg("Creature should now be in the game!");
                }
                else
                {
                    LoggerInstance.Error("ERROR: The AssetBundle file 'leprechaunbundle' was not found in the Mods folder!");
                }
            }
        }
    }
}

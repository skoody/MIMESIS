[assembly: MelonLoader.MelonInfo(typeof(MimesisTestMod.TestMod), "Mimesis Test Mod", "1.0.0", "Skoody")]
[assembly: MelonLoader.MelonGame(null, "MIMESIS")] // Wildcard for developer name to improve compatibility on Proton/Wine

using MelonLoader;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

namespace MimesisTestMod
{
    public class TestMod : MelonMod
    {
        public override void OnSceneWasLoaded(int buildIndex, string sceneName)
        {
            // We need to figure out the correct scene name for the lobby.
            // Common names are "Lobby", "MainMenu", or "WaitingRoom". Let's assume "WaitingRoom" for now.
            if (sceneName == "WaitingRoom")
            {
                LoggerInstance.Msg("Lobby scene loaded, creating test text...");
                CreateLobbyText();
            }
        }

        private void CreateLobbyText()
        {
            // Create a new GameObject to hold the text
            GameObject textObject = new GameObject("TestModText");
            textObject.transform.SetParent(GameObject.Find("Canvas").transform, false); // Find the main canvas to draw on

            // Add the Text component
            Text textComponent = textObject.AddComponent<Text>();

            // Set the text properties
            textComponent.text = "Die Test Mod funktionert L - Skoody";
            textComponent.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            textComponent.fontSize = 24;
            textComponent.color = Color.white;
            textComponent.alignment = TextAnchor.LowerRight;

            // Set the position and size
            RectTransform rectTransform = textComponent.GetComponent<RectTransform>();
            rectTransform.anchorMin = new Vector2(1, 0);
            rectTransform.anchorMax = new Vector2(1, 0);
            rectTransform.pivot = new Vector2(1, 0);
            rectTransform.anchoredPosition = new Vector2(-20, 20); // 20 pixels padding from the bottom right
            rectTransform.sizeDelta = new Vector2(600, 100);
        }
    }
}

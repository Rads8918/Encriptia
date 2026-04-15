using UnityEngine;
using UnityEngine.SceneManagement;

public class RoomReveal : MonoBehaviour
{
    void Start()
    {
        string currentScene = SceneManager.GetActiveScene().name;
        PlayerPrefs.SetInt(currentScene, 1);
        PlayerPrefs.Save();

        // Busca la pieza de niebla correspondiente y la revela
        FogPiece[] fogPieces = FindObjectsByType<FogPiece>(FindObjectsSortMode.None);
        foreach (FogPiece fog in fogPieces)
        {
            if (fog.sceneName == currentScene)
            {
                fog.Reveal();
                break;
            }
        }
    }
}
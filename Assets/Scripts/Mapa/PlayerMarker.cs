using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class PlayerMarker : MonoBehaviour
{
    [System.Serializable]
    public class RoomPosition
    {
        public string sceneName;
        public Vector2 mapPosition;
    }

    public List<RoomPosition> roomPositions;

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        UpdatePosition(SceneManager.GetActiveScene().name);
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        UpdatePosition(scene.name);
    }

    void UpdatePosition(string sceneName)
    {
        foreach (RoomPosition room in roomPositions)
        {
            if (room.sceneName == sceneName)
            {
                GetComponent<RectTransform>().anchoredPosition = room.mapPosition;
                gameObject.SetActive(true);
                return;
            }
        }
        gameObject.SetActive(false); // si la escena no está en la lista, oculta el marcador
    }
}

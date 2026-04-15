using UnityEngine;
using UnityEngine.InputSystem;

public class MapSystem : MonoBehaviour
{
    public GameObject mapPanel;
    public static bool hasMap = false;

    void Awake()
    {
        DontDestroyOnLoad(this.gameObject);
    }

    void Update()
    {
        if (hasMap && Keyboard.current.mKey.wasPressedThisFrame)
        {
            mapPanel.SetActive(!mapPanel.activeSelf);
        }
    }
}
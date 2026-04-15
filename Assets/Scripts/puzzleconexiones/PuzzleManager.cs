using UnityEngine;
using UnityEngine.SceneManagement;

public class PuzzleManager : MonoBehaviour
{
    public static PuzzleManager Instance;

    [Header("Conectores")]
    public Connector[] leftConnectors;
    public Connector[] rightConnectors;

    [Header("Al completar")]
    public string sceneToReturn;

    private bool puzzleCompleted = false;

    void Awake()
    {
        Instance = this;
    }

    void Update()
    {
        if (!puzzleCompleted)
            CheckIfCompleted();
    }

    void CheckIfCompleted()
    {
        foreach (Connector c in leftConnectors)
        {
            if (!c.isConnected)
                return;
        }

        // Todos conectados
        puzzleCompleted = true;
        Debug.Log("¡Puzzle completado!");
        Invoke("ReturnToScene", 1.5f); // espera 1.5 segundos y regresa
    }

    void ReturnToScene()
    {
        SceneManager.LoadScene(sceneToReturn);
    }
}
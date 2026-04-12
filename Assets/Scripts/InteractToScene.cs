using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class InteractToScene : MonoBehaviour
{
    [SerializeField] string sceneToLoad;

    [Header("Player 1 - tecla E")]
    [SerializeField] GameObject interactTextPlayer1;

    [Header("Player 2 - tecla P")]
    [SerializeField] GameObject interactTextPlayer2;

    private bool player1Cerca = false;
    private bool player2Cerca = false;

    void Start()
    {
        if (interactTextPlayer1 != null)
            interactTextPlayer1.SetActive(false);
        if (interactTextPlayer2 != null)
            interactTextPlayer2.SetActive(false);
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        if (player1Cerca && Keyboard.current.eKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene(sceneToLoad);
        }

        if (player2Cerca && Keyboard.current.pKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene(sceneToLoad);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (other.GetComponent<MovimientoP1>() != null)
            {
                player1Cerca = true;
                if (interactTextPlayer1 != null)
                    interactTextPlayer1.SetActive(true);
            }
            else if (other.GetComponent<MovimientoP2>() != null)
            {
                player2Cerca = true;
                if (interactTextPlayer2 != null)
                    interactTextPlayer2.SetActive(true);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (other.GetComponent<MovimientoP1>() != null)
            {
                player1Cerca = false;
                if (interactTextPlayer1 != null)
                    interactTextPlayer1.SetActive(false);
            }
            else if (other.GetComponent<MovimientoP2>() != null)
            {
                player2Cerca = false;
                if (interactTextPlayer2 != null)
                    interactTextPlayer2.SetActive(false);
            }
        }
    }
}
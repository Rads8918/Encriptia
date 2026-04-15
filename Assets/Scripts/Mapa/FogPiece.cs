using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class FogPiece : MonoBehaviour
{
    public string sceneName; // nombre de la escena que revela esta pieza

    void Start()
    {
        // Verifica si esta escena ya fue visitada
        if (PlayerPrefs.GetInt(sceneName, 0) == 1)
        {
            gameObject.SetActive(false); // ya fue visitada, quita la niebla
        }
    }

    public void Reveal()
    {
        PlayerPrefs.SetInt(sceneName, 1); // guarda que fue visitada
        PlayerPrefs.Save();
        StartCoroutine(FadeOut());
    }

    IEnumerator FadeOut()
    {
        Image image = GetComponent<Image>();
        float duration = 1f;
        float elapsed = 0f;
        Color c = image.color;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            c.a = Mathf.Lerp(1f, 0f, elapsed / duration);
            image.color = c;
            yield return null;
        }

        gameObject.SetActive(false);
    }
}
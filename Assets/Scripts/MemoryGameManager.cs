using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

/// <summary>Gestor del minijuego de memoria / cartas (no confundir con CoopSplitTetris.GameManager).</summary>
public class MemoryGameManager : MonoBehaviour
{
    [Header("Tiempo")]
    public float timeLimit = 60f;
    public Image timeBar;

    [Header("UI")]
    public Text scoreText;
    public Text livesText;
    public Text resultText;
    public Button restartButton;

    [Header("Configuración")]
    public int totalPairs = 4;
    public int lives = 3;

    private float currentTime;
    private int score = 0;
    private int pairsFound = 0;

    private Card firstCard;
    private Card secondCard;

    public bool isChecking = false;

    void Start()
    {
        currentTime = timeLimit;
        UpdateUI();
        restartButton.gameObject.SetActive(false);

        ShuffleCards(); // Llama al método ShuffleCards
    }

    void Update()
    {
        if (currentTime > 0)
        {
            currentTime -= Time.deltaTime;
            timeBar.fillAmount = currentTime / timeLimit;

            if (currentTime <= 0)
                GameOver(false);
        }
    }

    public void CardSelected(Card card)
    {
        if (firstCard == null)
        {
            firstCard = card;
        }
        else
        {
            secondCard = card;
            StartCoroutine(CheckMatch());
        }
    }

    IEnumerator CheckMatch()
    {
        isChecking = true;
        yield return new WaitForSeconds(1f);

        if (firstCard.cardID == secondCard.cardID)
        {
            firstCard.SetMatched();
            secondCard.SetMatched();

            pairsFound++;
            score += 100;
            AudioManager.instance.PlayMatch();

            if (pairsFound >= totalPairs)
                GameOver(true);
        }
        else
        {
            score -= 20;
            lives--;
            AudioManager.instance.PlayFail();

            StartCoroutine(firstCard.FlipBack());
            StartCoroutine(secondCard.FlipBack());

            if (lives <= 0)
                GameOver(false);
        }

        UpdateUI();
        firstCard = null;
        secondCard = null;
        isChecking = false;
    }

    void UpdateUI()
    {
        scoreText.text = "Score: " + score;
        livesText.text = "Vidas: " + lives;
    }

    void GameOver(bool win)
    {
        Time.timeScale = 0;
        resultText.text = win ? "¡GANASTE!" : "PERDISTE";
        restartButton.gameObject.SetActive(true);

        if (win)
        {
            int best = PlayerPrefs.GetInt("BestScore", 0);
            if (score > best)
                PlayerPrefs.SetInt("BestScore", score);
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1;
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }

    void ShuffleCards()
    {
        Card[] cards = FindObjectsOfType<Card>();
        List<Vector3> positions = new List<Vector3>();

        foreach (Card c in cards)
            positions.Add(c.transform.position);

        for (int i = 0; i < cards.Length; i++)
        {
            int randomIndex = Random.Range(0, positions.Count);
            cards[i].transform.position = positions[randomIndex];
            positions.RemoveAt(randomIndex);
        }
    }
}

using UnityEngine;
using System.Collections;

public class Card : MonoBehaviour
{
    public int cardID;
    public Sprite frontSprite;
    public Sprite backSprite;

    private SpriteRenderer spriteRenderer;
    private bool isFlipped = false;
    private bool isMatched = false;
    private MemoryGameManager gameManager;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = backSprite;
        gameManager = FindObjectOfType<MemoryGameManager>();
    }

    void OnMouseDown()
    {
        if (!isFlipped && !isMatched && !gameManager.isChecking)
        {
            StartCoroutine(FlipAnimation());
            gameManager.CardSelected(this);
        }
    }

    public IEnumerator FlipAnimation()
    {
        isFlipped = true;

        for (float i = 0; i <= 90; i += 10)
        {
            transform.rotation = Quaternion.Euler(0, i, 0);
            yield return null;
        }

        spriteRenderer.sprite = frontSprite;

        for (float i = 90; i <= 180; i += 10)
        {
            transform.rotation = Quaternion.Euler(0, i, 0);
            yield return null;
        }

        transform.rotation = Quaternion.identity;
    }

    public IEnumerator FlipBack()
    {
        isFlipped = false;
        yield return FlipAnimation();
        spriteRenderer.sprite = backSprite;
    }

    public void SetMatched()
    {
        isMatched = true;
    }
}
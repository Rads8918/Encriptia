using UnityEngine;
using UnityEngine.InputSystem;

public class MovimientoP1 : MonoBehaviour
{
    public float speed = 5f;
    private Rigidbody2D rb;
    private Vector2 movement;
    private Animator anim;
    private SpriteRenderer sr;

    public Key upKey;
    public Key downKey;
    public Key leftKey;
    public Key rightKey;

    [Header("Configuración de sprites")]
    public bool invertirIzquierdaDerecha = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        movement = Vector2.zero;

        if (Keyboard.current != null)
        {
            if (Keyboard.current[upKey].isPressed)
                movement.y = 1;
            if (Keyboard.current[downKey].isPressed)
                movement.y = -1;
            if (Keyboard.current[rightKey].isPressed)
                movement.x = 1;
            if (Keyboard.current[leftKey].isPressed)
                movement.x = -1;
        }

        anim.SetFloat("MoveX", movement.x);
        anim.SetFloat("MoveY", movement.y);
        anim.SetBool("Moving", movement != Vector2.zero);

        if (movement.x < 0)
            sr.flipX = invertirIzquierdaDerecha ? false : true;
        else if (movement.x > 0)
            sr.flipX = invertirIzquierdaDerecha ? true : false;
    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position + movement.normalized * speed * Time.fixedDeltaTime);
    }
}
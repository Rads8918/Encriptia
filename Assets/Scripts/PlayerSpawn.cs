using UnityEngine;

public class PlayerSpawn : MonoBehaviour
{
    public static Vector2 nextPosition;

    void Start()
    {
        if (nextPosition != Vector2.zero)
            transform.position = nextPosition;
    }
}

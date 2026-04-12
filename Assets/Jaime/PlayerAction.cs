using UnityEngine;

public class PlayerAction : MonoBehaviour
{
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            EjecutarAccion();
        }
    }

    void EjecutarAccion()
    {
        Debug.Log("Se presionó la tecla E");
        // Aquí va la acción
    }
}

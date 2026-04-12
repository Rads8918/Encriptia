using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Script de ejemplo mostrando cómo integrar la intro con el resto del juego
/// </summary>
public class GameFlowExample : MonoBehaviour
{
    /*
     * FLUJO COMPLETO DEL JUEGO:
     * 
     * 1. IntroScene (se carga automáticamente al iniciar)
     *    - Muestra secuencia de imágenes
     *    - Al terminar, carga MainMenu
     * 
     * 2. MainMenu
     *    - Botón "Jugar" carga Level1
     *    - Botón "Salir" cierra el juego
     * 
     * 3. Level1
     *    - Jugador llega a trigger
     *    - Trigger carga FallingScene
     * 
     * 4. FallingScene
     *    - Animación de caída (3 segundos)
     *    - Carga Level2 automáticamente
     * 
     * 5. Level2, Level3, etc.
     *    - Más triggers, más transiciones
     */

    // Ejemplo de código para un botón de "Jugar" en el MainMenu
    public void OnPlayButtonClicked()
    {
        if (SceneTransitionManager.Instance != null)
        {
            SceneTransitionManager.Instance.TransitionToScene("Level1");
        }
        else
        {
            SceneManager.LoadScene("Level1");
        }
    }

    // Ejemplo de código para un botón de "Ver Intro de Nuevo"
    public void OnReplayIntroButtonClicked()
    {
        if (SceneTransitionManager.Instance != null)
        {
            SceneTransitionManager.Instance.TransitionToScene("IntroScene");
        }
        else
        {
            SceneManager.LoadScene("IntroScene");
        }
    }

    // Ejemplo de código para salir del juego
    public void OnQuitButtonClicked()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }
}

/*
 * ESTRUCTURA DE BUILD SETTINGS RECOMENDADA:
 * 
 * 0. IntroScene          ← Primera escena (intro cinematográfica)
 * 1. MainMenu            ← Menú principal
 * 2. Level1              ← Primer nivel
 * 3. FallingScene        ← Escena de transición (caída)
 * 4. Level2              ← Segundo nivel
 * 5. ...                 ← Más niveles
 * 
 * 
 * CONFIGURACIÓN EN CADA ESCENA:
 * 
 * IntroScene:
 *   - IntroSequenceController
 *   - Canvas con DisplayImage
 *   
 * MainMenu:
 *   - SceneTransitionManager (Prefab)
 *   - Botones con GameFlowExample
 *   
 * Level1, Level2, etc:
 *   - SceneTransitionManager (Prefab)
 *   - SceneTrigger donde necesites cambiar de escena
 *   - Tu jugador con tag "Player"
 *   
 * FallingScene:
 *   - SceneTransitionManager (Prefab)
 *   - FallingSceneController
 *   - Sprite del jugador cayendo
 */

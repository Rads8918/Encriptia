# Sistema de Transición de Escenas con Fade y Animación de Caída
## Unity 6.2f6 - Guía de Implementación

Este sistema te permite crear transiciones entre escenas con efectos fade y una escena intermedia de caída animada.

---

## 📁 Scripts Incluidos

1. **SceneTransitionManager.cs** - Maneja las transiciones con fade
2. **SceneTrigger.cs** - Detecta cuando el jugador entra en un trigger
3. **FallingSceneController.cs** - Controla la escena de caída
4. **SimpleSpriteAnimator.cs** - Anima sprites sin usar Animator (opcional)

---

## 🔧 Configuración Paso a Paso

### Paso 1: Configurar el SceneTransitionManager

1. **Crear un GameObject vacío** en tu primera escena:
   - Click derecho en Hierarchy → Create Empty
   - Nómbralo "SceneTransitionManager"

2. **Agregar el script**:
   - Arrastra `SceneTransitionManager.cs` al GameObject

3. **Crear el Canvas para el Fade**:
   - Click derecho en Hierarchy → UI → Canvas
   - En el Canvas, click derecho → UI → Panel
   - Renombra el Panel a "FadePanel"
   - En el Inspector del FadePanel:
     - Color: Negro (RGB: 0,0,0)
     - Alpha: 0 (completamente transparente al inicio)
   - Agregar componente **Canvas Group** al FadePanel

4. **Asignar referencias**:
   - Selecciona SceneTransitionManager
   - Arrastra el FadePanel al campo "Fade Canvas Group"
   - Ajusta "Fade Duration" (recomendado: 1 segundo)

---

### Paso 2: Configurar los Triggers de Cambio de Escena

1. **Crear un trigger** en tu escena:
   - GameObject → 2D Object → Sprite (o usa un GameObject vacío)
   - Nómbralo "SceneTrigger_NombreEscena"

2. **Configurar el Collider**:
   - Add Component → Box Collider 2D
   - Marca la casilla "Is Trigger"
   - Ajusta el tamaño según necesites

3. **Agregar el script**:
   - Arrastra `SceneTrigger.cs` al GameObject
   - En "Scene To Load", escribe el nombre EXACTO de la escena destino
   - En "Player Tag", asegúrate que dice "Player"

4. **Configurar el jugador**:
   - Selecciona tu GameObject del jugador
   - En el Inspector, cambia el Tag a "Player"
   - Asegúrate que tenga un Rigidbody2D y un Collider2D

---

### Paso 3: Crear la Escena de Caída

1. **Crear nueva escena**:
   - File → New Scene
   - Guárdala como "FallingScene" (o el nombre que prefieras)

2. **Crear el fondo**:
   - Puedes usar un sprite de fondo, un color sólido con la cámara, etc.

3. **Crear el sprite del jugador cayendo**:
   - GameObject → 2D Object → Sprite
   - Nómbralo "PlayerFalling"
   - Asigna el sprite de tu personaje
   - Posiciónalo en la parte superior de la pantalla

4. **Crear el Controller de la escena**:
   - GameObject → Create Empty
   - Nómbralo "FallingSceneController"
   - Arrastra `FallingSceneController.cs`

5. **Configurar el audio**:
   - Add Component → Audio Source al FallingSceneController
   - Configura:
     - Play On Awake: NO
     - Loop: NO (el script lo manejará)

6. **Asignar referencias en FallingSceneController**:
   - **Next Scene Name**: Nombre de la escena siguiente (ej: "Level1", "MainGame")
   - **Scenes Duration**: Tiempo que durará esta escena (ej: 3 segundos)
   - **Player Sprite**: Arrastra el GameObject "PlayerFalling"
   - **Fall Speed**: Velocidad de caída (ej: 5)
   - **Rotation Speed**: Velocidad de rotación (ej: 180)
   - **Rotate While Falling**: Marca si quieres rotación
   - **Falling Audio Source**: El Audio Source que agregaste
   - **Falling Sound**: Arrastra tu archivo de audio de caída
   - **Initial Volume**: 0.3 (comienza suave)
   - **Max Volume**: 1.0 (termina fuerte)
   - **Volume Increase Speed**: 0.5 (qué tan rápido sube)

7. **Copiar el SceneTransitionManager**:
   - El SceneTransitionManager necesita estar en TODAS las escenas
   - Copia el Canvas con el FadePanel también
   - O mejor: usa un Prefab

---

### Paso 4: Configurar Build Settings

1. **Agregar escenas al Build**:
   - File → Build Settings
   - Arrastra TODAS tus escenas a "Scenes in Build":
     - Escena inicial
     - FallingScene
     - Escena destino
   - Asegúrate del orden correcto

---

## 🎮 Ejemplo de Flujo

```
Escena 1 (Level0)
    ↓ (Jugador toca trigger)
Fade Out
    ↓
FallingScene (3 segundos)
    - Sprite cae
    - Sonido aumenta
    ↓
Fade Out
    ↓
Escena 2 (Level1)
Fade In
```

---

## 🎨 Opcional: Animación con Frames

Si tienes MÚLTIPLES sprites para la animación de caída:

1. Agrega `SimpleSpriteAnimator.cs` al sprite "PlayerFalling"
2. En el Inspector:
   - **Animation Frames**: Arrastra tus sprites en orden
   - **Frame Rate**: 10-15 frames por segundo
   - **Loop**: Marcado
   - **Play On Start**: Marcado

---

## 🐛 Solución de Problemas

### El fade no funciona
- Verifica que el Canvas Group esté en el FadePanel
- Asegúrate que el alpha del Image empiece en 0
- Revisa que el FadePanel cubra toda la pantalla

### El trigger no funciona
- Verifica que el jugador tenga Tag "Player"
- El Collider2D debe estar marcado como "Is Trigger"
- El jugador necesita un Rigidbody2D

### El audio no suena
- Verifica que el AudioClip esté asignado
- El Audio Source debe estar en el mismo GameObject que FallingSceneController
- Revisa el volumen en el Mixer de Audio de Unity

### La escena no cambia
- Verifica los nombres de las escenas en Build Settings
- Los nombres deben coincidir EXACTAMENTE (case-sensitive)
- Asegúrate que SceneTransitionManager esté en la escena

---

## 💡 Tips Adicionales

1. **Prefab del SceneTransitionManager**: 
   - Crea un Prefab para reutilizarlo en todas las escenas
   - Así no tienes que recrearlo cada vez

2. **Diferentes tipos de transiciones**:
   - Puedes crear triggers diferentes con diferentes escenas destino
   - Solo cambia el valor de "Scene To Load" en cada uno

3. **Efectos adicionales**:
   - Puedes agregar partículas en la escena de caída
   - Añade más sprites de fondo para dar sensación de profundidad
   - Usa el Parallax para un efecto más dinámico

4. **Performance**:
   - Si tienes muchos triggers, desactiva el Gizmo en SceneTrigger
   - Usa Object Pooling si planeas muchos cambios de escena

---

## 📝 Notas Importantes

- El SceneTransitionManager usa **DontDestroyOnLoad**, así que persiste entre escenas
- Los nombres de escenas son **case-sensitive** ("Level1" ≠ "level1")
- Asegúrate de guardar todas las escenas antes de probar
- El trigger solo funciona si el jugador tiene el Tag correcto

---

¡Listo! Ahora tienes un sistema completo de transiciones de escenas con fade y una escena de caída animada. 🎮✨

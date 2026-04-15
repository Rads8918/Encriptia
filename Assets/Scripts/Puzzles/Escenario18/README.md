# Escenario 18 — Escaleras Coop 2 Jugadores

Este documento deja el plan acordado y la implementacion paso a paso para montar `Escenario18` en Unity 2D.

## Scripts creados

En `Assets/Scripts/Puzzles/Escenario18/`:

- `DepthLevel.cs`
- `PlayerDepthController.cs`
- `StairZoneTrigger.cs`
- `CameraZone.cs`
- `CameraCoopController.cs`
- `DoorTrigger.cs` (clase `Escenario18DoorTrigger`)
- `ForegroundDepthObject.cs`
- `BackgroundGroupController2D.cs`
- `StairPathConstraint2D.cs`

## Plan implementado

1. **Profundidad por capas del jugador**
   - `DepthLevel`: `FrontBottom`, `Mid`, `FrontTop`.
   - `PlayerDepthController` cambia escala con Lerp (`0.3s`), `sortingLayerName` y `sortingOrder` por Y.
   - Se agrega `foregroundBoostScale` para reforzar la sensacion de cercania en capas Front.

2. **Triggers de escaleras**
   - `StairZoneTrigger` detecta jugadores por tag `Player`.
   - Llama `SetDepth(...)` en `PlayerDepthController`.
   - Cada zona puede forzar `targetScale` y `sortingLayerName` si se desea.

3. **Camara coop vertical (X fija)**
   - `CameraCoopController` usa `player1` y `player2`.
   - La camara mantiene `X` fija (`fixedX`) y solo interpola `Y`.
   - Sigue al jugador mas atrasado en altura (menor `Y`).
   - Si `onlyMoveUp` esta activo, la camara nunca baja.

4. **Camera zones por presencia de ambos**
   - `CameraZone` tiene trigger y metodo `ContainsPlayer(Transform p)`.
   - `CameraCoopController` avanza a la siguiente zona solo si ambos jugadores estan dentro.

5. **Puerta final de 2 jugadores**
   - `Escenario18DoorTrigger` (archivo `DoorTrigger.cs`) exige ambos jugadores en trigger.
   - Si se cumple:
     - intenta `SceneTransitionManager.Instance.TransitionToScene(nextSceneName)`,
     - si no existe, usa `SceneManager.LoadScene(nextSceneName)`.

6. **Profundidad extra en objetos cercanos**
   - `ForegroundDepthObject` para escaleras/props de frente.
   - Ahora puede auto-detectar todos los `SpriteRenderer` hijos de un `Empty`.
   - Ahora esta configurado en modo seguro: solo cambia `sorting`, no escala la escenografia.
   - Esto evita deformaciones al entrar o salir de `Play`.

7. **Background separado**
   - `BackgroundGroupController2D` controla el fondo por separado.
   - Fuerza `SortingLayer = Background`.
   - Por defecto queda fijo, sin seguir la camara.
   - Asi el fondo deja de mezclarse con el sistema de escaleras.

8. **Movimiento limitado a la ruta de escaleras**
   - `StairPathConstraint2D` fija a cada jugador sobre una polilinea de puntos.
   - Ahora puede tomar un `Empty` raiz (`StairPath`) y leer automaticamente todos sus hijos como puntos.
   - Ahora tambien puede mover al jugador por si mismo con teclado local.
   - Asi puedes dejar el control libre, pero el personaje solo avanza por la ruta marcada.

## Paso a paso de configuracion en la escena

### Paso 1: Camara principal

1. Selecciona `Main Camera`.
2. Configura:
   - Projection: `Orthographic`
   - Size: `5` o `6`
3. Agrega `CameraCoopController`.
4. Asigna:
   - `Player1` y `Player2`
   - `FollowSpeed = 3`
   - `LockX = true`
   - `AllowZoneControlledX = true`
   - `OnlyMoveUp = true`
   - `CameraZ = -10`
5. Deja `FixedX` en el valor inicial de la camara (se toma automaticamente al iniciar).
6. Con esto, la camara no sigue libremente en X, pero cada `Zona` puede recentrarla lo necesario para encuadrar mejor cada escalera.

### Paso 2: Jugadores

1. Ambos objetos jugador con:
   - Tag `Player`
   - `Rigidbody2D`
   - `BoxCollider2D` (solido)
   - `BoxCollider2D` trigger opcional para detecciones de zona
   - `SpriteRenderer`
2. Agrega `PlayerDepthController` a cada jugador.
3. Configuracion recomendada:
   - `UseInitialScaleAsFrontBase = true`
   - Para `Player`, deja el `Transform.localScale = (4, 4, 4)`
   - Para `Player2`, deja el `Transform.localScale = (0.67, 0.67, 0.67)`
   - `FrontBottomScale = 1.0`
   - `MidScale = 0.65`
   - `FrontTopScale = 1.0`
   - `ForegroundBoostScale = 0`
   - `FrontSortingLayerName = Front`
   - `MidSortingLayerName = Mid`
4. Con esa configuracion, ambos conservaran su tamano base propio en `Front`, y solo reduciran en `Mid`.

### Paso 3: Tramos de escaleras

1. Crea un objeto trigger por cada tramo (`BoxCollider2D` con `isTrigger = true`).
2. Agrega `StairZoneTrigger`.
3. Configura por tramo:
   - Tramo frente abajo: `MyLevel = FrontBottom`, layer `Front`.
   - Tramo medio: `MyLevel = Mid`, layer `Mid`.
   - Tramo frente arriba: `MyLevel = FrontTop`, layer `Front`.
4. Si quieres forzar escala especifica por tramo, usa `TargetScale`; si no, dejalo en `0`.

### Paso 4: Zonas de camara

1. Crea varios objetos vacios (`Zone_00`, `Zone_01`, `Zone_02`, etc.).
2. En cada uno:
   - agrega `BoxCollider2D` trigger,
   - agrega `CameraZone`.
3. Deja `UseZoneTransformAsCameraTarget = true` para que use la posicion de la propia zona.
4. Si necesitas afinar el encuadre, ajusta `TargetXOffset` y `TargetYOffset` por zona.
5. Opcional: crea un hijo `CameraTarget` y asignalo a `CameraTargetPoint` para fijar un encuadre exacto.
6. En `CameraCoopController`, rellena `CameraZones` en orden de avance.
7. Si una escalera sigue viendose cortada, corrige la `X` de la zona correspondiente.
8. En tu escena actual:
   - `Zona1` puede quedarse cerca de `x = 0`
   - `Zona2` conviene acercarla hacia `SegundaEscalera` (`x ≈ -19.45`)
   - `Zona3` conviene acercarla hacia `TercerEscalera` (`x ≈ 0.18`)

### Paso 5: Objetos de primer plano (escaleras/props)

1. Usa tus `Empty` de grupo, por ejemplo:
   - `Escalera_01_Grupo`
   - `Escalera_02_Grupo`
   - `Escalera_03_Grupo`
2. En cada `Empty` agrega **un solo** `ForegroundDepthObject`.
3. Deja activado `Auto Collect Child Renderers`.
4. El script recogerá automaticamente todos los `SpriteRenderer` hijos del grupo, asi no tienes que arrastrarlos uno por uno.
5. Ajusta:
   - `DepthLevel = FrontBottom` o `FrontTop` para que aplique boost.
   - `ScaleApplicationMode = None`.
   - `BaseScale = 1`.
   - `ForegroundBoostScale = 0`.
   - `RequireGroupedChildren = true`.
   - `FrontSortingLayerName = Front`, `MidSortingLayerName = Mid`.
   - `ExcludedSortingLayerNames` debe incluir `Background`.
   - Si el fondo esta dentro del mismo grupo, agregalo tambien en `IgnoredRoots`.
6. Si agregas o quitas sprites dentro del grupo, usa el menu contextual del componente: `Refresh Renderers`.
7. Si el componente ya estaba agregado antes de estos cambios y parece que no responde:
   - abre el menu del componente,
   - usa `Apply Recommended Defaults`,
   - luego usa `Restore Original Scales`,
   - y finalmente usa `Refresh Renderers`.

### Recomendacion visual importante

Si el escenario se ve raro o “estirado”:

1. No escales el `Empty` padre manualmente para simular profundidad.
2. Usa `ForegroundDepthObject` con `ScaleApplicationMode = None`.
3. Deja `ForegroundBoostScale = 0` en decoracion por ahora.
4. En jugadores, usa un `ForegroundBoostScale` pequeno (`0.03` a `0.05`) solo si de verdad lo necesitas.
5. Si no ves cambios correctos, ejecuta `Apply Recommended Defaults` y luego `Restore Original Scales`.
6. La opcion mas segura para seguir avanzando es: decoracion solo con `sorting layer/order`, sin escala extra.
7. Si un grupo quedo con valores viejos guardados, la forma mas limpia es quitar y volver a agregar `ForegroundDepthObject` una sola vez en ese `Empty`.

### Paso 5B: Background

1. En `PrimerBackground`, agrega `BackgroundGroupController2D`.
2. Asigna:
   - `TargetCamera = Main Camera`
   - `BackgroundSortingLayerName = Background`
   - Si quieres respetar tus ordenes actuales: `OverrideSortingOrder = false`
   - Si quieres ordenar los 612 renderers de una sola vez: `OverrideSortingOrder = true`
   - `SortingOrderMode = SequentialByHierarchy` o `SortByY`
   - `BackgroundSortingOrder = -1000`
   - `SortingOrderStep = 1`
   - `FollowCameraY = false`
   - `KeepX = true`
3. Usa `Refresh Renderers`.
4. Usa `Apply Background Sorting`.
5. Deja el `Order in Layer` de los sprites del fondo ajustado manualmente como a ti te funcione visualmente.
6. Quita `ForegroundDepthObject` de cualquier objeto de fondo si se lo agregaste manualmente.
7. `ForegroundDepthObject` ahora ignora automaticamente objetos dentro de jerarquias cuyo nombre contiene `Background` o `Fondo`.

### Orden masivo del background

Si tienes cientos de renderers y no quieres tocarlos uno por uno:

1. Pon `BackgroundGroupController2D` en el `Empty` padre del fondo.
2. Activa `OverrideSortingOrder = true`.
3. Prueba primero `SortingOrderMode = SequentialByHierarchy`.
4. Si no queda bien, prueba `SortingOrderMode = SortByY`.
5. Usa `Refresh Renderers`.
6. Usa `Apply Background Sorting`.

Esto te ordena todos los `SpriteRenderer` hijos del background de una sola vez.

### Paso 5C: Limitar movimiento a las escaleras

1. Crea un objeto vacio llamado por ejemplo `StairPath`.
2. Agrega hijos `P0`, `P1`, `P2`, `P3`... siguiendo la linea central del camino que SI quieres permitir.
3. En `Player` agrega `StairPathConstraint2D`.
4. En `Player2` agrega `StairPathConstraint2D`.
5. Arrastra el `Empty` `StairPath` al campo `PathRoot` de ambos componentes.
6. Deja activado `Auto Collect Points From Root`.
7. El script leerá automaticamente todos los hijos de `StairPath` en orden de jerarquia.
8. Si cambias o agregas puntos, usa `Refresh Path Points`.
9. Deja `Use Built-in Keyboard Movement = true`.
10. Deja `Auto Configure Keys By Object Name = true`.
11. Con eso:
   - `Player` usa `WASD`
   - `Player2` usa flechas
12. Deja `SnapStrength = 1` para que queden completamente pegados al camino.
13. Resultado:
   - podran seguir avanzando,
   - no se iran por cualquier parte del escenario,
   - no necesitas cerrar todo con `BoxCollider2D`,
   - y no dependes de tener `MovimientoP1` / `MovimientoP2` puestos en la escena.

### Paso 6: Puerta final

1. En la puerta crea un `BoxCollider2D` trigger.
2. Agrega componente `Escenario18DoorTrigger` (sale con ese nombre en Add Component).
3. Configura:
   - `NextSceneName`
   - `RequiredPlayers = 2`
   - `UseSceneTransitionManager = true`

### Paso 7: Input de 2 jugadores (nuevo Input System)

1. Configura el juego como **local en el mismo teclado**.
2. Cada jugador con su `PlayerInput` (o tu script actual de movimiento) y acciones separadas:
   - **P1**: `W`, `A`, `S`, `D`
   - **P2**: flechas `Up`, `Left`, `Down`, `Right`
3. Si usas `PlayerInput`, evita que ambos consuman la misma `Action Map` sin separar bindings por jugador.
4. Verifica que ambos personajes se mueven al mismo tiempo en teclado compartido.

## Checklist de pruebas

1. Al entrar a cada tramo, la escala cambia con transicion suave (~0.3s).
2. El jugador en `Mid` se ve mas pequeno; en `Front` vuelve a verse grande.
3. La camara no deriva en X.
4. La camara solo sube en Y mientras avanza el equipo.
5. La camara solo avanza de zona cuando ambos jugadores estan dentro de la siguiente.
6. La puerta no activa con un jugador; activa con dos.
7. Si hay `SceneTransitionManager`, se usa fade; si no, carga directa.

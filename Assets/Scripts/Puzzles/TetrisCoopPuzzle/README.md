# Tetris cooperativo en Unity — Guía paso a paso (detallada)

Esta guía está pensada para **seguirla en orden**, de arriba abajo. Si te saltas pasos, es fácil que algo no se vea o falte una referencia.

---

## Cómo usar esta guía

1. Abre tu **escena** donde quieres el Tetris (o crea una nueva: *File → New Scene → Basic 2D* y guárdala).
2. Ve **bloque por bloque**. No pases al siguiente bloque hasta haber hecho el anterior.
3. Al final hay un **modo mínimo** (solo juego) y un **modo completo** (con efectos). Si te atascas, prueba primero el mínimo.

**Dónde están los scripts**

- Juego base: carpeta `Assets/Scripts/CoopSplitTetris/`
- Efectos y UI avanzada: `Assets/Scripts/Puzzles/TetrisCoopPuzzle/Effects/`

---

# BLOQUE 0 — Preparar el proyecto (una sola vez)

## 0.1 Capas (Layers) para el split-screen

Las cámaras solo deben ver **un tablero cada una**. Para eso usamos capas.

1. Menú **Edit → Project Settings…**
2. Pestaña **Tags and Layers**.
3. En **Layers**, busca un hueco vacío (por ejemplo **Layer 8**).
4. Escribe el nombre: **`BoardP1`**
5. En el siguiente hueco: **`BoardP2`**

> Más adelante pondrás **todo** el contenido del jugador 1 en la capa `BoardP1` y el del jugador 2 en `BoardP2`.

## 0.2 Crear el asset de piezas (Tetromino Data)

1. En la ventana **Project**, clic derecho en una carpeta (ej. `Assets/Data`).
2. **Create → Coop Tetris → Tetromino Data**.
3. Nómbralo, por ejemplo: `TetrominoData`.
4. Haz clic en el asset y mira el **Inspector**:
   - Verás 7 piezas. En cada una puedes asignar un **Tile** (paso 0.3).
   - Si el asset acaba de crearse, los datos de rotación ya se rellenan solos al crearlo; si no, en el Inspector puedes usar el menú contextual del script o revisar los arrays.

## 0.3 Crear Tiles (sprites en el tablero)

Necesitas al menos:

- **Un Tile** para las celdas de las piezas** (puede ser el mismo para todas en `TetrominoData`).
- **Un Tile** distinto (o el mismo) para el **borde** del tablero en el componente `Board`.

**Forma típica en Unity 6:**

1. Importa o elige un **sprite** cuadrado en el Project.
2. Clic derecho en el sprite → **Create → 2D → Tiles → Tile** (o abre la **Tile Palette** y crea tile desde ahí).
3. Repite si quieres otro tile para el marco.

## 0.4 TextMeshPro (si Unity te lo pide)

La primera vez que uses texto UI:

1. Menú **Window → TextMeshPro → Import TMP Essential Resources** (si sale el aviso, acepta).

## 0.5 Input System

El proyecto ya suele tener el paquete. Comprueba:

1. **Edit → Project Settings → Player → Other Settings**
2. **Active Input Handling**: debe permitir **Input System** (o Both).

## 0.6 Escena de victoria (para cuando ganes)

1. **File → Build Settings…**
2. Arrastra tu escena de menú/hub (o la que sea) a la lista.
3. **Anota el nombre del archivo de escena** (ej. `Menu.unity` → el nombre lógico suele ser `Menu`). Lo pondrás en `EndScreenManager` más adelante.

---

# BLOQUE 1 — Entender qué es cada cosa (sin crear nada aún)

No son “objetos vacíos con nombre”. Cada uno tiene **componentes** concretos:

| Nombre en la jerarquía | Qué es en la realidad |
|------------------------|------------------------|
| **Grid** (padre) | GameObject con componente **Grid** (Unity). Define el tamaño de celda (1,1,0). |
| **Board** (hijo) | GameObject con **Tilemap** + **Tilemap Renderer** + script **`Board`**. Aquí se pegan las piezas ya fijadas y el borde. |
| **Active** (hijo) | GameObject con **Tilemap** + **Tilemap Renderer** + script **`Piece`**. Solo la pieza que cae. |
| **Ghost** (hijo) | GameObject con **Tilemap** + **Tilemap Renderer** + script **`Ghost`**. La sombra. |
| **NextMap** (hijo, opcional) | Otro **Tilemap** solo para dibujar la “siguiente pieza” en un rinconcito. |
| **PieceSpawner** | GameObject **sin Tilemap**, solo con script **`PieceSpawner`**. Decide qué pieza sale y cuándo. |

**Importante:** Board, Active, Ghost y Next deben ser **hijos del mismo Grid** para compartir la misma cuadrícula.

---

# BLOQUE 2 — Crear el tablero del JUGADOR 1 (clic a clic)

## 2.1 Crear el padre del jugador 1

1. Jerarquía: clic derecho → **Create Empty**.
2. Nómbralo: **`BoardRootP1`**.
3. Con **BoardRootP1** seleccionado, arriba a la derecha donde pone **Layer**, elige **`BoardP1`** (la capa que creaste).

> Si no cambias la capa, la cámara con mask `BoardP1` no verá nada.

## 2.2 Crear el Grid y el primer Tilemap (Unity puede hacerlo por ti)

1. Clic derecho sobre **`BoardRootP1`** → **2D Object → Tilemap → Rectangular**.
2. Unity crea un hijo llamado **Grid** (con componente *Grid*) y debajo un **Tilemap** llamado típicamente **Tilemap**.

Renombra para no perderte:

- El hijo **Grid** déjalo como **Grid** (o renómbralo a `Grid` si hace falta).
- El nieto **Tilemap** renómbralo a **`Board`**.

## 2.3 Ajustar el Grid

1. Selecciona el objeto que tiene el componente **Grid** (hijo de `BoardRootP1`).
2. En el Inspector, **Cell Size** → X `1`, Y `1`, Z `0`.

## 2.4 Poner el script Board en el Tilemap “Board”

1. Selecciona el objeto **`Board`** (el que tiene **Tilemap**).
2. **Add Component** → busca **`Board`** (namespace CoopSplitTetris).
3. En el Inspector del **Board**:
   - **Tilemap**: arrastra **el mismo objeto** (o déjalo si Unity ya lo enlazó; a veces hay que arrastrar el transform del Tilemap).
   - **Border Tile**: arrastra tu tile del **marco**.
   - **Owner**: elige **Player 1**.

## 2.5 Crear el Tilemap “Active” (pieza actual)

1. Clic derecho sobre el objeto **Grid** → **2D Object → Tilemap → Rectangular** (o duplica el Tilemap Board y borra el script Board del duplicado).
2. Renombra el nuevo a **`Active`**.
3. **Add Component** → **`Piece`**.
4. En **Piece**:
   - **Active Tilemap**: arrastra el **Tilemap** del objeto **Active** (o el propio objeto).
   - **Board**: arrastra el objeto que tiene el componente **Board**.
   - **Ghost**: lo rellenarás en el paso 2.6.
   - **Tetromino Data**: arrastra el asset `TetrominoData`.
   - **Piece Spawner**: lo rellenarás en el paso 2.7.
   - **Spawn Position**: deja por defecto `(3, 16)` y cámbialo solo si la pieza sale fuera.

## 2.6 Crear el Tilemap “Ghost”

1. Otra vez: clic derecho en **Grid** → **2D Object → Tilemap → Rectangular**.
2. Renombra a **`Ghost`**.
3. **Add Component** → **`Ghost`**.
4. En **Ghost**:
   - **Ghost Tilemap**: el Tilemap de **Ghost**.
   - **Board**: el mismo **Board** del paso 2.4.
5. En el **Tilemap Renderer** de **Ghost**, sube **Order in Layer** (ej. `2`) para que se dibuje **encima** del Board (el Board suele quedar en `0` o `1`; Active puede ir por encima del Board, ej. `1`, Ghost por encima de Active, ej. `2` — prueba hasta que se vea bien).

## 2.7 Volver al Piece y enlazar Ghost

1. Selecciona **Active** (donde está **Piece**).
2. Arrastra **Ghost** al campo **Ghost** del **Piece**.

## 2.8 (Opcional) Tilemap “NextMap” para la siguiente pieza

1. Clic derecho en **Grid** → **2D Object → Tilemap → Rectangular** → renombra **`NextMap`**.
2. Coloca ese Tilemap en un lugar pequeño del mundo (mueve el **Transform** del hijo o del Grid entero; lo habitual es un segundo **Grid** pequeño aparte — si te complica, **omite NextMap** y deja **Next Tilemap** vacío en el spawner hasta que domines el resto).

> **Versión simple sin segundo grid:** crea otro GameObject raíz `NextPreviewP1` con su propio **Grid** con **Cell Size** pequeño o (1,1,0) y un solo **Tilemap** hijo; asigna ese Tilemap al **Piece Spawner → Next Tilemap**.

## 2.9 Crear el PieceSpawner

1. Clic derecho en **`BoardRootP1`** → **Create Empty** → nombre **`PieceSpawner`**.
2. **Add Component** → **`PieceSpawner`**.
3. Rellena:
   - **Data** → asset `TetrominoData`.
   - **Board** → objeto con componente **Board**.
   - **Piece** → objeto **Active** (tiene **Piece**).
   - **Next Tilemap** → tu Tilemap de preview (o déjalo vacío al principio).
   - **Preview Origin** → `(0, 0)` si usas un grid pequeño para el next.

## 2.10 Terminar de enlazar el Piece

1. Selecciona **Active** (**Piece**).
2. Arrastra **`PieceSpawner`** al campo **Piece Spawner**.

---

# BLOQUE 3 — Cámaras: mitad izquierda = P1

## 3.1 Desactivar o apartar la Main Camera por defecto

Si la escena trae **Main Camera**, puedes:

- Desactivarla (checkbox en la jerarquía), **o**
- Usarla solo para una cosa; lo más claro para aprender es **crear dos cámaras nuevas** como abajo.

## 3.2 Cámara del jugador 1

1. Jerarquía: clic derecho → **Camera**. Nombre: **`CameraP1`**.
2. **Inspector → Camera**:
   - **Projection**: Orthographic (2D).
   - **Size**: un valor que encuadre tu tablero (prueba `12` y ajusta).
   - **Position**: centra frente al tablero P1 (ej. X negativo si P1 está a la izquierda en el mundo).
3. Más abajo, **Viewport Rect**:
   - **X** `0`, **Y** `0`, **W** `0.5`, **H** `1`
4. **Culling Mask**: desmarca **Everything**; marca **solo `BoardP1`** (y más adelante **UI** si tu Canvas usa capa *UI*).

> Si el HUD está en capa **UI**, esta cámara también debe incluir **UI** en la mask, o el Canvas debe ser **Screen Space - Overlay** (entonces no depende de la cámara). Lo más fácil para empezar: **Canvas Overlay** para todo el HUD.

## 3.3 Cámara del jugador 2 (la haremos en el bloque 5)

Por ahora puedes dejar solo P1 para probar, pero el juego cooperativo necesita la segunda.

---

# BLOQUE 4 — JUGADOR 2 (copiar y cambiar 3 cosas)

1. En la **Jerarquía**, clic derecho en **`BoardRootP1`** → **Duplicate**.
2. Renombra la copia a **`BoardRootP2`**.
3. Selecciona **`BoardRootP2`**:
   - **Layer** → **`BoardP2`** (muy importante).
4. Mueve el **Transform** de `BoardRootP2` hacia la **derecha** en el eje X (ej. +15 o +20) para que no se solape con P1 en el mundo.
5. Abre el hijo **Board** dentro de P2:
   - Componente **Board** → **Owner** → **Player 2**.
6. **PieceSpawner** de P2:
   - Comprueba que **Board** y **Piece** apuntan a los hijos **dentro de P2**, no a los de P1 (si duplicaste bien, ya están bien; si no, arrastra de nuevo).

## 4.1 Segunda cámara

1. Duplica **CameraP1** → renombra **`CameraP2`**.
2. **Viewport Rect**: **X** `0.5`, **Y** `0`, **W** `0.5`, **H** `1`.
3. **Culling Mask**: solo **`BoardP2`**.
4. Mueve la cámara para encuadrar el tablero P2.

---

# BLOQUE 5 — GameManager (obligatorio para puntuación y fin de partida)

1. Jerarquía: **Create Empty** → **`GameManager`**.
2. **Add Component** → **`GameManager`**.
3. Inspector:
   - **Win Target Score** `5000`
   - **Points Per Level** `500`
   - **Max Level** `10`
   - **Time Limit Seconds** `0` (sin límite de tiempo; si pones 300, son 300 s).
4. Los campos **Merge Score Effect**, **End Screen Manager**, **Level Up Effect** puedes dejarlos **vacíos al principio**:
   - Sin **Level Up Effect**, la gravedad sube **al momento** al subir de nivel.
   - Sin **End Screen**, la victoria usará el evento antiguo `OnWin` si lo tienes enganchado (el `UIManager` ya no muestra win/lose por defecto).

> Para una partida “completa” como diseñamos el proyecto, **sí** conviene asignar **End Screen Manager** y el resto cuando puedas.

---

# BLOQUE 6 — Canvas y textos (para ver puntos)

## 6.1 Crear el Canvas

1. Clic derecho en jerarquía → **UI → Canvas**.
2. En **Canvas**:
   - **Render Mode**: **Screen Space - Overlay** (recomendado al aprender).
3. Unity crea también **EventSystem**; déjalo.

## 6.2 Textos TMP que necesitas (mínimo)

Crea (clic derecho en **Canvas** → **UI → Text - TextMeshPro**):

1. **`Text_ScoreShared`** — grande, centro arriba o centro pantalla.
2. **`Text_ScoreP1`** — lado izquierdo de la pantalla (Anchor izquierda).
3. **`Text_ScoreP2`** — lado derecho.
4. **`Text_Level`** — donde quieras (ej. debajo del score).

Pon texto inicial `0` o `Nivel 1` para orientarte.

## 6.3 Barra de progreso (Image)

1. Clic derecho en **Canvas** → **UI → Image**. Nombre: **`Fill_SharedProgress`**.
2. **Image**:
   - **Image Type** → **Filled**.
   - **Fill Method** → **Horizontal**.
   - **Fill Amount** → `0`.

## 6.4 UIManager (texto de nivel y barra animada simple)

1. Crea vacío **`UI_Manager`** bajo el Canvas (o en la raíz).
2. **Add Component** → **`UIManager`**.
3. Arrastra referencias:
   - **Game Manager** → objeto `GameManager`.
   - **Shared Score Text** → `Text_ScoreShared`.
   - **P1 / P2 Score Text** → los de cada lado.
   - **Level Text** → `Text_Level`.
   - **Shared Progress Fill** → `Fill_SharedProgress`.
   - Los campos de banner nivel / level up puedes dejarlos vacíos al principio o asignar un TMP oculto.

> **ScoreAnimator** (efectos) es opcional al inicio: si lo añades más tarde, **UIManager** y **ScoreAnimator** podrían pisarse en los números; cuando uses **ScoreAnimator**, deja que sea él quien anime los TMP del score y simplifica **UIManager** o desactiva la actualización duplicada según tu montaje.

---

# BLOQUE 7 — Efectos (cuando el juego ya “cae piezas”)

Haz esto **solo cuando** ya ves dos tableros, piezas y el **GameManager** suma puntos.

## 7.1 ScoreAnimator

1. GameObject **`ScoreAnimator`** (hijo del Canvas).
2. Componente **ScoreAnimator**:
   - **Game Manager**, los tres TMP de score, **Image** de la barra.
   - **Combo Popup Parent**: un **RectTransform** vacío centrado (donde saldrá “COMBO x2”).
   - **Combo Popup Prefab**: prefab con un solo **TextMeshProUGUI**.
   - **Root Canvas**: el **Canvas**.

## 7.2 MergeScoreEffect

- RectTransforms: posición del texto P1, P2 y centro del score compartido (pueden ser objetos vacíos anclados en la UI).
- Prefab flotante “+0 pts” (TMP).
- **Score Animator** para el “punch” al fusionar.

## 7.3 ComboTracker

- **Game Manager** + **Score Animator**.

## 7.4 LineClearEffect

- Prefabs de flash, partículas, imagen pantalla completa, prefab “TETRIS!”, **Audio Source**, array de **cámaras** para shake.

## 7.5 LevelUpEffect

- **Game Manager** (el mismo asset de escena).
- Array **Boards** con los dos componentes **Board** de P1 y P2.
- Prefabs de anillo y banner; **Overlay Canvas** para posición del anillo.

## 7.6 EndScreenManager

- **Next Scene Name** exacto como en Build Settings.
- Confetti + puntos en mundo o UI.
- Panel de derrota **apagado** al inicio; botón de reintentar.

**Vuelve al GameManager** y arrastra **Merge Score Effect**, **End Screen Manager**, **Level Up Effect** cuando estén creados.

---

# BLOQUE 8 — Probar (orden de comprobación)

1. Pulsa **Play**.
2. ¿Se ve el tablero P1 en la **mitad izquierda**? Si no: capa del `BoardRootP1` y **Culling Mask** de `CameraP1`.
3. ¿Cae una pieza? Si no: revisa **Piece** (Tilemap, Data, Board, Spawner) y que **TetrominoData** tenga **Tiles** asignados.
4. ¿Sube el score al fijar pieza? Si no: **GameManager** en escena y **UIManager** con referencias.
5. Repite para P2 (mitad derecha).

---

# BLOQUE 9 — Controles (recordatorio)

| Jugador | Mover | Bajar paso | Girar | Hard drop |
|---------|--------|------------|-------|-----------|
| **P1** | A / D | S | W | Shift izquierdo |
| **P2** | ← / → | ↓ | ↑ | Ctrl derecho |

---

# BLOQUE 10 — Problemas frecuentes

| Síntoma | Qué mirar |
|---------|-----------|
| Pantalla negra en un lado | Cámara sin **Viewport Rect** correcto o **Culling Mask** sin la capa del tablero. |
| No se ve el tilemap | El objeto no está en **BoardP1** / **BoardP2** o la cámara no incluye esa capa. |
| Pieza no aparece | **TetrominoData** sin **Tile** en las piezas; o **Spawn** fuera del tablero. |
| Todo en el mismo sitio | P2 no movido en X; o dos cámaras con el mismo Rect. |
| NullReference al jugar | Algún campo vacío en **Piece**, **Board**, **PieceSpawner** o **GameManager**. |

---

# Resumen en una frase

**Un jugador = un objeto raíz en su capa + un Grid con tres Tilemaps (Board, Active, Ghost) + scripts + un PieceSpawner; dos cámaras con mitades de pantalla; un GameManager; un Canvas con textos y opcionalmente los efectos en `Effects/`.**

Cuando domines esto, el archivo `Assets/Art/Particles/TetrisCoopPuzzle/SETUP_PARTICULAS.txt` te ayuda a pulir partículas sin tocar código.

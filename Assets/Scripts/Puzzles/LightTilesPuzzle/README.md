# Minijuego de Luces (cooperativo) - Guía completa

Esta guía explica exactamente **qué poner en cada campo** para armar el puzzle en la escena `10puzzlepiso - copia`.

---

## 1) Objetivo del minijuego

Al entrar a la sala:

1. Al entrar a la sala, las baldosas se revelan por `1` segundo:
   - correctas -> **verde**
   - incorrectas -> **rojo**
2. Luego se ocultan (vuelven a su color base) y los jugadores pueden moverse libremente.
3. Entre ambos jugadores deben pisar `4` baldosas (total).
4. Cuando llegan a 4:
   - se bloquea el movimiento de ambos,
   - las baldosas muestran color durante `1` segundo:
     - correctas -> **verde**
     - incorrectas -> **rojo**
5. Si alguno de los jugadores queda parado sobre una baldosa roja al momento de revelar, se reinicia el nivel.
6. Si ninguno queda en roja, el puzzle **continua** y vuelve a empezar el mismo ciclo de 4 pisadas.
7. El nivel **no se completa aqui**: se completa en una zona final aparte cuando ambos jugadores entren al trigger de salida.

---

## 2) Scripts del sistema

- `LightTilesPuzzleManager.cs`: controla el flujo de la ronda.
- `LightTilesPuzzleTile.cs`: va en cada baldosa y reporta si fue pisada.
- `BothPlayersLevelExitTrigger.cs`: trigger para pasar de escena cuando ambos jugadores llegan al final.

---

## 3) Preparación en jerarquía (scene setup)

1. Crea un `Empty` llamado por ejemplo: `PuzzleLucesManager`.
2. Agrega el componente **LightTilesPuzzleManager** en ese `Empty`.
3. Todas las baldosas del puzzle (o su padre contenedor) deben estar cerca de ese manager en la jerarquía.
4. Cada baldosa debe tener:
   - `SpriteRenderer`
   - `BoxCollider2D` con **Is Trigger** activado
   - componente **LightTilesPuzzleTile**
5. Crea otro `Empty` para la salida, por ejemplo `SalidaNivel`, con:
   - `BoxCollider2D` en **Is Trigger**
   - componente **BothPlayersLevelExitTrigger**

---

## 4) Configurar LightTilesPuzzleManager (campo por campo)

### Header: Tiles

- **Tiles**
  - Qué poner: arrastra aquí todas las baldosas que tienen `LightTilesPuzzleTile`.
  - Consejo: si lo dejas vacío, el manager intentará autodescubrirlas en sus hijos.
  - Recomendación: mejor arrastrarlas manualmente para tener control.

- **Allow Retouch Same Tile**
  - `false` (recomendado): pisar la misma baldosa dos veces **no** suma doble.
  - `true`: permite que la misma baldosa cuente más de una vez.
  - Para tu diseño actual, usa `false`.

### Header: Cycle Setup

- **Required Touches**
  - Qué poner: `4`
  - Significa cuántas pisadas totales (jugador 1 + jugador 2) se necesitan para cerrar cada ciclo.

- **Show Preview On Round Start**
  - `true` (recomendado para tu flujo actual): muestra colores al entrar por 2 segundos.
  - `false`: omite esa revelacion inicial.

- **Preview Duration**
  - Qué poner: `1`
  - Tiempo en segundos que se muestran verde/rojo cuando se evalua cada ciclo de 4.

- **Start Round On Enable**
  - `true` (recomendado): el puzzle queda activo solo al habilitar el manager.
  - `false`: tendrás que llamar `BeginRound()` por código o evento.

### Header: Counter UI

- **Remaining Touches Text**
  - Qué poner: un `TextMeshProUGUI` de tu Canvas (por ejemplo en el fondo de la sala).
  - Muestra cuantas baldosas faltan para llegar a 4.

- **Remaining Touches Format**
  - Texto con placeholder `{0}`.
  - Ejemplo recomendado: `Baldosas restantes: {0}`.

### Header: Players

- **Players**
  - Qué poner: arrastra los 2 objetos jugador de la escena.
  - Si lo dejas vacío, buscará por tag `Player`.
  - Recomendación: asignarlos manualmente para evitar errores.

- **Movement Script Name Hints**
  - Qué poner: nombres parciales de scripts de movimiento a desactivar al cerrar ronda.
  - Por defecto: `MovimientoP1`, `MovimientoP2`, `PlayerMovement`.
  - Si tus scripts tienen otros nombres, agrégalos aquí (ejemplo: `PlayerController2D`).

### Header: Failure

- **Reset Scene On Failure**
  - `true` (tu caso): si al evaluar quedan en roja, recarga la escena actual.
  - `false`: no recarga, solo dispara `On Failure`.

### Header: Cycle Success

- **Unlock Delay On Success**
  - Qué poner: `0.75` o `1`
  - Es cuánto tiempo permanecen bloqueados despues de un ciclo correcto antes de recuperar movimiento.

### Header: Events

- **On Preview Started**
  - Evento opcional al comenzar la secuencia de colores.
  - Uso típico: sonido de inicio o efecto visual.

- **On Input Enabled**
  - Evento opcional cuando termina la vista previa y ya pueden pisar.
  - Uso típico: UI de "empieza ahora".

- **On Success**
  - Evento opcional cuando un ciclo de 4 se completa sin jugadores en roja.
  - Uso típico: feedback de acierto (sonido, particulas, UI).

- **On Failure**
  - Evento opcional cuando fallan.
  - Uso típico: sonido de error, pantalla roja, feedback.

---

## 5) Configurar cada LightTilesPuzzleTile (campo por campo)

### Header: Setup

- **Puzzle Manager**
  - Qué poner: referencia al `PuzzleLucesManager`.
  - Si está vacío, intenta buscar manager en padres.
  - Recomendación: asignar manualmente.

- **Is Correct Tile**
  - `true`: baldosa segura (verde en preview).
  - `false`: baldosa trampa (rojo en preview).
  - Tu baldosa de referencia "baldosa correcta" debe quedar en `true`.

- **Tile Renderer** (compatibilidad)
  - Campo opcional para baldosas simples de 1 solo sprite.
  - Si lo usas, asigna el `SpriteRenderer` principal.

- **Tile Renderers**
  - Qué poner: los `SpriteRenderer` que forman visualmente esa baldosa (en tu caso, los 4).
  - Se colorean todos juntos en verde/rojo/base.

- **Auto Collect Child Renderers**
  - `true` (recomendado si tu baldosa tiene hijos con sprites): intenta tomar automáticamente todos los `SpriteRenderer` hijos.
  - `false`: solo usará los renderers que asignes manualmente.

- **Player Tag**
  - Qué poner: `"Player"` si tus dos jugadores usan ese tag.
  - Si usas otro tag, cámbialo para que detecte pisada.

### Header: Colors

- **Correct Color**
  - Color mostrado para baldosas correctas durante preview.
  - Recomendación: verde vivo.

- **Incorrect Color**
  - Color mostrado para baldosas incorrectas durante preview.
  - Recomendación: rojo claro o intenso.

- **Touched Color**
  - Color opcional cuando una baldosa es pisada.
  - Si no quieres color mientras caminan, deja apagado `Show Touched Color`.

- **Show Touched Color**
  - `false` (recomendado para tu flujo): no muestra color al pisar.
  - `true`: usa `Touched Color` como feedback temporal.

---

## 6) Configuración de colliders (para que no se vea "caótico")

Para que el comportamiento sea limpio:

1. `BoxCollider2D` de cada baldosa con **Is Trigger = true**.
2. Evita que se monten entre sí (sin grandes solapes laterales).
3. Ajusta el tamaño del collider ligeramente por dentro del sprite.
4. No pongas dos triggers grandes encima de la misma baldosa.
5. Verifica que ambos jugadores tengan `Rigidbody2D` y `Collider2D`.

Si una sola pisada activa varias baldosas, casi siempre es por superposición de colliders.

---

## 7) Trigger de salida (pasar al siguiente nivel)

Componente: `BothPlayersLevelExitTrigger`

- **Next Scene Name**
  - Nombre exacto de la escena destino en Build Settings.

- **Use Scene Transition Manager**
  - `true`: usa `SceneTransitionManager` si existe (fade).
  - `false`: carga directa.

- **One Shot**
  - `true` recomendado para evitar llamadas duplicadas.

- **Required Players**
  - Deja `2` para cooperativo.

- **Players**
  - Recomendado: asigna manualmente los 2 jugadores de la escena.
  - Asi evitas falsos positivos por colliders extra.

- **Require All Assigned Players**
  - `true` recomendado: exige que entren los jugadores asignados.

- **Player Tag**
  - Debe coincidir con el tag de ambos jugadores (`Player` por defecto).

---

## 8) Checklist rápido de prueba

1. Entra a la sala.
2. Verifica que el contador muestre `Baldosas restantes: 4`.
3. Pisa 4 baldosas:
   - Caso A: al revelarse quedan en roja -> debe reiniciar escena.
   - Caso B: todas correctas -> se desbloquean y el contador vuelve a 4.
4. Comprueba que ambos jugadores se congelan durante la evaluacion de 1 segundo.
5. Llega con ambos jugadores al trigger final y confirma cambio de escena.

---

## 9) Errores frecuentes

- **No cambia color ninguna baldosa**
  - Falta asignar `Tile Renderers` o no hay `SpriteRenderer` detectables en hijos.

- **No detecta pisadas**
  - `BoxCollider2D` sin `Is Trigger`.
  - Tag del jugador no coincide con `Player Tag`.
  - Falta collider o rigidbody en jugador.

- **No se actualiza el contador**
  - `Remaining Touches Text` no asignado.
  - El texto no es TMP (`TextMeshProUGUI`/`TMP_Text`).

- **No reinicia al fallar**
  - `Reset Scene On Failure` en `false`.
  - Ningun jugador queda realmente encima de una baldosa roja al revelar.

- **No se bloquean jugadores**
  - El manager no tiene los players asignados y tampoco se encuentran por tag.
  - Faltan nombres en `Movement Script Name Hints`.

- **No cambia de nivel al final**
  - `Next Scene Name` mal escrito o escena no agregada en Build Settings.
  - El trigger final no detecta ambos jugadores por tag.

---

## 10) Recomendación para tu escena actual

Para tu caso (`10puzzlepiso - copia`) usa esta base:

- Manager:
  - `Required Touches = 4`
  - `Show Preview On Round Start = true`
  - `Preview Duration = 1`
  - `Start Round On Enable = true`
  - `Reset Scene On Failure = true`
  - `Allow Retouch Same Tile = false`
  - `Remaining Touches Format = Baldosas restantes: {0}`
- Tiles:
  - marca manualmente `Is Correct Tile` en cada una.
  - deja una mezcla clara de correctas/incorrectas para que el puzzle sea legible.
- Trigger final:
  - `Required Players = 2`
  - `Player Tag = Player`
  - `One Shot = true`

Con esto ya queda funcional el minijuego de luces como lo describiste.

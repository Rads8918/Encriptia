# Sistema de Puzzle con Palancas y Puerta
## Guía de Configuración Completa

Este sistema crea un puzzle interactivo donde el jugador debe activar 3 palancas en el orden correcto para abrir una puerta sellada.

---

## 📋 Características del Sistema

✅ **3 Palancas interactivas** con orden específico (1° y 3° abajo, 2° arriba)  
✅ **Iconos de interacción** que aparecen cuando puedes usar una palanca  
✅ **Timer de 10 segundos** desde la primera palanca activada  
✅ **Reset automático** si el orden es incorrecto o se acaba el tiempo  
✅ **Animación de puerta** que se abre en dos mitades (arriba y abajo)  
✅ **Sonidos** para palancas, puerta desbloqueando y abriendo  
✅ **Transición automática** a la siguiente escena (opcional)  
✅ **Bloqueo de interacción** durante el puzzle activo  

---

## 🎮 Flujo del Puzzle

```
Jugador se acerca a Palanca 1
    ↓
Aparece icono "E" para interactuar
    ↓
Jugador presiona E → Palanca 1 baja (SONIDO)
    ↓
TIMER INICIA (10 segundos)
    ↓
Jugador activa Palanca 3 → Baja (SONIDO)
    ↓
Jugador activa Palanca 2 → Baja (SONIDO)
    ↓
¿Orden correcto? (1° → 3° → 2°)
    ├─ SÍ → Puerta se desbloquea (SONIDO)
    │         ↓
    │      Puerta se abre lentamente (SONIDO)
    │         ↓
    │      Transición a siguiente escena
    │
    └─ NO → Palancas se resetean (SONIDO)
              Timer se reinicia
              Intenta de nuevo
```

---

## 🔧 Configuración Paso a Paso

### Paso 1: Preparar los Sprites

Necesitarás los siguientes sprites:

1. **Palanca Arriba** (estado inicial)
2. **Palanca Abajo** (estado activado)
3. **Icono de Interacción** (ej: letra "E", mano, etc.)
4. **Puerta Mitad Superior**
5. **Puerta Mitad Inferior**

**Importar en Unity:**
- Arrastra todos los sprites a tu proyecto
- Selecciona cada uno:
  - Texture Type: **Sprite (2D and UI)**
  - Pixels Per Unit: 100 (ajusta según tu juego)
  - Filter Mode: Point (no filter) para pixel art
  - Compression: None (para mejor calidad)
- Click "Apply"

---

### Paso 2: Crear las Palancas

#### Para CADA palanca (repite 3 veces):

1. **Crear el GameObject de la palanca**:
   - GameObject → 2D Object → Sprite
   - Nómbralo "Lever_0" (luego "Lever_1" y "Lever_2")
   - Asigna el sprite de "Palanca Arriba"

2. **Agregar Collider para interacción**:
   - Add Component → Circle Collider 2D
   - Radius: 1.5 (ajusta según el tamaño de tu palanca)
   - Is Trigger: ✓ Marcado

3. **Agregar el script Lever**:
   - Arrastra `Lever.cs` al GameObject

4. **Crear el icono de interacción**:
   - Click derecho en la palanca → 2D Object → Sprite
   - Nómbralo "InteractionIcon"
   - Asigna tu sprite de icono (ej: "E")
   - Posición: Ajusta para que esté sobre la palanca (ej: Y = 1)
   - Scale: Puede ser pequeño (ej: 0.5, 0.5, 1)

5. **Configurar el script Lever**:
   
   **LEVER SETTINGS:**
   - **Lever Index**: 
     - Lever_0 → 0
     - Lever_1 → 1
     - Lever_2 → 2
   - **Is Down**: ☐ Desmarcado

   **SPRITES:**
   - **Lever Sprite Renderer**: Arrastra el componente Sprite Renderer de la palanca
   - **Lever Up Sprite**: Sprite de palanca arriba
   - **Lever Down Sprite**: Sprite de palanca abajo

   **INTERACTION ICON:**
   - **Interaction Icon**: Arrastra el GameObject "InteractionIcon"
   - **Icon Offset**: 1 (altura sobre la palanca)

   **AUDIO:**
   - Add Component → Audio Source (en la palanca)
   - **Audio Source**: Arrastra el Audio Source
   - **Lever Pull Sound**: Tu sonido de palanca bajando
   - **Lever Reset Sound**: Tu sonido de palanca reseteando

   **INTERACTION SETTINGS:**
   - **Interaction Key**: E (o la tecla que prefieras)
   - **Player Tag**: "Player"
   - **Interaction Range**: 2 (distancia para interactuar)

6. **Repetir para las otras 2 palancas**

---

### Paso 3: Crear la Puerta

1. **Crear la mitad superior**:
   - GameObject → 2D Object → Sprite
   - Nómbralo "DoorTopHalf"
   - Asigna el sprite de la mitad superior de la puerta
   - Posición: Ajusta según tu nivel
   - Sorting Layer: Asegúrate que esté al frente

2. **Crear la mitad inferior**:
   - GameObject → 2D Object → Sprite
   - Nómbralo "DoorBottomHalf"
   - Asigna el sprite de la mitad inferior
   - Posición: Justo debajo de la mitad superior
   - Sorting Layer: Mismo que el superior

**TIP**: Las dos mitades deben verse como una puerta completa cuando están juntas.

---

### Paso 4: Crear el Puzzle Manager

1. **Crear GameObject vacío**:
   - GameObject → Create Empty
   - Nómbralo "LeverPuzzleManager"
   - Posición: (0, 0, 0) o donde prefieras

2. **Agregar el script**:
   - Arrastra `LeverPuzzleManager.cs` al GameObject

3. **Add Component → Audio Source** (para los sonidos de la puerta)

4. **Configurar el script**:

   **PUZZLE CONFIGURATION:**
   - **Correct Sequence**: 
     - Size: 3
     - Element 0: 0 (primera palanca)
     - Element 1: 2 (tercera palanca)
     - Element 2: 1 (segunda palanca)
     - Esto significa: 1° palanca → 3° palanca → 2° palanca
   - **Time Limit**: 10 (segundos)

   **LEVER REFERENCES:**
   - **Levers**: Size = 3
     - Element 0: Arrastra Lever_0
     - Element 1: Arrastra Lever_1
     - Element 2: Arrastra Lever_2

   **DOOR ANIMATION:**
   - **Door Top Half**: Arrastra DoorTopHalf
   - **Door Bottom Half**: Arrastra DoorBottomHalf
   - **Door Open Distance**: 3 (qué tan lejos se mueven las mitades)
   - **Door Open Speed**: 2 (velocidad de apertura, menor = más lento)

   **DOOR AUDIO:**
   - **Door Audio Source**: Arrastra el Audio Source del PuzzleManager
   - **Door Unlock Sound**: Sonido de desbloqueo (corto, metálico)
   - **Door Opening Sound**: Sonido de apertura (puede ser loop)
   - **Door Opened Sound**: Sonido final al terminar (opcional)

   **SCENE TRANSITION:**
   - **Next Scene Name**: "Level2" (o tu siguiente escena)
   - **Auto Transition**: ✓ Marcado (cambia automáticamente)
   - **Transition Delay**: 2 (segundos después de abrir la puerta)

   **DEBUG:**
   - **Show Debug Messages**: ✓ Marcado (para testing)
     - Muestra info en consola y en pantalla
     - Desmarcar en la versión final

---

### Paso 5: Configurar el Jugador

1. **Asegúrate que tu jugador tenga**:
   - Tag: "Player"
   - Rigidbody2D (para detectar colisiones)
   - Collider2D (Circle o Box)

---

### Paso 6: (Opcional) Agregar Trigger en la Puerta

Si quieres que el jugador pueda entrar por la puerta para cambiar de escena:

1. **Crear trigger en la puerta**:
   - GameObject → Create Empty
   - Nómbralo "DoorExitTrigger"
   - Posición: En medio de las dos mitades de la puerta
   - Add Component → Box Collider 2D
     - Is Trigger: ✓ Marcado
     - Size: Ajusta para cubrir el área de entrada

2. **Agregar script**:
   - Arrastra `DoorTrigger.cs`
   - **Player Tag**: "Player"
   - **Require Puzzle Solved**: ✓ Marcado

---

## 🎨 Orden de las Palancas Explicado

El puzzle requiere este orden específico:

```
Palanca 1 (Index 0) → ABAJO
Palanca 2 (Index 1) → ARRIBA (se activa de ÚLTIMA)
Palanca 3 (Index 2) → ABAJO

Secuencia correcta: 1° → 3° → 2°
```

En el array `Correct Sequence`:
- Element 0 = 0 (Palanca 1)
- Element 1 = 2 (Palanca 3)
- Element 2 = 1 (Palanca 2)

---

## 🔊 Sonidos Recomendados

### Para las Palancas:
- **Lever Pull Sound**: "Clunk", "Click metálico", ~0.5 segundos
- **Lever Reset Sound**: "Clic suave", mecánico, ~0.3 segundos

### Para la Puerta:
- **Door Unlock Sound**: "Clank", desbloqueo, ~1 segundo
- **Door Opening Sound**: Chirrido de metal, puede ser loop, ~2-3 segundos
- **Door Opened Sound**: "Thud" final, ~0.5 segundos

**Recursos gratuitos de audio:**
- Freesound.org
- OpenGameArt.org
- Zapsplat.com (cuenta gratuita)

---

## 🐛 Solución de Problemas

### Las palancas no son interactuables
- Verifica que el jugador tenga Tag "Player"
- Asegúrate que el Collider2D de la palanca sea Trigger
- Revisa el Interaction Range (intenta aumentarlo a 3)

### El icono de interacción no aparece
- Verifica que el GameObject "InteractionIcon" esté asignado
- Asegúrate que no esté desactivado en el Hierarchy
- Revisa que el sprite esté visible (alpha no en 0)

### El timer no funciona
- Activa "Show Debug Messages" para ver el timer en pantalla
- Verifica que las palancas estén asignadas en el Puzzle Manager

### La puerta no se abre
- Verifica que DoorTopHalf y DoorBottomHalf estén asignados
- Revisa que Door Open Distance sea mayor a 0
- Activa Debug para ver si el puzzle se resuelve correctamente

### Las palancas no se resetean
- Verifica que los sprites Up y Down estén asignados
- Asegúrate que Lever Reset Sound esté asignado (opcional)

### La secuencia siempre falla
- Revisa el orden en Correct Sequence
- Activa Debug para ver qué secuencia estás ingresando
- Recuerda: Element 0 = primera palanca a activar

---

## 💡 Personalizaciones

### Cambiar el orden del puzzle:

```csharp
// Para que el orden sea 2° → 1° → 3°:
Correct Sequence:
- Element 0: 1
- Element 1: 0
- Element 2: 2
```

### Hacer la puerta más rápida:

```csharp
Door Open Speed: 4 // Más rápido
Door Open Speed: 1 // Más lento (más dramático)
```

### Cambiar el tiempo límite:

```csharp
Time Limit: 15 // Más tiempo
Time Limit: 5  // Modo difícil
```

### Deshabilitar auto-transición:

```csharp
Auto Transition: ☐ Desmarcado
```
Luego el jugador deberá entrar manualmente por la puerta usando DoorTrigger.

### Agregar más palancas:

1. Crea más palancas (Lever_3, Lever_4, etc.)
2. En Puzzle Manager:
   - Levers: Size = 5 (o el número que quieras)
   - Correct Sequence: Size = 5
   - Define el orden correcto

---

## 📐 Layout Sugerido

```
        [Lever_0]    [Lever_1]    [Lever_2]
           1°           2°           3°
           
           
                    ╔═════╗  ← DoorTopHalf
                    ║     ║
                    ║     ║  ← DoorExitTrigger (opcional)
                    ║     ║
                    ╚═════╝  ← DoorBottomHalf
```

**Orden de activación**: Lever_0 (1°) → Lever_2 (3°) → Lever_1 (2°)

---

## 🎯 Checklist Final

Antes de probar, asegúrate de:

- [ ] 3 palancas creadas con scripts Lever
- [ ] Cada palanca tiene Lever Index correcto (0, 1, 2)
- [ ] Iconos de interacción asignados
- [ ] Sprites Up/Down asignados
- [ ] Puzzle Manager creado
- [ ] Correct Sequence configurada correctamente
- [ ] 3 palancas asignadas en Levers array
- [ ] Mitades de puerta creadas y asignadas
- [ ] Audio Sources configurados
- [ ] Sonidos asignados
- [ ] Jugador tiene Tag "Player"
- [ ] Next Scene Name configurado
- [ ] Escena siguiente existe en Build Settings

---

## 🎮 Ejemplo de Secuencia Completa

1. **Jugador se acerca a Lever_0**
   - Icono "E" aparece
   - Presiona E → Palanca baja (SONIDO)
   - Timer inicia: 10 segundos

2. **Jugador va a Lever_2**
   - Presiona E → Palanca baja (SONIDO)
   - Timer sigue corriendo: 7 segundos

3. **Jugador va a Lever_1**
   - Presiona E → Palanca baja (SONIDO)
   - ¡Orden correcto!

4. **Puerta se desbloquea**
   - SONIDO de desbloqueo
   - Mitad superior sube lentamente
   - Mitad inferior baja lentamente
   - SONIDO de apertura (loop)
   - SONIDO final al terminar

5. **2 segundos después**
   - Fade out
   - Carga siguiente escena

---

¡Listo! Ahora tienes un puzzle completo y profesional con palancas y puerta animada. 🎮🔧

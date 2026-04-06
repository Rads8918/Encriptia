# Sistema de Introducción con Secuencia de Imágenes
## Guía de Configuración Completa

Este sistema te permite crear una introducción cinematográfica con múltiples imágenes que se muestran en secuencia antes de que comience tu juego.

---

## 📁 Scripts Disponibles

### 1. **IntroSequenceController.cs** (Básico - Recomendado)
- Secuencia simple de imágenes con fade
- Opción de saltar con tecla o click
- Música de fondo opcional
- Perfecto para la mayoría de casos

### 2. **IntroSequenceControllerAdvanced.cs** (Avanzado)
- Todo lo del básico +
- Botón de "Skip" visible en pantalla
- Indicadores de progreso (puntos)
- Texto que acompaña cada imagen
- Más opciones de personalización

---

## 🎯 Opción 1: Configuración BÁSICA (Recomendada)

### Paso 1: Crear la Escena de Introducción

1. **Crear nueva escena**:
   - File → New Scene
   - Guárdala como "IntroScene"
   - **IMPORTANTE**: Esta debe ser la PRIMERA escena en Build Settings

2. **Configurar la cámara**:
   - Selecciona la Main Camera
   - Background: Negro (o el color que prefieras)
   - Projection: Orthographic (para 2D)

---

### Paso 2: Crear el Canvas y UI

1. **Crear el Canvas**:
   - Click derecho en Hierarchy → UI → Canvas
   - Renómbralo "IntroCanvas"

2. **Configurar el Canvas**:
   - Canvas Scaler → UI Scale Mode: **Scale With Screen Size**
   - Reference Resolution: **1920 x 1080** (ajusta según tu juego)
   - Match: 0.5 (balance entre ancho y alto)

3. **Crear la imagen de display**:
   - Click derecho en IntroCanvas → UI → Image
   - Renómbrala "DisplayImage"
   - Configura:
     - Anchors: Stretch en todo (arriba, abajo, izquierda, derecha = 0)
     - Color: Blanco (255, 255, 255, 255)
     - Raycast Target: **Desmarcado** (para mejor performance)

4. **Agregar Canvas Group a DisplayImage**:
   - Con DisplayImage seleccionado
   - Add Component → Canvas Group
   - Alpha: 0 (empezará invisible)
   - Interactable: Desmarcado
   - Block Raycasts: Desmarcado

---

### Paso 3: Crear el Controller

1. **Crear GameObject vacío**:
   - GameObject → Create Empty
   - Renómbralo "IntroController"

2. **Agregar el script**:
   - Arrastra `IntroSequenceController.cs` al IntroController

3. **Configurar el script**:

   **IMAGE SEQUENCE SETTINGS:**
   - **Intro Images**: 
     - Haz click en el número (ej: "0") y cámbialo al número de imágenes que tienes
     - Arrastra tus imágenes EN ORDEN (la primera imagen será Element 0)
   - **Display Duration**: 3 (segundos que se muestra cada imagen)
   - **Fade Duration**: 1 (duración del fade entre imágenes)

   **SCENE SETTINGS:**
   - **Next Scene Name**: "MainMenu" (o la escena que sigue después de la intro)
   - **Skip With Any Key**: ✓ Marcado (permite saltar con cualquier tecla)
   - **Skip With Click**: ✓ Marcado (permite saltar con click)

   **UI REFERENCES:**
   - **Display Image**: Arrastra el GameObject "DisplayImage" aquí
   - **Canvas Group**: Arrastra el Canvas Group de DisplayImage aquí

   **AUDIO (Opcional):**
   - Si quieres música de fondo:
     - Add Component → Audio Source al IntroController
     - En el script, arrastra el Audio Source a "Audio Source"
     - Arrastra tu música a "Intro Music"
   - **Transition Sound**: Sonido al cambiar de imagen (opcional)

---

### Paso 4: Configurar Build Settings

1. **Agregar escenas**:
   - File → Build Settings
   - **IMPORTANTE**: Las escenas deben estar en este ORDEN:
     ```
     0. IntroScene          ← Primera escena (se carga automáticamente)
     1. MainMenu            ← O tu escena principal
     2. FallingScene        ← Si usas el sistema anterior
     3. Level1              ← Tus niveles
     ...
     ```

2. **Verificar**:
   - La escena IntroScene DEBE estar en la posición 0
   - Así se cargará primero cuando inicies el juego

---

## ⚡ Opción 2: Configuración AVANZADA

Si quieres el botón de Skip visible, indicadores de progreso y texto:

### Pasos Adicionales:

1. **Usar el script avanzado**:
   - Usa `IntroSequenceControllerAdvanced.cs` en lugar del básico

2. **Crear el botón de Skip**:
   - Click derecho en IntroCanvas → UI → Button
   - Renómbralo "SkipButton"
   - Posiciónalo donde quieras (ej: esquina inferior derecha)
   - En el Text hijo del botón, cambia el texto a "Saltar" o "Skip"
   - Add Component → Canvas Group al SkipButton

3. **Crear indicadores de progreso**:
   - Crea un GameObject vacío en el Canvas → "ProgressDotsContainer"
   - Add Component → Horizontal Layout Group
     - Spacing: 10
     - Child Alignment: Middle Center
   - Crea un Prefab de punto:
     - UI → Image
     - Hazlo circular (usa un sprite circular)
     - Tamaño: 10x10 pixels
     - Guárdalo como Prefab

4. **Crear texto (opcional)**:
   - UI → Text - TextMeshPro (o Text si no tienes TMP)
   - Renómbralo "DisplayText"
   - Posiciónalo debajo de la imagen
   - Add Component → Canvas Group

5. **Asignar referencias adicionales**:
   - **Skip Button**: El botón que creaste
   - **Skip Button Canvas Group**: El Canvas Group del botón
   - **Progress Dots Prefab**: El prefab del punto
   - **Progress Dots Container**: El container
   - **Display Text**: El texto TMP
   - **Image Texts**: Array de textos (uno por cada imagen)
   - **Text Canvas Group**: Canvas Group del texto

---

## 🎨 Tips de Diseño

### Preparar tus Imágenes:

1. **Resolución recomendada**:
   - 1920x1080 para pantalla completa
   - O 1920x800 para formato cinematográfico (con barras negras)

2. **Formato**:
   - PNG para imágenes con transparencia
   - JPG para imágenes sin transparencia (menor peso)

3. **Importar en Unity**:
   - Arrastra las imágenes a tu proyecto
   - Selecciona cada imagen:
     - Texture Type: **Sprite (2D and UI)**
     - Max Size: 2048 (o mayor si es necesario)
     - Compression: High Quality
   - Click "Apply"

### Orden de las Imágenes:

```
Imagen 0: Logo de tu estudio
Imagen 1: "Presenta..."
Imagen 2: Título del juego
Imagen 3: "Presiona cualquier tecla"
```

---

## 🎮 Flujo del Juego

```
INICIO DEL JUEGO
    ↓
IntroScene se carga automáticamente
    ↓
Muestra Imagen 1 (3 segundos)
    ↓ Fade
Muestra Imagen 2 (3 segundos)
    ↓ Fade
Muestra Imagen 3 (3 segundos)
    ↓ Fade out
Carga MainMenu (o siguiente escena)
```

---

## ⌨️ Controles

- **Cualquier tecla**: Saltar intro (si está habilitado)
- **Click del mouse**: Saltar intro (si está habilitado)
- **Botón Skip**: Saltar intro (solo en versión avanzada)

---

## 🐛 Solución de Problemas

### La intro no se muestra primero
- **Solución**: Verifica que IntroScene esté en la posición 0 en Build Settings

### Las imágenes no se ven
- **Solución**: 
  - Verifica que el Canvas Group alpha empiece en 0
  - Asegúrate que las imágenes estén en formato Sprite (2D and UI)
  - Revisa que DisplayImage tenga el color en blanco (255,255,255,255)

### El fade no funciona
- **Solución**:
  - Asegúrate que el Canvas Group esté asignado correctamente
  - Verifica que esté en DisplayImage, no en el Canvas principal

### No cambia a la siguiente escena
- **Solución**:
  - Verifica el nombre de la escena en "Next Scene Name"
  - El nombre debe ser EXACTO (case-sensitive)
  - La escena debe estar en Build Settings

### El audio no suena
- **Solución**:
  - Verifica que el AudioClip esté asignado
  - Revisa el volumen del Audio Source
  - Asegúrate que el AudioListener esté en la cámara

---

## 💡 Personalizaciones Adicionales

### Cambiar la velocidad de la intro:

```csharp
Display Duration: 2f    // Más rápido (2 segundos por imagen)
Fade Duration: 0.5f     // Fade más rápido
```

### Desactivar el skip:

```csharp
Skip With Any Key: ☐ Desmarcado
Skip With Click: ☐ Desmarcado
```

### Agregar más imágenes:

- Solo aumenta el tamaño del array "Intro Images"
- Arrastra las nuevas imágenes

### Cambiar el color del fade:

- En DisplayImage, cambia el color a negro para fade a negro
- O transparente para fade a transparente

---

## 📋 Checklist Final

Antes de probar, asegúrate de:

- [ ] IntroScene está en Build Settings posición 0
- [ ] Todas las imágenes están asignadas en orden
- [ ] Display Image tiene Canvas Group
- [ ] Canvas Group alpha está en 0
- [ ] Next Scene Name es correcto
- [ ] La escena siguiente existe en Build Settings
- [ ] Si usas audio, está asignado correctamente

---

## 🎬 Ejemplo de Configuración Típica

**Timing sugerido:**
- 3 imágenes de introducción
- 3 segundos cada una
- 1 segundo de fade
- Total: ~12 segundos de intro

**Escenas:**
```
0. IntroScene
1. MainMenu
2. Level1
```

**Audio:**
- Música ambiental durante toda la intro
- Sonido sutil al cambiar de imagen (opcional)

---

¡Listo! Ahora tienes una introducción profesional para tu juego. 🎮✨

**Recuerda**: La intro solo se mostrará la PRIMERA VEZ que se inicia el juego (porque IntroScene está en posición 0). Si quieres volver a verla durante el desarrollo, simplemente carga manualmente la escena IntroScene.

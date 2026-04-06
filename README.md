# EncriptiaV2

Proyecto Unity del equipo. Este documento resume qué instalar, cómo clonar el repositorio y un flujo de trabajo con Git/GitHub para que cada quien tenga su propia rama y los merges no se vuelvan un caos.

**Repositorio:** reemplaza esta URL cuando exista el repo en GitHub: `https://github.com/Rads8918/Encriptia.git`

---

## Requisitos

| Herramienta | Detalle |
|-------------|---------|
| **Unity Hub** | Para instalar y abrir el editor. |
| **Unity Editor** | Misma versión que el proyecto: **6000.2.6f2** (Unity 6). Otra versión puede cambiar archivos del proyecto sin querer. |
| **Git** | [git-scm.com](https://git-scm.com/downloads) |
| **Cuenta GitHub** | Acceso al repositorio del equipo. |
| **Editor de código** (opcional) | Visual Studio o JetBrains Rider; el proyecto ya incluye los paquetes IDE de Unity. |

### Stack del proyecto (referencia)

- Render pipeline: **URP**
- **Input System**, herramientas **2D** (tilemap, animación, Aseprite, etc.)

La primera vez que abras el proyecto en tu PC, Unity volverá a generar la carpeta `Library/` (no va al repositorio; es normal y puede tardar un poco).

---

## Qué se versiona y qué no

En el repo van principalmente:

- `Assets/`
- `Packages/` (`manifest.json`, `packages-lock.json`)
- `ProjectSettings/`
- `.gitignore`

**No** se sube `Library/`, `Temp/`, `Logs/`, builds, etc. Eso lo excluye el `.gitignore` estándar de Unity (basado en [github/gitignore – Unity](https://github.com/github/gitignore/blob/main/Unity.gitignore)).

---

## Obtener el proyecto (compañeros)

1. Clona el repositorio:
   ```bash
   git clone https://github.com/TU_ORG/TU_REPO.git
   cd TU_REPO
   ```
2. Abre **Unity Hub** → **Add project from disk** (o **Open**) y selecciona la carpeta del proyecto.
3. Asegúrate de usar el editor **6000.2.6f2** cuando Unity Hub te lo pida.

---

## Subir el proyecto la primera vez (quien ya tiene la carpeta local)

Si el proyecto aún no está en GitHub:

1. Crea en GitHub un repositorio **vacío** (sin marcar “Add a README” si ya vas a subir este README desde tu máquina, para evitar un primer pull conflictivo).
2. En la carpeta del proyecto:
   ```bash
   git init
   git add .gitignore Assets Packages ProjectSettings README.md
   git status
   ```
   Revisa que **no** aparezcan `Library/` ni `Temp/`. Si aparecen, el `.gitignore` no está bien colocado o falta.
3. Primer commit y rama `main`:
   ```bash
   git commit -m "Initial commit: EncriptiaV2"
   git branch -M main
   git remote add origin https://github.com/TU_ORG/TU_REPO.git
   git push -u origin main
   ```

Si GitHub creó un README por defecto, antes del push tendrás que hacer `git pull origin main --allow-unrelated-histories`, resolver conflictos si los hay, y luego `git push`.

---

## Flujo de trabajo: cada quien en su rama

- **`main`**: rama estable, solo integración. Lo ideal es **no** pushear desarrollo diario directo a `main` y, en GitHub, **proteger la rama** (Settings → Branches → reglas para `main`: sin push directo o con revisión).
- **Ramas de trabajo**: cada persona trabaja en una rama propia, por ejemplo:
  - `feature/nombre-corto-tarea`
  - `feature/iniciales-descripcion` (ej. `feature/ana-enemigos`)

Los cambios entran a `main` con **merge**, preferiblemente mediante **Pull Request (PR)** en GitHub para que otro par de ojos revise y el historial quede claro.

```mermaid
flowchart LR
  main[main]
  f1[feature/alice-ui]
  f2[feature/bob-nivel]
  pr[Pull_Request]
  main --> f1
  main --> f2
  f1 --> pr
  f2 --> pr
  pr --> main
```

---

## Comandos útiles del día a día

Actualizar tu copia de `main`:

```bash
git checkout main
git pull origin main
```

Crear tu rama desde `main` actualizada:

```bash
git checkout -b feature/tu-tarea
```

Durante el trabajo:

```bash
git add .
git status
git commit -m "Describe el cambio en una frase clara"
git push -u origin feature/tu-tarea
```

Luego en GitHub: **Compare & pull request** → base: `main` ← compare: tu rama → revisar → **Merge**.

Antes de abrir o actualizar un PR, conviene traer los últimos cambios de `main` a tu rama:

```bash
git checkout feature/tu-tarea
git fetch origin
git merge origin/main
```

(Alternativa avanzada: `git rebase origin/main`; si no están familiarizados, `merge` es más seguro para empezar.)

---

## Cómo evitar que los merges “se caigan” (sobre todo en Unity)

1. **Poco tiempo de vida en la rama** y **PRs frecuentes**: menos diferencias, menos conflictos.
2. **Al empezar el día o una tarea grande**: actualiza `main` y mezcla `main` en tu rama antes de seguir programando.
3. **Acuerdos en el equipo**: quién toca qué escena, prefab o sistema. Dos personas editando la **misma escena o prefab** a la vez suele generar conflictos difíciles en YAML.
4. **Scripts y assets de texto** (`.cs`, muchos `.asset`): los conflictos se resuelven como en cualquier código; revisa bien antes de commitear.
5. **Assets binarios** (texturas, audio, modelos): Git no puede fusionarlos; el último que suba “gana”. Coordinación o archivos distintos.
6. Si en el futuro necesitan ayuda con escenas, Unity documenta flujos de merge avanzados en [Smart merge](https://docs.unity3d.com/Manual/SmartMerge.html) (opcional; no es obligatorio para empezar).

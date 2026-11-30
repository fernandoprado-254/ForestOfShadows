# Forest of Shadows

Juego de plataformas 2D hecho en Unity. El proyecto fuente está en este repositorio; las escenas jugables incluidas son el nivel 1 y el nivel 2.

## Motor y requisitos

- **Motor/editor:** Unity **2022.3.62f3**. Abre el proyecto con esta versión para evitar migraciones de assets o escenas.
- **Sistema objetivo:** Windows (el proyecto puede abrirse en otras plataformas soportadas por Unity, pero no se han verificado aquí).
- **Control de versiones:** Git; rama principal `main`.
- **Dependencias de Unity:** se restauran al abrir el proyecto a partir de [`Packages/manifest.json`](Packages/manifest.json) y [`Packages/packages-lock.json`](Packages/packages-lock.json).

Paquetes directos declarados:

| Paquete | Versión |
| --- | --- |
| `com.unity.collab-proxy` | 2.12.4 |
| `com.unity.feature.2d` | 2.0.1 |
| `com.unity.ide.rider` | 3.0.36 |
| `com.unity.ide.visualstudio` | 2.0.22 |
| `com.unity.render-pipelines.universal` | 14.0.12 |
| `com.unity.test-framework` | 1.1.33 |
| `com.unity.textmeshpro` | 3.0.7 |
| `com.unity.timeline` | 1.7.7 |
| `com.unity.ugui` | 1.0.0 |
| `com.unity.visualscripting` | 1.9.4 |

El manifiesto también declara módulos de Unity (`com.unity.modules.*`, versión `1.0.0`). La lista completa y bloqueada está en `Packages/manifest.json` y `Packages/packages-lock.json`.

## Abrir y ejecutar

1. Clona el repositorio o descarga la rama `main`.
2. En Unity Hub, selecciona **Add project from disk** y elige la carpeta raíz que contiene `Assets`, `Packages` y `ProjectSettings`.
3. Usa el editor Unity **2022.3.62f3** y espera a que termine la importación inicial de paquetes y recursos.
4. Abre `Assets/Scenes/nivel 1.unity` y pulsa **Play**. El orden de escenas para el build está configurado en `ProjectSettings/EditorBuildSettings.asset`: nivel 1 primero y nivel 2 después.
5. Para crear una build, abre **File > Build Settings**, confirma que ambos niveles estén habilitados en ese orden, selecciona la plataforma y pulsa **Build**.

No se incluye un ejecutable beta en el repositorio. El repositorio contiene el proyecto fuente de Unity.

## Controles

| Acción | Control |
| --- | --- |
| Moverse | `A` / `D` o flechas `←` / `→` |
| Saltar | `Espacio` |
| Agacharse | `S` o flecha `↓` (en el suelo) |
| Correr | `Shift` izquierdo o derecho |
| Atacar | `J` |
| Pausa | `Esc` o botón **Pausa** en pantalla |
| Abrir/cerrar inventario | `I` o botón **Inventario** en pantalla |
| Navegar menús | Clic del mouse |

## Errores conocidos y estado de verificación

- La compilación C# local del proyecto terminó con **0 errores y 0 advertencias**. Consulta el detalle y sus límites en [`docs/evidencias/README.md`](docs/evidencias/README.md).
- No se ha verificado en esta entrega una sesión completa de Play Mode ni un ejecutable exportado en Windows. Por eso no se afirma que no puedan aparecer errores de runtime en otra máquina.
- Las escenas incluidas son los niveles 1 y 2; el mensaje de fin del nivel 2 informa que los niveles posteriores están en desarrollo.
- Se agregó el video recibido en [`docs/evidencias/video-pruebas-beta.mp4`](docs/evidencias/video-pruebas-beta.mp4). Nota del equipo: la grabadora falló; el ejecutable del proyecto se mostrará en clase.
- Los problemas corregidos durante el trabajo (música por escena, cámara, recolección de la llave sin `GameManager`, jefe del nivel 2 y UI de pausa/inventario) y la evidencia disponible se describen en [`docs/CONTRIBUCIONES_HISTORIAL_EVIDENCIAS.md`](docs/CONTRIBUCIONES_HISTORIAL_EVIDENCIAS.md).

## Diseño del juego

Consulta el [GDD inicial de Forest of Curses en Notion](https://app.notion.com/p/GDD-inicial-Forest-of-Curses-3d7655d9636d80a0823ec1271f355031?source=copy_link).

## Créditos y evidencias

- Integrantes, aportaciones, historial de GitHub y referencias de pruebas/correcciones: [`docs/CONTRIBUCIONES_HISTORIAL_EVIDENCIAS.md`](docs/CONTRIBUCIONES_HISTORIAL_EVIDENCIAS.md).
- Índice de evidencia y espacio reservado para el video: [`docs/evidencias/README.md`](docs/evidencias/README.md).

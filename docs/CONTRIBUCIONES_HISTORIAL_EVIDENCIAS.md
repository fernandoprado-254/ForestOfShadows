# Créditos, historial y evidencias

Fecha de corte de la información: **30 de noviembre de 2026**. Los aportes del equipo se transcriben de los créditos implementados en `Assets/MenuPrincipal.cs`; la ubicación del juego se señala con archivos y escenas del proyecto. El historial de GitHub se basa en los refs disponibles en `main` y en la consulta de ramas y pull requests del repositorio.

## GDD

[GDD inicial de Forest of Curses (Notion)](https://app.notion.com/p/GDD-inicial-Forest-of-Curses-3d7655d9636d80a0823ec1271f355031?source=copy_link)

## Integrantes y aportaciones

Los nombres y roles de esta tabla corresponden al contenido que aparece en los créditos del juego. Las rutas de la última columna ayudan a localizar la parte relacionada; no sustituyen la autoría indicada en los créditos.

| Integrante (como aparece en créditos) | Aportaciones acreditadas | Dónde se refleja en el juego/proyecto |
| --- | --- | --- |
| Fernando Prado Guerrero | Idea original y coautoría de la historia; diseño de mecánicas; ideas y arte conceptual; programación junto con Jiroo; revisión de dirección visual. | Créditos del menú; lógica de juego en `Assets/Jugador.cs`, `Assets/Enemigo.cs` y `Assets/GameManager.cs`; escenas en `Assets/Scenes/`. |
| Jiroo Yael Reyes Dominguez | Coautoría de la historia; programación e integración de elementos en Unity. | Créditos; integración de escenas y sistemas en `Assets/GameManager.cs`, `Assets/EscenarioBosque.cs`, `Assets/MenuPrincipal.cs`, `Assets/AudioBosque.cs` y `Assets/UIJuegoRuntime.cs`. |
| Alan Alexis Fernandez Perez | Liderazgo y coordinación del equipo; revisión de dirección visual. | Créditos del menú y coordinación general del desarrollo. Los créditos no asignan un asset o escena específica a estas tareas. |
| Cristian Huesca Rodriguez | Diseño de escenarios, plataformas y recorrido; iluminación y ambientación de escenarios. | Niveles `Assets/Scenes/nivel 1.unity` y `Assets/Scenes/nivel 2.unity`; soporte de escenario en `Assets/EscenarioBosque.cs` y fondo de nivel 2 en `Assets/Resources/Nivel2Fondo.jpg`. |
| Luis Felipe Sanchez Sanchez | Sprites y dibujos finales de protagonistas, enemigos, jefes y objetos; color y acabado visual de personajes. | Recursos gráficos en `Assets/Resources/` y `Assets/Resources/Sprites/`, usados por los niveles y los créditos. |

Las categorías mostradas dentro del juego son: idea e historia; dirección y liderazgo; diseño de mecánicas; arte conceptual; programación e integración en Unity; escenarios y plataformas; sprites y arte final; color, iluminación y ambientación. Se encuentran en el arreglo de créditos de `Assets/MenuPrincipal.cs`.

## Historial de commits

El historial de la rama consultada contiene estos commits:

| Commit | Fecha registrada por Git | Autor registrado | Mensaje | Referencia |
| --- | --- | --- | --- | --- |
| `eb7c2e5` | 2026-10-08 | Fernando Prado | `add: Trabajo de Videojuego` | [Ver commit](https://github.com/fernandoprado-254/ForestOfShadows/commit/eb7c2e5) |
| `fb6eb48` | 2026-11-29 | jiroo yael | `Publica versión beta final` | [Ver commit](https://github.com/fernandoprado-254/ForestOfShadows/commit/fb6eb48) |
| `7bf93d2` | 2026-11-30 | jiroo yael | `Agrega README e historial de evidencias` | [Ver commit](https://github.com/fernandoprado-254/ForestOfShadows/commit/7bf93d2) |
| `70cda25` | 2026-11-30 | jiroo yael | `Agrega video de evidencia beta` | [Ver commit](https://github.com/fernandoprado-254/ForestOfShadows/commit/70cda25) |

El commit `fb6eb48` incorporó el proyecto fuente y los recursos existentes en el workspace a `main`, junto con las escenas, configuraciones y correcciones acumuladas. Se registraron 152 archivos cambiados. `7bf93d2` añadió la documentación del proyecto y `70cda25` añadió el video de evidencia y la nota del equipo. Las correcciones anteriores no aparecen como commits independientes en el historial; por eso se documentan como cambios presentes en el código, no como una secuencia de commits inexistente.

## Ramas y pull requests

| Tipo | Resultado al 2026-11-30 |
| --- | --- |
| Ramas | `main` (rama local y `origin/main`). No se encontraron otras ramas ni se crearon ramas adicionales para esta entrega. [Ver ramas](https://github.com/fernandoprado-254/ForestOfShadows/branches). |
| Pull requests revisados e integrados | La consulta de pull requests del repositorio no devolvió registros; no hay PRs revisados o integrados que se puedan documentar. [Ver pull requests](https://github.com/fernandoprado-254/ForestOfShadows/pulls). |

## Evidencias de pruebas y correcciones

Las pruebas y limitaciones se detallan en [`evidencias/README.md`](evidencias/README.md). Resumen de las evidencias que sí están disponibles:

| Área | Evidencia local | Resultado/alcance |
| --- | --- | --- |
| Compilación C# | Compilación local registrada: `dotnet build Assembly-CSharp.csproj --no-restore`. El resultado fue `Compilación correcta`, 0 advertencias y 0 errores. | Verifica compilación de scripts en el proyecto de trabajo. No equivale a una build exportada ni a una sesión de Play Mode. |
| Orden de escenas | `ProjectSettings/EditorBuildSettings.asset`. | Nivel 1 está en el índice 0 y nivel 2 en el índice 1; ambos están habilitados. |
| Música por zona | `Assets/AudioBosque.cs`, `Assets/MenuPrincipal.cs` y carga de escenas en `Assets/GameManager.cs`. | El código define el enrutamiento de música para menú y juego. No se adjunta una grabación de audio verificada. |
| Cámara | `Assets/CameraFollow.cs` y referencias de cámara en las escenas. | Está implementado el seguimiento del jugador; el seguimiento en Play Mode no se volvió a comprobar en esta sesión documental. |
| Llaves y GameManager | `Assets/ObjetoRecolectable.cs`, `Assets/GameManager.cs` y `Assets/EscenarioBosque.cs`. | La recogida de llave obtiene o crea un `GameManager` cuando falta; la llave termina la partida. Evidencia del código, pendiente de confirmación en video/runtime. |
| Jefes y cierre | `Assets/JefeSlime.cs` y `Assets/GameManager.cs`. | El flujo de jefe, fragmento, llave y cierre de nivel está implementado. La llave del nivel 2 muestra `FIN` y exige abrir los créditos antes de continuar. |
| Pausa e inventario | `Assets/UIJuegoEditable.cs`, `Assets/UIJuegoRuntime.cs` y `Assets/GameManager.cs`. | El nivel 1 recibe UI de respaldo si la escena no incluye la UI editable; se evita duplicarla en las escenas que ya la tienen. |

El video de evidencia recibido está en [`docs/evidencias/video-pruebas-beta.mp4`](evidencias/video-pruebas-beta.mp4). Nota del equipo: **la grabadora falló; el ejecutable del proyecto se mostrará en clase**. El archivo se incluye como evidencia entregada, pero no se afirma que cubra una grabación completa de todas las pruebas.

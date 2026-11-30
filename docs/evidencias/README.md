# Evidencias del proyecto

Este directorio reúne resultados verificables del proyecto y deja señalado el material audiovisual pendiente.

## Prueba automatizada/local disponible

En el entorno de desarrollo se ejecutó:

```text
dotnet build Assembly-CSharp.csproj --no-restore
```

Resultado registrado:

```text
Compilación correcta.
0 Advertencia(s)
0 Errores
```

El proyecto C# de Unity (`Assembly-CSharp.csproj`) es generado localmente por Unity y está excluido del repositorio por `.gitignore`. La prueba sirve como evidencia de compilación de scripts en el workspace; para reproducirla, abre primero el proyecto con Unity 2022.3.62f3 y deja que regenere sus archivos de solución/proyecto. Este resultado **no** demuestra que se haya exportado un ejecutable ni que se haya probado Play Mode.

## Evidencias de correcciones en el código

- **Falta de `GameManager` al recoger llave:** `Assets/ObjetoRecolectable.cs` usa `GameManager.ObtenerOCrear()` para las llaves; `Assets/EscenarioBosque.cs` también solicita una instancia asegurada.
- **Pausa e inventario en nivel 1:** `Assets/GameManager.cs` instala la UI de respaldo si la escena carece de `UIJuegoEditable`; el componente está en `Assets/UIJuegoRuntime.cs`.
- **Cierre de nivel 2 y jefe:** `Assets/GameManager.cs` controla aparición del Jefe Esqueleto, recompensa y llave; `Assets/JefeSlime.cs` contiene el comportamiento de combate compartido.
- **Música:** `Assets/AudioBosque.cs` define los cambios de pista usados por menú y niveles.
- **Cámara:** `Assets/CameraFollow.cs` contiene el seguimiento de cámara.

Estas referencias permiten revisar el código, pero no reemplazan una grabación o una prueba manual dentro de Unity.

## Video de pruebas

**Pendiente de recibir del equipo.** Cuando se entregue, añadir aquí el archivo (preferentemente `video-pruebas-beta.mp4`) y actualizar esta sección con fecha, build probada, escenas recorridas y duración. Todavía no se incluye un video.

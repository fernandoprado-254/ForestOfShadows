using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ForestOfCurses
{
    // Extiende el nivel con fondo, plataformas y enemigos adicionales.
    [ExecuteAlways]
    public class EscenarioBosque : MonoBehaviour
    {
        private const string NombreContenedor = "Escenario editable";
        [SerializeField] private Sprite fondoBosque;
        [SerializeField] private Sprite skinEnemigo;

        private void OnEnable()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.playModeStateChanged -= AlCambiarModo;
            UnityEditor.EditorApplication.playModeStateChanged += AlCambiarModo;
            if (Application.isPlaying)
            {
                DesanclarContenedor(BuscarContenedorEnEscena());
                return;
            }
            UnityEditor.EditorApplication.delayCall -= GenerarEscenarioSiHaceFalta;
            UnityEditor.EditorApplication.delayCall += GenerarEscenarioSiHaceFalta;
#endif
        }

        private void OnDisable()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.delayCall -= GenerarEscenarioSiHaceFalta;
            UnityEditor.EditorApplication.playModeStateChanged -= AlCambiarModo;
#endif
        }

#if UNITY_EDITOR
        private void AlCambiarModo(UnityEditor.PlayModeStateChange estado)
        {
            if (estado != UnityEditor.PlayModeStateChange.EnteredEditMode) return;
            UnityEditor.EditorApplication.delayCall -= GenerarEscenarioSiHaceFalta;
            UnityEditor.EditorApplication.delayCall += GenerarEscenarioSiHaceFalta;
        }

        private void GenerarEscenarioSiHaceFalta()
        {
            if (this == null || Application.isPlaying ||
                UnityEditor.EditorApplication.isPlayingOrWillChangePlaymode ||
                UnityEditor.PrefabUtility.IsPartOfPrefabAsset(gameObject) ||
                !gameObject.scene.IsValid() || !gameObject.scene.isLoaded) return;

            Transform existente = BuscarContenedorEnEscena();
            if (existente != null)
            {
                DesanclarContenedor(existente);
                return;
            }

            GameObject contenedor = ConstruirEscenario(true);
            if (contenedor == null) return;
            UnityEditor.Undo.RegisterCreatedObjectUndo(contenedor, "Crear objetos editables del bosque");
            UnityEditor.EditorUtility.SetDirty(this);
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(gameObject.scene);
        }
#endif

        private void Start()
        {
            if (!Application.isPlaying) return;
            AsegurarGameManager();
            Transform contenedor = BuscarContenedorEnEscena();
            if (contenedor == null)
                ConstruirEscenario(false);
            else
                DesanclarContenedor(contenedor);
            ConfigurarPlataformasUnidireccionales();
            AsegurarSueloDeSeguridad();
            RegistrarEnemigosDeEscena();
        }

        private static void ConfigurarPlataformasUnidireccionales()
        {
            int capaSuelo = LayerMask.NameToLayer("Ground");
            if (capaSuelo < 0) return;

            BoxCollider2D[] colisionadores = FindObjectsOfType<BoxCollider2D>();
            foreach (BoxCollider2D colision in colisionadores)
            {
                if (colision == null || !colision.enabled) continue;

                bool plataformaNombrada = EsPlataformaDeEscena(colision.transform);
                if (!plataformaNombrada && colision.gameObject.layer != capaSuelo) continue;

                // Las superficies creadas/editadas desde la escena pueden conservar
                // la capa Default. Ground mantiene la detección de suelo y pared del jugador.
                if (plataformaNombrada) colision.gameObject.layer = capaSuelo;
                if (colision.isTrigger) colision.isTrigger = false;

                Vector2 tamano = colision.bounds.size;
                if (tamano.x < tamano.y * 1.5f) continue;

                colision.usedByEffector = true;
                PlatformEffector2D efector = colision.GetComponent<PlatformEffector2D>();
                if (efector == null) efector = colision.gameObject.AddComponent<PlatformEffector2D>();
                efector.enabled = true;
                efector.useOneWay = true;
                // El jugador tiene dos colliders. Sin agrupamiento, uno no puede
                // hacer que el otro atraviese accidentalmente la plataforma.
                efector.useOneWayGrouping = false;
                efector.surfaceArc = 180f;
            }
        }

        private static bool EsPlataformaDeEscena(Transform nodo)
        {
            while (nodo != null)
            {
                string nombre = nodo.name;
                if (nombre.StartsWith("Plataforma", System.StringComparison.OrdinalIgnoreCase) ||
                    nombre.StartsWith("Suelo", System.StringComparison.OrdinalIgnoreCase) ||
                    nombre.StartsWith("Escalon", System.StringComparison.OrdinalIgnoreCase) ||
                    nombre.StartsWith("Escalón", System.StringComparison.OrdinalIgnoreCase))
                    return true;
                nodo = nodo.parent;
            }
            return false;
        }

        private static void AsegurarSueloDeSeguridad()
        {
            const string nombre = "Suelo de seguridad del nivel";
            if (GameObject.Find(nombre) != null) return;

            GameObject suelo = new GameObject(nombre);
            suelo.layer = LayerMask.NameToLayer("Ground");
            suelo.transform.position = new Vector3(5f, -4.25f, 0f);

            BoxCollider2D colision = suelo.AddComponent<BoxCollider2D>();
            colision.size = new Vector2(125f, 1f);
            colision.isTrigger = false;
        }

        private Transform BuscarContenedorEnEscena()
        {
            if (!gameObject.scene.IsValid() || !gameObject.scene.isLoaded) return null;
            foreach (GameObject raiz in gameObject.scene.GetRootGameObjects())
            {
                Transform encontrado = BuscarContenedorEnRama(raiz.transform);
                if (encontrado != null) return encontrado;
            }
            return null;
        }

        private static Transform BuscarContenedorEnRama(Transform nodo)
        {
            if (nodo.name == NombreContenedor) return nodo;
            for (int i = 0; i < nodo.childCount; i++)
            {
                Transform encontrado = BuscarContenedorEnRama(nodo.GetChild(i));
                if (encontrado != null) return encontrado;
            }
            return null;
        }

        private void DesanclarContenedor(Transform contenedor)
        {
            if (contenedor == null || contenedor.parent == null) return;
            contenedor.SetParent(null, true);
#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                UnityEditor.EditorUtility.SetDirty(contenedor.gameObject);
                UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(gameObject.scene);
            }
#endif
        }

        private GameObject ConstruirEscenario(bool incluirVistasFinales)
        {
            if (BuscarContenedorEnEscena() != null) return null;
            Scene escena = gameObject.scene;
            HashSet<GameObject> raicesExistentes = new HashSet<GameObject>(escena.GetRootGameObjects());
            GameObject contenedor = new GameObject(NombreContenedor);

            CrearFondo();
            CrearPlataformas();
            CrearPociones();
            CrearEnemigos();
            CrearSlimes();
            if (incluirVistasFinales)
            {
                CrearJefeParaEdicion();
                CrearLlaveEn(new Vector3(54.85f, 28.7f, 0f));
            }

            foreach (GameObject raiz in escena.GetRootGameObjects())
                if (raiz != contenedor && !raicesExistentes.Contains(raiz))
                    raiz.transform.SetParent(contenedor.transform, true);

            return contenedor;
        }

        private static void CrearJefeParaEdicion()
        {
            GameObject jefe = new GameObject("Jefe Slime");
            jefe.layer = 6;
            jefe.transform.position = new Vector3(56.4f, 28.7f, 0f);
            Sprite sprite = Resources.Load<Sprite>("JefeSlime");
            if (sprite == null) sprite = Resources.Load<Sprite>("PixelBlanco");
            SpriteRenderer dibujo = jefe.AddComponent<SpriteRenderer>();
            dibujo.sprite = sprite;
            dibujo.color = Color.white;
            dibujo.sortingOrder = 4;
            BoxCollider2D colision = jefe.AddComponent<BoxCollider2D>();
            colision.size = sprite != null ? sprite.bounds.size : new Vector2(2.5f, 2f);
            jefe.AddComponent<JefeSlime>().PrepararVistaDeEdicion();
        }

        private static void RegistrarEnemigosDeEscena()
        {
            Enemigo[] existentes = FindObjectsOfType<Enemigo>();
            foreach (Enemigo enemigo in existentes)
                GameManager.Instancia?.RegistrarEnemigo(enemigo);
        }

        private static void AsegurarGameManager()
        {
            GameManager gestor = GameManager.ObtenerOCrear();

            if (gestor.jugador == null)
                gestor.jugador = FindObjectOfType<Jugador>();
        }

        private void CrearFondo()
        {
            if (fondoBosque == null) return;
            GameObject fondo = new GameObject("Fondo bosque");
            fondo.transform.position = new Vector3(-8.8f, 0f, 2f);
            fondo.transform.localScale = new Vector3(5f, 5f, 1f);
            SpriteRenderer dibujo = fondo.AddComponent<SpriteRenderer>();
            dibujo.sprite = fondoBosque;
            dibujo.sortingOrder = -10;
        }

        private void CrearPlataformas()
        {
            // Ruta ascendente en diagonal: los saltos avanzan por todo el ancho
            // del fondo y también suben hasta cerca de su borde superior.
            Vector2[] posicionesAscenso =
            {
                new Vector2(-42f, -3.1f), new Vector2(-36.6f, -1.4f),
                new Vector2(-31.2f, 0.3f), new Vector2(-25.8f, 2f),
                new Vector2(-20.4f, 3.7f), new Vector2(-15f, 5.4f),
                new Vector2(-9.6f, 7.1f), new Vector2(-4.2f, 8.8f),
                new Vector2(1.2f, 10.5f), new Vector2(6.6f, 12.2f),
                new Vector2(12f, 13.9f), new Vector2(17.4f, 15.6f),
                new Vector2(22.8f, 17.3f), new Vector2(28.2f, 19f),
                new Vector2(33.6f, 20.7f), new Vector2(39f, 22.4f),
                new Vector2(44.4f, 24.1f), new Vector2(49.8f, 25.8f),
                new Vector2(55.2f, 27.5f)
            };

            // Bajada que conecta la parte alta con la repisa de la llave.
            Vector2[] posicionesDescenso =
            {
                new Vector2(24.5f, 14.5f), new Vector2(20f, 10.5f),
                new Vector2(25f, 8f)
            };

            Sprite bloque = Resources.Load<Sprite>("PixelBlanco");
            if (bloque == null)
            {
                Debug.LogError("No se encontró Assets/Resources/PixelBlanco.png.");
                return;
            }

            for (int i = 0; i < posicionesAscenso.Length; i++)
                CrearPlataforma(bloque, "Plataforma de ascenso " + (i + 1), posicionesAscenso[i],
                    new Vector2(2.8f, 0.4f), false);

            for (int i = 0; i < posicionesDescenso.Length; i++)
                CrearPlataforma(bloque, "Plataforma de bajada " + (i + 1), posicionesDescenso[i],
                    new Vector2(3.2f, 0.4f), false);

            CrearPlataforma(bloque, "Plataforma móvil", new Vector2(20f, 12.5f),
                new Vector2(3.6f, 0.45f), true);
            CrearPlataforma(bloque, "Repisa de la llave", new Vector2(27f, 6.8f),
                new Vector2(2.4f, 0.4f), false);
            CrearPlataforma(bloque, "Repisa alta este", new Vector2(35f, 21.4f), new Vector2(3f, 0.4f), false);
            CrearPlataforma(bloque, "Repisa alta central", new Vector2(45.8f, 25.1f), new Vector2(3.2f, 0.4f), false);
            CrearPlataforma(bloque, "Repisa alta final", new Vector2(56.4f, 28.5f), new Vector2(3.8f, 0.4f), false);

            CrearPared(bloque, "Pared wall jump 1", new Vector2(3.5f, -1.5f), new Vector2(0.65f, 3f));
            CrearPared(bloque, "Pared wall jump 2", new Vector2(18f, -1.5f), new Vector2(0.65f, 3f));
            CrearPared(bloque, "Limite izquierdo", new Vector2(-48.2f, -0.1f), new Vector2(0.8f, 7f));
            CrearPared(bloque, "Limite derecho", new Vector2(61.5f, 14f), new Vector2(0.8f, 40f));
        }

        private static void CrearPlataforma(Sprite bloque, string nombre, Vector2 posicion,
            Vector2 tamano, bool movil)
        {
            GameObject plataforma = new GameObject(nombre);
            plataforma.layer = 3;
            plataforma.transform.position = posicion;
            plataforma.transform.localScale = new Vector3(tamano.x, tamano.y, 1f);

            if (movil)
            {
                Rigidbody2D cuerpo = plataforma.AddComponent<Rigidbody2D>();
                cuerpo.bodyType = RigidbodyType2D.Kinematic;
                cuerpo.gravityScale = 0f;
                cuerpo.freezeRotation = true;
                cuerpo.interpolation = RigidbodyInterpolation2D.Interpolate;
            }

            BoxCollider2D colision = plataforma.AddComponent<BoxCollider2D>();
            colision.size = Vector2.one;
            colision.usedByEffector = true;
            PlatformEffector2D efector = plataforma.AddComponent<PlatformEffector2D>();
            efector.useOneWay = true;
            efector.useOneWayGrouping = true;
            efector.surfaceArc = 180f;

            SpriteRenderer dibujo = plataforma.AddComponent<SpriteRenderer>();
            dibujo.sprite = bloque;
            dibujo.color = movil ? new Color(0.62f, 0.42f, 0.17f) : new Color(0.22f, 0.42f, 0.18f);
            dibujo.sortingOrder = -1;

            if (movil)
            {
                PlataformaMovil movimiento = plataforma.AddComponent<PlataformaMovil>();
                movimiento.distanciaHorizontal = 4f;
                movimiento.velocidad = 2f;
            }
        }

        public static GameObject CrearLlaveEn(Vector3 posicion)
        {
            Sprite sprite = Resources.Load<Sprite>("LlaveBosque");
            if (sprite == null)
            {
                string[] patron = { "......###.......", ".....#...#......", ".....#...#......",
                    "......###.......", "........##......", "........##......", "################",
                    "........##..##..", "........##..##..", "........##......", "........##......",
                    "........##......", "........##......", "................", "................", "................" };
                Texture2D textura = new Texture2D(16, 16, TextureFormat.RGBA32, false);
                Color32[] pixeles = new Color32[16 * 16];
                for (int y = 0; y < patron.Length; y++)
                for (int x = 0; x < patron[y].Length; x++)
                    if (patron[y][x] == '#') pixeles[(15 - y) * 16 + x] = new Color32(255, 205, 55, 255);
                textura.SetPixels32(pixeles);
                textura.Apply();
                sprite = Sprite.Create(textura, new Rect(0, 0, 16, 16),
                    new Vector2(0.5f, 0.5f), 16f);
            }

            GameObject llave = new GameObject("Llave del bosque");
            llave.transform.position = posicion;
            SpriteRenderer dibujo = llave.AddComponent<SpriteRenderer>();
            dibujo.sprite = sprite;
            dibujo.sortingOrder = 3;
            CircleCollider2D zona = llave.AddComponent<CircleCollider2D>();
            zona.radius = 0.45f;
            zona.isTrigger = true;
            ObjetoRecolectable recolectable = llave.AddComponent<ObjetoRecolectable>();
            recolectable.tipo = ObjetoRecolectable.TipoObjeto.Llave;
            return llave;
        }

        private static void CrearPociones()
        {
            Sprite spritePocion = Resources.Load<Sprite>("PocionCuracion");
            Vector2[] posiciones =
            {
                new Vector2(-36.6f, -0.6f), new Vector2(-25.8f, 2.8f),
                new Vector2(-15f, 6.2f), new Vector2(-4.2f, 9.6f),
                new Vector2(6.6f, 13f), new Vector2(17.4f, 16.4f),
                new Vector2(22.8f, 18.1f)
            };

            for (int i = 0; i < posiciones.Length; i++)
            {
                GameObject pocion = new GameObject("Poción de curación " + (i + 1));
                pocion.transform.position = posiciones[i];
                pocion.transform.localScale = new Vector3(0.85f, 0.85f, 1f);

                SpriteRenderer dibujo = pocion.AddComponent<SpriteRenderer>();
                dibujo.sprite = spritePocion;
                dibujo.sortingOrder = 3;

                CircleCollider2D zona = pocion.AddComponent<CircleCollider2D>();
                zona.radius = 0.55f;
                zona.isTrigger = true;

                ObjetoRecolectable recolectable = pocion.AddComponent<ObjetoRecolectable>();
                recolectable.tipo = ObjetoRecolectable.TipoObjeto.Pocion;
                recolectable.curacion = 25;
            }
        }

        public static GameObject CrearFragmentoEn(Vector3 posicion)
        {
            const int lado = 16;
            Texture2D textura = new Texture2D(lado, lado, TextureFormat.RGBA32, false);
            textura.name = "Fragmento libro mágico";
            textura.filterMode = FilterMode.Point;
            textura.wrapMode = TextureWrapMode.Clamp;
            Color32[] pixeles = new Color32[lado * lado];
            Color32 papel = new Color32(238, 218, 157, 255);
            Color32 borde = new Color32(91, 48, 35, 255);
            Color32 runa = new Color32(130, 51, 190, 255);

            for (int y = 2; y < 15; y++)
            for (int x = 3; x < 13; x++)
            {
                bool esquinaRota = (y == 2 && x < 5) || (y == 14 && x > 10) ||
                                   (x == 3 && y > 11) || (x == 12 && y < 5);
                if (esquinaRota) continue;

                bool marco = x == 3 || x == 12 || y == 2 || y == 14;
                bool marca = (x == 8 && y >= 5 && y <= 10) ||
                             (y == 5 && x >= 6 && x <= 10) ||
                             (y == 8 && x >= 6 && x <= 10) ||
                             (x == 6 && y >= 8 && y <= 11) ||
                             (y == 11 && x >= 6 && x <= 10) ||
                             (x == 10 && y >= 8 && y <= 11);
                pixeles[(lado - 1 - y) * lado + x] = marca ? runa : marco ? borde : papel;
            }

            textura.SetPixels32(pixeles);
            textura.Apply();
            Sprite sprite = Sprite.Create(textura, new Rect(0, 0, lado, lado),
                new Vector2(0.5f, 0.5f), 16f);

            GameObject fragmento = new GameObject("Fragmento del libro mágico");
            fragmento.transform.position = posicion;
            fragmento.transform.localScale = new Vector3(1.2f, 1.2f, 1f);
            SpriteRenderer dibujo = fragmento.AddComponent<SpriteRenderer>();
            dibujo.sprite = sprite;
            dibujo.sortingOrder = 8;
            Rigidbody2D cuerpo = fragmento.AddComponent<Rigidbody2D>();
            cuerpo.gravityScale = 1.5f;
            cuerpo.freezeRotation = true;
            cuerpo.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            BoxCollider2D suelo = fragmento.AddComponent<BoxCollider2D>();
            suelo.size = new Vector2(0.65f, 0.65f);
            CircleCollider2D zona = fragmento.AddComponent<CircleCollider2D>();
            zona.radius = 0.65f;
            zona.isTrigger = true;
            ObjetoRecolectable recolectable = fragmento.AddComponent<ObjetoRecolectable>();
            recolectable.tipo = ObjetoRecolectable.TipoObjeto.FragmentoLibro;
            return fragmento;
        }

        private static void CrearPared(Sprite bloque, string nombre, Vector2 posicion, Vector2 tamano)
        {
            GameObject pared = new GameObject(nombre);
            pared.layer = 3;
            pared.transform.position = posicion;
            pared.transform.localScale = new Vector3(tamano.x, tamano.y, 1f);
            BoxCollider2D colision = pared.AddComponent<BoxCollider2D>();
            SpriteRenderer dibujo = pared.AddComponent<SpriteRenderer>();
            dibujo.sprite = bloque;
            dibujo.color = new Color(0.18f, 0.29f, 0.16f);
            dibujo.sortingOrder = -1;
        }

        private void CrearEnemigos()
        {
            // Se conservan los cuatro enemigos originales y se agregan cinco
            // repartidos por el recorrido.
            float[] posicionesX = { -34f, -25f, -16f, -7f, 3f, 12f, 21f, 25f, 29f, 36f, 47f, 57f };
            for (int i = 0; i < posicionesX.Length; i++)
            {
                GameObject enemigo = new GameObject("Enemigo " + (i + 2));
                enemigo.layer = 6;
                float alturaVuelo = i < 3 ? 1.2f : i < 6 ? 8.5f : i < 9 ? 15f : i < 11 ? 22f : 27f;
                enemigo.transform.position = new Vector3(posicionesX[i], alturaVuelo, 0f);
                SpriteRenderer dibujo = enemigo.AddComponent<SpriteRenderer>();
                dibujo.sprite = skinEnemigo;
                dibujo.color = new Color(0.76f, 0.48f, 1f);
                enemigo.transform.localScale = new Vector3(1.15f, 1.15f, 1f);
                dibujo.sortingOrder = 1;
                BoxCollider2D colision = enemigo.AddComponent<BoxCollider2D>();
                colision.size = new Vector2(1.25f, 1.7f);
                colision.isTrigger = false;
                Enemigo comportamiento = enemigo.AddComponent<Enemigo>();
                comportamiento.identificador = i + 2;
                comportamiento.vida = 3;
                comportamiento.distanciaPatrulla = 5f;
                comportamiento.velocidad = 2f;
                comportamiento.danoContacto = 8;
                comportamiento.rangoPersecucion = 45f;
                comportamiento.anguloVision = 110f;
                comportamiento.perseguirSiempre = true;
                comportamiento.volador = true;
                comportamiento.velocidadVuelo = 1.65f;
                comportamiento.amplitudVuelo = 0.45f;
                comportamiento.capaObstaculos = LayerMask.GetMask("Ground");
            }
        }

        private void CrearSlimes()
        {
            CrearSlime<SlimeVerde>("Slime Verde", "SlimeVerde", new Vector2(-31.2f, 1f), 101);
            CrearSlime<SlimeRayo>("Slime de Rayo", "SlimeRayo", new Vector2(-9.6f, 7.8f), 102);
            CrearSlime<SlimeAgua>("Slime de Agua", "SlimeAgua", new Vector2(6.6f, 12.9f), 103);
            CrearSlime<SlimeFuego>("Slime de Fuego", "SlimeFuego", new Vector2(22.8f, 17.95f), 104);
            CrearSlime<SlimeVerde>("Slime Verde guardián", "SlimeVerde", new Vector2(-20.4f, 4.3f), 105);
            CrearSlime<SlimeFuego>("Slime de Fuego guardián", "SlimeFuego", new Vector2(-4.2f, 9.5f), 106);
            CrearSlime<SlimeAgua>("Slime de Agua guardián", "SlimeAgua", new Vector2(12f, 14.6f), 107);
            CrearSlime<SlimeRayo>("Slime de Rayo guardián", "SlimeRayo", new Vector2(28.2f, 19.7f), 108);
            CrearSlime<SlimeVerde>("Slime Verde de la cumbre", "SlimeVerde", new Vector2(45.8f, 25.9f), 109);
            CrearSlime<SlimeFuego>("Slime de Fuego de la cumbre", "SlimeFuego", new Vector2(56.4f, 29.3f), 110);
        }

        private static void CrearSlime<T>(string nombre, string recurso, Vector2 posicion, int identificador)
            where T : Enemigo
        {
            Sprite sprite = Resources.Load<Sprite>(recurso);
            if (sprite == null)
            {
                Debug.LogError("No se encontró el sprite Assets/Resources/" + recurso + ".png.");
                return;
            }

            GameObject slime = new GameObject(nombre);
            slime.layer = 6;
            slime.transform.position = posicion;
            SpriteRenderer dibujo = slime.AddComponent<SpriteRenderer>();
            dibujo.sprite = sprite;
            dibujo.sortingOrder = 2;

            BoxCollider2D colision = slime.AddComponent<BoxCollider2D>();
            colision.size = new Vector2(0.9f, 0.9f);
            colision.isTrigger = false;

            T comportamiento = slime.AddComponent<T>();
            comportamiento.identificador = identificador;
            comportamiento.capaObstaculos = LayerMask.GetMask("Ground");
        }
    }
}

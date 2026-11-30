using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ForestOfCurses
{
    // Administra el estado del nivel, estructuras de datos y final de la partida.
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instancia { get; private set; }

        /// <summary>
        /// Devuelve el administrador de la escena actual y lo crea si la escena
        /// no tenía uno. Las llaves pueden recogerse aunque falte el objeto
        /// Game Manager en una escena o se esté inicializando una transición.
        /// </summary>
        public static GameManager ObtenerOCrear()
        {
            if (Instancia != null && Instancia.isActiveAndEnabled)
                return Instancia;

            Instancia = null;
            GameManager existente = FindObjectOfType<GameManager>();
            if (existente != null && existente.isActiveAndEnabled)
            {
                Instancia = existente;
                return existente;
            }

            GameObject objetoGestor = new GameObject("Game Manager");
            GameManager nuevoGestor = objetoGestor.AddComponent<GameManager>();
            nuevoGestor.jugador = FindObjectOfType<Jugador>();
            return nuevoGestor;
        }

        [Header("Referencias de Unity")]
        public Jugador jugador;
        public GameObject panelVictoria;
        public GameObject panelDerrota;
        public Text textoEstado;

        // List<T>: lista de acciones que realiza el jugador.
        public List<string> AccionesRealizadas { get; private set; } =
            new List<string>();

        // Stack<T> y Queue<T>: historial y mensajes del nivel.
        public Pila<string> HistorialAcciones { get; private set; } =
            new Pila<string>();
        public Cola<string> Mensajes { get; private set; } =
            new Cola<string>();

        // Estructuras para organizar los enemigos.
        public ListaEnlazadaSimple<Enemigo> Enemigos { get; private set; } =
            new ListaEnlazadaSimple<Enemigo>();
        public ArbolBinarioBusqueda<Enemigo> EnemigosPorId { get; private set; } =
            new ArbolBinarioBusqueda<Enemigo>();

        public Inventario InventarioJugador { get; private set; }
        public int PocionesRecogidas => InventarioJugador?.CantidadDe("Poción de curación") ?? 0;
        public int FragmentosLibroRecogidos => InventarioJugador?.CantidadDe("Fragmento del libro mágico") ?? 0;
        public MapaBosque Mapa { get; private set; }
        public GrafoBosque Rutas { get; private set; }

        private bool partidaTerminada;
        private bool mostrarMenuVictoria;
        private string mensajeMenuVictoria = "¡Encontraste la llave del bosque!";
        private const string RutaEscenaNivel2 = "Assets/Scenes/nivel 2.unity";
        private static Jugador jugadorEnTransicion;
        private bool jefeInvocado;
        private bool llaveNivelDosCreada;
        private bool esperandoCreditosNivelDos;
        private bool creditosNivelDosVistos;
        private bool recompensaJefeEntregada;
        private bool invocacionesEsqueletoActivas;
        private float proximaInvocacionEsqueleto;
        private int contadorEsqueletosInvocados;
        private Vector3 posicionInicioNivelDos;
        private Quaternion rotacionInicioNivelDos = Quaternion.identity;
        private readonly HashSet<Enemigo> enemigosVivos = new HashSet<Enemigo>();
        private readonly HashSet<Enemigo> enemigosInvocadosEsqueleto = new HashSet<Enemigo>();
        private GameObject jefe;
        private GameObject llaveFinal;
        private const int VidaMaximaJefe = 120;
        private const int VidaMaximaJefeEsqueleto = 180;
        private const int MaxEsqueletosInvocados = 18;
        private const int EsqueletosPorOleada = 3;
        private GUIStyle estiloTitulo;
        private GUIStyle estiloSubtitulo;
        private GUIStyle estiloBoton;
        private static Inventario inventarioDeLaPartida;
        private static ThreadPriority prioridadCargaAnterior = ThreadPriority.Normal;
        private readonly Dictionary<string, DescripcionRecolectable> descripcionesRecolectables =
            new Dictionary<string, DescripcionRecolectable>();
        private readonly List<DescripcionRecolectable> ordenDescripciones =
            new List<DescripcionRecolectable>();
        public bool PartidaTerminada => partidaTerminada;

        [System.Serializable]
        public class CatalogoRecolectables
        {
            public DescripcionRecolectable[] objetos = new DescripcionRecolectable[0];
        }

        private void Awake()
        {
            if (Instancia != null && Instancia != this)
            {
                Destroy(gameObject);
                return;
            }

            Instancia = this;
            if (inventarioDeLaPartida == null) inventarioDeLaPartida = new Inventario();
            InventarioJugador = inventarioDeLaPartida;
            CargarDescripcionesRecolectables();
            Mapa = new MapaBosque(12, 60);
            Rutas = new GrafoBosque();

            if (panelVictoria != null) panelVictoria.SetActive(false);
            if (panelDerrota != null) panelDerrota.SetActive(false);
            Mensajes.Encolar("Explora el bosque y encuentra la llave.");
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ReiniciarDatosEstaticos()
        {
            Instancia = null;
            jugadorEnTransicion = null;
            inventarioDeLaPartida = new Inventario();
            prioridadCargaAnterior = ThreadPriority.Normal;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AsegurarSistemasDeJuego()
        {
            string escena = SceneManager.GetActiveScene().name;
            if (escena != "nivel 1" && escena != "nivel 2") return;

            GameManager gestor = ObtenerOCrear();
            if (FindObjectOfType<UIJuegoEditable>() == null &&
                FindObjectOfType<UIJuegoRuntime>() == null)
                gestor.gameObject.AddComponent<UIJuegoRuntime>();
        }

        public static void IniciarPartidaNueva()
        {
            inventarioDeLaPartida = new Inventario();
            if (Instancia != null) Instancia.InventarioJugador = inventarioDeLaPartida;
        }

        private void CargarDescripcionesRecolectables()
        {
            TextAsset archivo = Resources.Load<TextAsset>("DescripcionesRecolectables");
            if (archivo == null)
            {
                Debug.LogWarning("Falta Resources/DescripcionesRecolectables.json.", this);
                return;
            }

            CatalogoRecolectables catalogo =
                JsonUtility.FromJson<CatalogoRecolectables>(archivo.text);
            if (catalogo?.objetos == null) return;
            foreach (DescripcionRecolectable objeto in catalogo.objetos)
                if (objeto != null && !string.IsNullOrWhiteSpace(objeto.id))
                {
                    descripcionesRecolectables[objeto.id] = objeto;
                    ordenDescripciones.Add(objeto);
                }
        }

        public IReadOnlyList<DescripcionRecolectable> ObtenerCatalogoRecolectables()
        {
            return ordenDescripciones;
        }

        public int CantidadDeObjeto(string id)
        {
            return InventarioJugador != null ? InventarioJugador.CantidadDe(id) : 0;
        }

        public string NombreDeObjeto(string id)
        {
            return descripcionesRecolectables.TryGetValue(id, out DescripcionRecolectable objeto)
                ? objeto.nombre : id;
        }

        public string DescripcionDeObjeto(string id)
        {
            return descripcionesRecolectables.TryGetValue(id, out DescripcionRecolectable objeto)
                ? objeto.descripcion : string.Empty;
        }

        private void Start()
        {
            // Algunas escenas (como el nivel 1) no incluyen la interfaz editable
            // de pausa e inventario. Añade una interfaz de respaldo sin duplicar
            // la que ya está configurada en otras escenas.
            if (FindObjectOfType<UIJuegoEditable>() == null &&
                FindObjectOfType<UIJuegoRuntime>() == null)
                gameObject.AddComponent<UIJuegoRuntime>();

            if (SceneManager.GetActiveScene().name == "nivel 2")
                AsegurarPuntoInicioNivelDos();

            JefeSlime vistaJefe = FindObjectOfType<JefeSlime>();
            if (vistaJefe != null)
            {
                jefe = vistaJefe.gameObject;
                jefe.SetActive(false);
            }

            llaveFinal = GameObject.Find("Llave del bosque");
            if (llaveFinal != null) llaveFinal.SetActive(false);

            if (SceneManager.GetActiveScene().name == "nivel 2")
            {
                PrepararContenidoNivelDos();
                ForzarEnemigosTerrestresNivelDos();
            }
        }

        private static void ForzarEnemigosTerrestresNivelDos()
        {
            int capaSuelo = LayerMask.NameToLayer("Ground");
            LayerMask mascaraSuelo = capaSuelo >= 0 ? 1 << capaSuelo : 1 << 3;
            Jugador jugador = FindObjectOfType<Jugador>();
            Collider2D[] colisionesJugador = jugador != null
                ? jugador.GetComponentsInChildren<Collider2D>()
                : new Collider2D[0];
            foreach (Enemigo enemigo in FindObjectsOfType<Enemigo>())
            {
                if (enemigo == null) continue;
                enemigo.volador = false;
                enemigo.capaObstaculos = mascaraSuelo;

                Rigidbody2D cuerpoEnemigo = enemigo.GetComponent<Rigidbody2D>();
                if (cuerpoEnemigo != null)
                {
                    cuerpoEnemigo.bodyType = RigidbodyType2D.Dynamic;
                    cuerpoEnemigo.gravityScale = 4.5f;
                    cuerpoEnemigo.freezeRotation = true;
                }

                foreach (Collider2D colision in enemigo.GetComponentsInChildren<Collider2D>())
                {
                    if (colision == null) continue;
                    colision.isTrigger = false;
                    foreach (Collider2D colisionJugador in colisionesJugador)
                        if (colisionJugador != null)
                            Physics2D.IgnoreCollision(colision, colisionJugador, true);
                }
            }
        }

        private void AsegurarPuntoInicioNivelDos()
        {
            if (jugador == null) jugador = FindObjectOfType<Jugador>();
            if (jugador == null) return;

            posicionInicioNivelDos = jugador.transform.position;
            rotacionInicioNivelDos = jugador.transform.rotation;

            // Conserva la posición puesta en la escena y agrega suelo si quedó
            // fuera de las plataformas existentes.
            Collider2D colisionJugador = jugador.GetComponent<Collider2D>();
            float pieJugador = colisionJugador != null
                ? colisionJugador.bounds.min.y
                : jugador.transform.position.y - 0.5f;
            int capaSuelo = LayerMask.NameToLayer("Ground");
            if (capaSuelo < 0) capaSuelo = 3;
            int mascaraSuelo = 1 << capaSuelo;
            Vector2 zonaBajoJugador = new Vector2(jugador.transform.position.x, pieJugador - 0.12f);
            bool tieneSuelo = Physics2D.OverlapBox(zonaBajoJugador,
                new Vector2(1.2f, 0.24f), 0f, mascaraSuelo) != null;

            if (!tieneSuelo)
            {
                string nombreSuelo = "Suelo (llegada nivel 2)";
                GameObject suelo = GameObject.Find(nombreSuelo);
                if (suelo == null)
                {
                    suelo = new GameObject(nombreSuelo);
                    suelo.layer = capaSuelo;
                    suelo.transform.position = new Vector3(
                        jugador.transform.position.x, pieJugador - 0.25f, 0f);
                    suelo.transform.localScale = new Vector3(5f, 0.5f, 1f);
                    suelo.AddComponent<BoxCollider2D>();
                    Sprite bloque = Resources.Load<Sprite>("PixelBlanco");
                    if (bloque != null)
                    {
                        SpriteRenderer dibujo = suelo.AddComponent<SpriteRenderer>();
                        dibujo.sprite = bloque;
                        dibujo.color = new Color(0.25f, 0.43f, 0.22f);
                        dibujo.sortingOrder = -1;
                    }
                }
            }

            Rigidbody2D cuerpoJugador = jugador.GetComponent<Rigidbody2D>();
            if (cuerpoJugador != null)
            {
                cuerpoJugador.velocity = Vector2.zero;
                cuerpoJugador.angularVelocity = 0f;
            }
        }

        private void Update()
        {
            if (!Application.isPlaying) return;

            if (jefe != null)
            {
                JefeSlime comportamiento = jefe.GetComponent<JefeSlime>();
                if (comportamiento != null && comportamiento.Derrotado)
                    JefeDerrotado(comportamiento);
            }

            ActualizarInvocacionesEsqueleto();

            if (partidaTerminada || llaveFinal == null || !llaveFinal.activeInHierarchy) return;
            if (jugador == null) jugador = FindObjectOfType<Jugador>();
            if (jugador == null) return;

            Collider2D[] colisionesLlave = llaveFinal.GetComponentsInChildren<Collider2D>();
            Collider2D[] colisionesJugador = jugador.GetComponentsInChildren<Collider2D>();
            foreach (Collider2D colisionLlave in colisionesLlave)
            {
                if (colisionLlave == null || !colisionLlave.enabled) continue;
                foreach (Collider2D colisionJugador in colisionesJugador)
                    if (colisionJugador != null && colisionJugador.enabled &&
                        colisionLlave.bounds.Intersects(colisionJugador.bounds))
                    {
                        RecogerLlave();
                        return;
                    }
            }

            // Respaldo por posición por si una configuración de física impide
            // que Unity notifique el trigger de la llave.
            if (Vector2.Distance(jugador.transform.position, llaveFinal.transform.position) <= 1.25f)
                RecogerLlave();
        }

        public void RegistrarAccion(string accion)
        {
            AccionesRealizadas.Add(accion);
            HistorialAcciones.Apilar(accion);
        }

        public void RegistrarEnemigo(Enemigo enemigo)
        {
            if (enemigo == null) return;
            if (!enemigosVivos.Add(enemigo)) return;
            Enemigos.Agregar(enemigo);
            EnemigosPorId.Insertar(enemigo.identificador, enemigo);
        }

        public void EnemigoDerrotado(Enemigo enemigo)
        {
            if (enemigo != null)
            {
                enemigosVivos.Remove(enemigo);
                enemigosInvocadosEsqueleto.Remove(enemigo);
            }
            InventarioJugador.Cantidades.Agregar("Enemigos derrotados");
            Mensajes.Encolar("Una criatura del bosque fue derrotada.");
            StartCoroutine(ComprobarSiQuedanEnemigos());
        }

        private IEnumerator ComprobarSiQuedanEnemigos()
        {
            // Destroy() se completa al final del frame. La comprobación diferida
            // incluye también enemigos de escena que aún no se habían registrado.
            yield return null;
            if (jefeInvocado || partidaTerminada || FindObjectsOfType<Enemigo>().Length > 0) yield break;
            if (SceneManager.GetActiveScene().name == "nivel 2")
            {
                CrearJefeEsqueleto();
                yield break;
            }
            CrearJefe();
        }

        private void MostrarLlaveNivelDos()
        {
            if (llaveNivelDosCreada) return;
            llaveNivelDosCreada = true;

            if (llaveFinal == null)
                llaveFinal = EscenarioBosque.CrearLlaveEn(new Vector3(-37.5f, -1.05f, 0f));
            if (llaveFinal != null)
            {
                // La llave final del nivel 2 queda junto a la entrada de la cueva,
                // en la plataforma accesible del extremo izquierdo.
                llaveFinal.transform.position = new Vector3(-37.5f, -1.05f, 0f);
                PrepararLlaveRecolectable(llaveFinal);
                llaveFinal.SetActive(true);
            }

            Mensajes.Encolar("¡Derrotaste al Jefe Esqueleto! Apareció la llave de la cueva.");
        }

        private void PrepararContenidoNivelDos()
        {
            // Escalones espaciados para unir las plataformas que ya trae la escena.
            Vector2[] posicionesPlataformas =
            {
                new Vector2(-37.5f, -1.9f), new Vector2(-27f, -1.1f),
                new Vector2(-11.8f, 1.55f), new Vector2(-1.2f, 1.5f),
                new Vector2(7f, 1.25f), new Vector2(20f, 1.55f),
                new Vector2(36f, 1.2f)
            };
            Sprite bloque = Resources.Load<Sprite>("PixelBlanco");
            int capaSuelo = LayerMask.NameToLayer("Ground");
            for (int i = 0; i < posicionesPlataformas.Length; i++)
            {
                string nombre = "Plataforma extra nivel 2 " + (i + 1);
                if (GameObject.Find(nombre) != null) continue;

                GameObject plataforma = new GameObject(nombre);
                plataforma.layer = capaSuelo >= 0 ? capaSuelo : 3;
                plataforma.transform.position = posicionesPlataformas[i];
                plataforma.transform.localScale = new Vector3(3.2f, 0.42f, 1f);
                BoxCollider2D colision = plataforma.AddComponent<BoxCollider2D>();
                colision.usedByEffector = true;
                PlatformEffector2D efector = plataforma.AddComponent<PlatformEffector2D>();
                efector.useOneWay = true;
                efector.useOneWayGrouping = false;
                efector.surfaceArc = 180f;

                SpriteRenderer dibujo = plataforma.AddComponent<SpriteRenderer>();
                dibujo.sprite = bloque;
                dibujo.color = new Color(0.25f, 0.43f, 0.22f);
                dibujo.sortingOrder = -1;
            }

            Vector2[] posicionesEnemigos =
            {
                new Vector2(-28f, 0.6f), new Vector2(-11f, 3.1f),
                new Vector2(1f, 3.2f), new Vector2(20f, 3.15f),
                new Vector2(36f, 2.9f), new Vector2(43f, 2.2f)
            };
            Sprite[] spritesEnemigos =
            {
                Resources.Load<Sprite>("Sprites/MonstruoTentaculos"),
                Resources.Load<Sprite>("Sprites/MonstruoCiclope")
            };
            int capaEnemigos = LayerMask.NameToLayer("Enemigo");
            for (int i = 0; i < posicionesEnemigos.Length; i++)
            {
                string nombre = "Guardián extra nivel 2 " + (i + 1);
                if (GameObject.Find(nombre) != null) continue;

                GameObject enemigo = new GameObject(nombre);
                if (capaEnemigos >= 0) enemigo.layer = capaEnemigos;
                enemigo.transform.position = posicionesEnemigos[i];
                enemigo.transform.localScale = Vector3.one * 0.85f;
                SpriteRenderer dibujo = enemigo.AddComponent<SpriteRenderer>();
                dibujo.sprite = spritesEnemigos[i % spritesEnemigos.Length];
                dibujo.sortingOrder = 4;
                if (dibujo.sprite == null)
                    Debug.LogError("No se encontró el sprite del guardián extra del nivel 2 en Resources/Sprites.", enemigo);
                Enemigo comportamiento = enemigo.AddComponent<Enemigo>();
                comportamiento.identificador = 200 + i;
                comportamiento.vida = 5;
                comportamiento.danoContacto = 8;
                comportamiento.rangoPersecucion = 14f;
                comportamiento.radioDeteccion = 14f;
                comportamiento.radioTerritorio = 18f;
                comportamiento.anguloVision = 180f;
                comportamiento.perseguirSiempre = true;
                comportamiento.volador = false;
                comportamiento.velocidad = 2.7f;
                comportamiento.danoAtaque = 10;
                comportamiento.intervaloAtaque = 1.8f;
                comportamiento.distanciaAtaque = 1.1f;
                comportamiento.capaObstaculos = LayerMask.GetMask("Ground");
            }

            Vector2[] posicionesPociones =
            {
                new Vector2(-26f, -0.15f), new Vector2(-9.5f, 2.25f),
                new Vector2(8f, 2f), new Vector2(36f, 2f)
            };
            Sprite spritePocion = Resources.Load<Sprite>("PocionCuracion");
            for (int i = 0; i < posicionesPociones.Length; i++)
            {
                string nombre = "Poción extra nivel 2 " + (i + 1);
                if (GameObject.Find(nombre) != null) continue;

                GameObject pocion = new GameObject(nombre);
                pocion.transform.position = posicionesPociones[i];
                SpriteRenderer dibujo = pocion.AddComponent<SpriteRenderer>();
                dibujo.sprite = spritePocion;
                dibujo.sortingOrder = 5;
                CircleCollider2D zona = pocion.AddComponent<CircleCollider2D>();
                zona.isTrigger = true;
                zona.radius = 0.45f;
                ObjetoRecolectable recolectable = pocion.AddComponent<ObjetoRecolectable>();
                recolectable.tipo = ObjetoRecolectable.TipoObjeto.Pocion;
                recolectable.curacion = 25;
            }
        }

        private void CrearJefe()
        {
            if (jefeInvocado) return;
            jefeInvocado = true;
            if (jefe == null)
            {
                jefe = new GameObject("Jefe Slime");
                jefe.layer = 6;
                jefe.transform.position = new Vector3(56.4f, 28.7f, 0f);
                Sprite spriteJefe = Resources.Load<Sprite>("JefeSlime");
                if (spriteJefe == null) spriteJefe = ObtenerSpriteSolido();
                SpriteRenderer dibujo = jefe.AddComponent<SpriteRenderer>();
                dibujo.sprite = spriteJefe;
                dibujo.color = Color.white;
                dibujo.sortingOrder = 4;
                BoxCollider2D colision = jefe.AddComponent<BoxCollider2D>();
                colision.size = spriteJefe.bounds.size;
            }

            // El jefe que ya está serializado en la escena también debe poder
            // recibir golpes del filtro de capa del jugador.
            PonerCapaEnJerarquia(jefe.transform, LayerMask.NameToLayer("Enemigo"));
            if (jugador == null) jugador = FindObjectOfType<Jugador>();
            if (jugador != null)
                jefe.transform.position = jugador.transform.position + new Vector3(3.5f, 1.5f, 0f);
            JefeSlime comportamiento = jefe.GetComponent<JefeSlime>();
            if (comportamiento == null) comportamiento = jefe.AddComponent<JefeSlime>();
            comportamiento.Configurar(this, VidaMaximaJefe);
            comportamiento.radioDeteccion = 200f;
            comportamiento.limiteHorizontal = 6f;
            comportamiento.velocidadMovimiento = 5.8f;
            comportamiento.fuerzaSalto = 15f;
            comportamiento.danoContacto = 28;
            comportamiento.danoProyectil = 35;
            comportamiento.distanciaAtaque = 12f;
            comportamiento.intervaloAtaque = 0.85f;
            jefe.SetActive(true);
            Mensajes.Encolar("¡Apareció el guardián del bosque!");
        }

        private void CrearJefeEsqueleto()
        {
            if (jefeInvocado || partidaTerminada) return;
            jefeInvocado = true;

            jefe = new GameObject("Jefe Esqueleto");
            int capaEnemigo = LayerMask.NameToLayer("Enemigo");
            if (capaEnemigo >= 0) jefe.layer = capaEnemigo;
            if (jugador == null) jugador = FindObjectOfType<Jugador>();
            jefe.transform.position = jugador != null
                ? jugador.transform.position + new Vector3(3.5f, 1.5f, 0f)
                : new Vector3(-32f, 1f, 0f);

            Sprite sprite = Resources.Load<Sprite>("JefeEsqueleto");
            if (sprite == null) sprite = ObtenerSpriteSolido();
            SpriteRenderer dibujo = jefe.AddComponent<SpriteRenderer>();
            dibujo.sprite = sprite;
            dibujo.color = Color.white;
            dibujo.sortingOrder = 4;
            BoxCollider2D colision = jefe.AddComponent<BoxCollider2D>();
            colision.size = sprite.bounds.size;

            // Comparte el sistema de combate y vida del jefe slime, con sprite,
            // nombre y valores propios para el encuentro final del nivel 2.
            JefeSlime comportamiento = jefe.AddComponent<JefeSlime>();
            comportamiento.Configurar(this, VidaMaximaJefeEsqueleto);
            comportamiento.radioDeteccion = 200f;
            comportamiento.limiteHorizontal = 6f;
            comportamiento.velocidadMovimiento = 6f;
            comportamiento.fuerzaSalto = 16f;
            comportamiento.danoContacto = 30;
            comportamiento.danoProyectil = 38;
            comportamiento.distanciaAtaque = 14f;
            comportamiento.intervaloAtaque = 0.7f;
            invocacionesEsqueletoActivas = true;
            proximaInvocacionEsqueleto = Time.time;
            jefe.SetActive(true);
            Mensajes.Encolar("¡Apareció el Jefe Esqueleto de la cueva!");
        }

        private void ActualizarInvocacionesEsqueleto()
        {
            if (!invocacionesEsqueletoActivas || jefe == null || !jefe.activeInHierarchy)
                return;

            enemigosInvocadosEsqueleto.RemoveWhere(enemigo => enemigo == null);
            if (enemigosInvocadosEsqueleto.Count >= MaxEsqueletosInvocados ||
                Time.time < proximaInvocacionEsqueleto)
                return;

            proximaInvocacionEsqueleto = Time.time + 0.9f;
            for (int i = 0; i < EsqueletosPorOleada; i++)
            {
                if (enemigosInvocadosEsqueleto.Count >= MaxEsqueletosInvocados) break;
                CrearEsqueletoInvocado();
            }
        }

        private void CrearEsqueletoInvocado()
        {
            Sprite sprite = Resources.Load<Sprite>("EsqueletoMinion");
            if (sprite == null) sprite = Resources.Load<Sprite>("JefeEsqueleto");

            int indice = contadorEsqueletosInvocados++;
            float direccion = indice % 2 == 0 ? -1f : 1f;
            Vector3 posicion = jefe.transform.position + new Vector3(direccion * 2.2f, 1.6f, 0f);
            GameObject secuaz = new GameObject("Esqueleto invocado " + (indice + 1));
            int capaEnemigo = LayerMask.NameToLayer("Enemigo");
            if (capaEnemigo >= 0) secuaz.layer = capaEnemigo;
            secuaz.transform.position = posicion;
            secuaz.transform.localScale = Vector3.one * 0.75f;

            SpriteRenderer dibujo = secuaz.AddComponent<SpriteRenderer>();
            dibujo.sprite = sprite;
            dibujo.sortingOrder = 4;
            BoxCollider2D caja = secuaz.AddComponent<BoxCollider2D>();
            if (sprite != null) caja.size = sprite.bounds.size * 0.8f;

            Enemigo comportamiento = secuaz.AddComponent<Enemigo>();
            comportamiento.identificador = 500 + indice;
            comportamiento.vida = 5;
            comportamiento.danoContacto = 18;
            comportamiento.danoAtaque = 20;
            comportamiento.velocidad = 4.2f;
            comportamiento.distanciaPatrulla = 2f;
            comportamiento.rangoPersecucion = 200f;
            comportamiento.radioDeteccion = 200f;
            comportamiento.radioTerritorio = 200f;
            comportamiento.distanciaAtaque = 1.4f;
            comportamiento.intervaloAtaque = 0.9f;
            comportamiento.anguloVision = 180f;
            comportamiento.perseguirSiempre = true;
            comportamiento.volador = false;
            comportamiento.capaObstaculos = LayerMask.GetMask("Ground");
            enemigosInvocadosEsqueleto.Add(comportamiento);
            Mensajes.Encolar("¡El Jefe Esqueleto invocó un guerrero!");
        }

        private static void PonerCapaEnJerarquia(Transform raiz, int capa)
        {
            if (raiz == null || capa < 0) return;
            raiz.gameObject.layer = capa;
            for (int i = 0; i < raiz.childCount; i++)
                PonerCapaEnJerarquia(raiz.GetChild(i), capa);
        }

        public void JefeDerrotado(JefeSlime derrotado)
        {
            if (derrotado == null || partidaTerminada || recompensaJefeEntregada) return;
            recompensaJefeEntregada = true;
            invocacionesEsqueletoActivas = false;

            GameObject jefeDerrotado = derrotado.gameObject;
            Vector3 posicionJefe = jefeDerrotado.transform.position;
            jefeDerrotado.SetActive(false);
            Destroy(jefeDerrotado);
            jefe = null;
            EscenarioBosque.CrearFragmentoEn(posicionJefe + Vector3.left * 1.2f);
            if (SceneManager.GetActiveScene().name == "nivel 2")
            {
                MostrarLlaveNivelDos();
            }
            else if (llaveFinal != null)
            {
                llaveFinal.transform.position = posicionJefe + Vector3.right * 1.2f;
                PrepararLlaveRecolectable(llaveFinal);
                llaveFinal.SetActive(true);
            }
            else
            {
                llaveFinal = EscenarioBosque.CrearLlaveEn(posicionJefe + Vector3.right * 1.2f);
                PrepararLlaveRecolectable(llaveFinal);
                if (llaveFinal != null) llaveFinal.SetActive(true);
            }
            Mensajes.Encolar("¡El jefe cayó! Soltó un fragmento y apareció la llave.");
        }

        private static void PrepararLlaveRecolectable(GameObject objetoLlave)
        {
            if (objetoLlave == null) return;
            ObjetoRecolectable recolectable = objetoLlave.GetComponent<ObjetoRecolectable>();
            if (recolectable == null) recolectable = objetoLlave.AddComponent<ObjetoRecolectable>();
            recolectable.tipo = ObjetoRecolectable.TipoObjeto.Llave;

            Collider2D[] colisionadores = objetoLlave.GetComponents<Collider2D>();
            if (colisionadores.Length == 0)
            {
                CircleCollider2D circulo = objetoLlave.AddComponent<CircleCollider2D>();
                circulo.radius = 0.5f;
                circulo.isTrigger = true;
            }
            else
            {
                foreach (Collider2D colisionador in colisionadores)
                {
                    colisionador.enabled = true;
                    colisionador.isTrigger = true;
                }
            }
        }

        private static Sprite spriteSolido;
        private static Sprite ObtenerSpriteSolido()
        {
            if (spriteSolido != null) return spriteSolido;
            Texture2D textura = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            textura.SetPixel(0, 0, Color.white);
            textura.Apply();
            spriteSolido = Sprite.Create(textura, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
            return spriteSolido;
        }

        public void RecogerPocion(int curacion)
        {
            InventarioJugador.RecogerObjeto("Poción de curación");
            if (jugador != null) jugador.Curar(curacion);
            Mensajes.Encolar("Recogiste una poción.");
        }

        public void RecogerFragmentoLibro()
        {
            InventarioJugador.RecogerObjeto("Fragmento del libro mágico");
            Mensajes.Encolar("Recogiste un fragmento del libro mágico.");
        }

        public void RecogerObjetoPersonalizado(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre)) return;
            InventarioJugador.RecogerObjeto(nombre);
            Mensajes.Encolar("Recogiste: " + nombre + ".");
        }

        // La llave finaliza el juego; no se carga ningún otro nivel.
        public void RecogerLlave()
        {
            if (partidaTerminada) return;

            InventarioJugador.RecogerObjeto("Llave del bosque");
            InventarioJugador.Cantidades.Agregar("Llaves");
            Mensajes.Encolar("¡Encontraste la llave del bosque!");
            TerminarPorVictoria();
        }

        private void TerminarPorVictoria()
        {
            partidaTerminada = true;
            mostrarMenuVictoria = true;
            bool esNivelDos = SceneManager.GetActiveScene().name == "nivel 2";
            mensajeMenuVictoria = esNivelDos
                ? "Juego aún en desarrollo. Los niveles 2, 3 y posteriores recibirán actualizaciones."
                : "¡Encontraste la llave del bosque!";
            if (jugador != null) jugador.ActivarControles(false);
            if (panelVictoria != null) panelVictoria.SetActive(true);
            if (textoEstado != null) textoEstado.text = esNivelDos ? "FIN" : "GANASTE ALV";
            Time.timeScale = 0f;
        }

        private void OnGUI()
        {
            if (!mostrarMenuVictoria || esperandoCreditosNivelDos) return;
            GUI.depth = -200;

            if (estiloTitulo == null)
            {
                estiloTitulo = new GUIStyle(GUI.skin.label)
                {
                    alignment = TextAnchor.MiddleCenter,
                    fontStyle = FontStyle.Bold,
                    normal = { textColor = new Color(1f, 0.82f, 0.32f) }
                };
                estiloSubtitulo = new GUIStyle(GUI.skin.label)
                {
                    alignment = TextAnchor.MiddleCenter,
                    wordWrap = true,
                    normal = { textColor = Color.white }
                };
                estiloBoton = new GUIStyle(GUI.skin.button)
                {
                    alignment = TextAnchor.MiddleCenter,
                    fontStyle = FontStyle.Bold,
                    normal = { textColor = Color.white }
                };
            }

            float escala = Mathf.Clamp(Mathf.Min(Screen.width / 1920f, Screen.height / 1080f), 0.65f, 1.4f);
            float ancho = 620f * escala;
            float alto = 500f * escala;
            float centroX = Screen.width * 0.5f;
            float centroY = Screen.height * 0.5f;
            Rect tarjeta = new Rect(centroX - ancho * 0.5f, centroY - alto * 0.5f, ancho, alto);

            GUI.depth = -100;
            GUI.color = new Color(0.01f, 0.02f, 0.015f, 0.82f);
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = new Color(0.08f, 0.14f, 0.1f, 1f);
            GUI.DrawTexture(tarjeta, Texture2D.whiteTexture);
            GUI.color = Color.white;

            estiloTitulo.fontSize = Mathf.RoundToInt(54f * escala);
            estiloSubtitulo.fontSize = Mathf.RoundToInt(24f * escala);
            estiloBoton.fontSize = Mathf.RoundToInt(22f * escala);
            bool esNivelDos = SceneManager.GetActiveScene().name == "nivel 2";
            GUI.Label(new Rect(centroX - ancho * 0.47f, centroY - 155f * escala,
                ancho * 0.94f, 90f * escala), esNivelDos ? "FIN" : "GANASTE ALV", estiloTitulo);
            GUI.Label(new Rect(centroX - ancho * 0.47f, centroY - 65f * escala,
                ancho * 0.94f, 72f * escala), mensajeMenuVictoria, estiloSubtitulo);

            if (esNivelDos && !creditosNivelDosVistos)
            {
                if (GUI.Button(new Rect(centroX - 150f * escala, centroY + 48f * escala,
                    300f * escala, 54f * escala), "Ver créditos", estiloBoton))
                {
                    esperandoCreditosNivelDos = true;
                    MenuPrincipal.MostrarCreditosFinales(() =>
                    {
                        creditosNivelDosVistos = true;
                        esperandoCreditosNivelDos = false;
                    });
                }
                return;
            }

            if (!esNivelDos && GUI.Button(new Rect(centroX - 150f * escala, centroY + 48f * escala,
                300f * escala, 54f * escala), "Siguiente nivel", estiloBoton))
            {
                CargarSiguienteNivel();
            }

            float posicionReintentar = esNivelDos ? 48f : 116f;
            float posicionMenu = esNivelDos ? 116f : 184f;
            if (GUI.Button(new Rect(centroX - 150f * escala, centroY + posicionReintentar * escala,
                300f * escala, 54f * escala), "Jugar otra vez", estiloBoton))
            {
                IniciarPartidaNueva();
                Time.timeScale = 1f;
                Jugador.RecargarEscenaActual();
            }

            if (GUI.Button(new Rect(centroX - 150f * escala, centroY + posicionMenu * escala,
                300f * escala, 54f * escala), "Volver al menú", estiloBoton))
            {
                mostrarMenuVictoria = false;
                if (panelVictoria != null) panelVictoria.SetActive(false);
                MenuPrincipal.MostrarMenuPrincipal();
            }
        }

        private void CargarSiguienteNivel()
        {
#if UNITY_EDITOR
            UnityEditor.SceneAsset escenaNivel2 =
                UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEditor.SceneAsset>(RutaEscenaNivel2);
            if (escenaNivel2 != null)
            {
                PrepararTransicionAlNivel2();
                UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(
                    RutaEscenaNivel2, new LoadSceneParameters(LoadSceneMode.Single));
                return;
            }
#endif

            int indiceNivel2 = SceneUtility.GetBuildIndexByScenePath(RutaEscenaNivel2);
            if (indiceNivel2 < 0)
            {
                mensajeMenuVictoria = "Agrega 'nivel 2' a Build Settings para continuar.";
                return;
            }

            PrepararTransicionAlNivel2();
            prioridadCargaAnterior = Application.backgroundLoadingPriority;
            Application.backgroundLoadingPriority = ThreadPriority.High;
            StartCoroutine(CargarNivelDosEnSegundoPlano(indiceNivel2));
        }

        private IEnumerator CargarNivelDosEnSegundoPlano(int indiceNivel)
        {
            ThreadPriority prioridadAnterior = prioridadCargaAnterior;
            Application.backgroundLoadingPriority = ThreadPriority.High;
            AsyncOperation carga = SceneManager.LoadSceneAsync(indiceNivel, LoadSceneMode.Single);
            if (carga == null)
            {
                Application.backgroundLoadingPriority = prioridadAnterior;
                yield break;
            }

            while (!carga.isDone)
                yield return null;

            Application.backgroundLoadingPriority = prioridadAnterior;
        }

        private void PrepararTransicionAlNivel2()
        {
            jugadorEnTransicion = jugador;
            if (jugadorEnTransicion != null)
                DontDestroyOnLoad(jugadorEnTransicion.gameObject);

            SceneManager.sceneLoaded -= AlCargarNivel2;
            SceneManager.sceneLoaded += AlCargarNivel2;
            Instancia = null;
            Time.timeScale = 1f;
        }

        private static void AlCargarNivel2(Scene escena, LoadSceneMode modo)
        {
            SceneManager.sceneLoaded -= AlCargarNivel2;
            Application.backgroundLoadingPriority = prioridadCargaAnterior;
            if (!string.Equals(escena.path, RutaEscenaNivel2,
                System.StringComparison.OrdinalIgnoreCase))
            {
                jugadorEnTransicion = null;
                return;
            }

            Jugador jugadorAnterior = jugadorEnTransicion;
            jugadorEnTransicion = null;
            Jugador jugadorDeEscena = null;
            Jugador[] jugadores = FindObjectsOfType<Jugador>();
            foreach (Jugador candidato in jugadores)
            {
                if (candidato != null && candidato.gameObject.scene == escena)
                {
                    jugadorDeEscena = candidato;
                    break;
                }
            }

            Jugador jugadorCargado = jugadorDeEscena != null
                ? jugadorDeEscena
                : jugadorAnterior;
            if (jugadorDeEscena != null && jugadorAnterior != null &&
                jugadorDeEscena != jugadorAnterior)
            {
                jugadorDeEscena.vidaMaxima = Mathf.Max(1, jugadorAnterior.vidaMaxima);
                jugadorDeEscena.vidaActual = Mathf.Clamp(jugadorAnterior.vidaActual,
                    0, jugadorDeEscena.vidaMaxima);
                Destroy(jugadorAnterior.gameObject);
            }

            if (jugadorCargado != null)
            {
                jugadorCargado.gameObject.SetActive(true);
                Vector3 posicionInicio = jugadorDeEscena != null
                    ? jugadorDeEscena.transform.position
                    : new Vector3(-40.3f, 0.9f, 0f);
                Quaternion rotacionInicio = jugadorDeEscena != null
                    ? jugadorDeEscena.transform.rotation
                    : Quaternion.identity;
                jugadorCargado.ConfigurarPuntoInicio(posicionInicio, rotacionInicio);
            }

            int capaSuelo = LayerMask.NameToLayer("Ground");
            bool hayColisionadorDelNivel = false;
            Collider2D[] colisionadores = FindObjectsOfType<Collider2D>();
            foreach (Collider2D colisionador in colisionadores)
            {
                if (colisionador != null && colisionador.enabled &&
                    colisionador.gameObject.scene == escena &&
                    colisionador.GetComponentInParent<Jugador>() == null)
                {
                    hayColisionadorDelNivel = true;
                    break;
                }
            }

            if (!hayColisionadorDelNivel)
            {
                GameObject suelo = new GameObject("Suelo provisional de Nivel 2");
                if (capaSuelo >= 0) suelo.layer = capaSuelo;
                suelo.transform.position = new Vector3(0f, -1.25f, 0f);
                BoxCollider2D colisionSuelo = suelo.AddComponent<BoxCollider2D>();
                colisionSuelo.size = new Vector2(50f, 1f);

                if (jugadorCargado != null)
                    jugadorCargado.capaSuelo = 1 << suelo.layer;
            }

            if (jugadorCargado != null)
            {
                if (capaSuelo >= 0) jugadorCargado.capaSuelo = 1 << capaSuelo;
                jugadorCargado.ActivarControles(true);
            }
        }

        public void TerminarPorDerrota()
        {
            if (partidaTerminada) return;

            partidaTerminada = true;
            if (SceneManager.GetActiveScene().name == "nivel 2" && jugador != null)
                jugador.ConfigurarPuntoInicio(posicionInicioNivelDos, rotacionInicioNivelDos);
            if (jugador != null) jugador.ActivarControles(false);
            if (panelDerrota != null) panelDerrota.SetActive(true);
            if (textoEstado != null) textoEstado.text = "Fin del juego.";
            Time.timeScale = 0f;
        }

        // Conecta este método a un botón "Salir" de los paneles finales.
        public void SalirDelJuego()
        {
            Time.timeScale = 1f;
            Application.Quit();
        }

        private void OnDestroy()
        {
            if (Instancia == this)
                Instancia = null;

            Time.timeScale = 1f;
        }
    }

    [System.Serializable]
    public class DescripcionRecolectable
    {
        public string id;
        public string nombre;
        public string descripcion;
    }
}

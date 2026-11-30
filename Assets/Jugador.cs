using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

namespace ForestOfCurses
{
    // Controla el movimiento, salto, vida y ataque del mago.
    // El dibujo del personaje se agregará después como SpriteRenderer/Animator en Unity.
    [RequireComponent(typeof(Rigidbody2D))]
    public class Jugador : MonoBehaviour
    {
        [Header("Movimiento")]
        public float velocidad = 5f;
        public float velocidadCarrera = 8f;
        public float fuerzaSalto = 12f;
        [Min(0f)] public float tiempoCoyoteSalto = 0.16f;
        [Min(0f)] public float ventanaSalto = 0.14f;
        public float fuerzaWallJumpVertical = 14f;
        public float fuerzaWallJumpHorizontal = 8f;
        public float velocidadAgachado = 2.5f;
        public Transform comprobadorSuelo;
        public LayerMask capaSuelo;

        [Header("Ataque")]
        public Transform puntoAtaque;
        public Sprite imagenAtaque;
        public float radioAtaque = 0.7f;
        public int danoAtaque = 1;
        public LayerMask capaEnemigos;

        [Header("Estado")]
        public int vidaMaxima = 100;
        public int vidaActual = 100;

        private Rigidbody2D rb;
        private bool controlesActivos = true;
        private bool enSuelo;
        private bool saltoDisponible;
        private bool estabaEnSuelo;
        private bool enPared;
        private bool wallJumpBloqueado;
        private int ladoPared;
        private float finImpulsoPared;
        private float impulsoHorizontalPared;
        private bool colisionAgachada;
        private int direccion = 1;
        private float proximaRegeneracion;
        private float coyoteRestante;
        private float saltoEnColaHasta;
        private bool reinicioEnCurso;
        private Vector3 posicionInicial;
        private Quaternion rotacionInicial;
        private BoxCollider2D[] colisionadores;
        private Vector2[] tamanosNormales;
        private Vector2[] offsetsNormales;

        public bool Agachado { get; private set; }
        public event System.Action<int, int> VidaActualizada;

        public void ConfigurarPuntoInicio(Vector3 posicion, Quaternion rotacion)
        {
            posicionInicial = posicion;
            rotacionInicial = rotacion;
            transform.SetPositionAndRotation(posicion, rotacion);
            if (rb == null) rb = GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.velocity = Vector2.zero;
                rb.angularVelocity = 0f;
            }
        }

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            rb.freezeRotation = true;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            if (capaSuelo.value == 0)
            {
                int capaGround = LayerMask.NameToLayer("Ground");
                if (capaGround >= 0) capaSuelo = 1 << capaGround;
            }
            posicionInicial = transform.position;
            rotacionInicial = transform.rotation;
            vidaMaxima = Mathf.Max(1, vidaMaxima);
            vidaActual = vidaMaxima;
            proximaRegeneracion = Time.time + 4f;
            colisionadores = GetComponents<BoxCollider2D>();
            tamanosNormales = new Vector2[colisionadores.Length];
            offsetsNormales = new Vector2[colisionadores.Length];
            for (int i = 0; i < colisionadores.Length; i++)
            {
                tamanosNormales[i] = colisionadores[i].size;
                offsetsNormales[i] = colisionadores[i].offset;
            }
        }

        private void Update()
        {
            if (!controlesActivos) return;

            enSuelo = EstaEnSuelo();
            bool paredIzquierda = HayPared(-1);
            bool paredDerecha = HayPared(1);
            enPared = !enSuelo && (paredIzquierda || paredDerecha);
            ladoPared = paredIzquierda ? -1 : paredDerecha ? 1 : 0;
            if (!paredIzquierda && !paredDerecha) wallJumpBloqueado = false;

            if (enSuelo && !estabaEnSuelo) saltoDisponible = true;
            if (enSuelo) coyoteRestante = tiempoCoyoteSalto;
            else coyoteRestante = Mathf.Max(0f, coyoteRestante - Time.deltaTime);
            estabaEnSuelo = enSuelo;

            Agachado = enSuelo && (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow));
            ActualizarColisionadoresAgachado();
            enSuelo = EstaEnSuelo();
            RegenerarVida();

            if (Input.GetKeyDown(KeyCode.Space))
                saltoEnColaHasta = Time.time + ventanaSalto;

            if (Time.time <= saltoEnColaHasta)
            {
                if (saltoDisponible && (enSuelo || coyoteRestante > 0f))
                {
                    Saltar();
                    saltoEnColaHasta = 0f;
                }
                else if (enPared && !wallJumpBloqueado)
                {
                    SaltarPared();
                    saltoEnColaHasta = 0f;
                }
            }

            if (Input.GetKeyDown(KeyCode.J))
                Atacar();
        }

        private void FixedUpdate()
        {
            if (!controlesActivos) return;

            float horizontal = Input.GetAxisRaw("Horizontal");
            if (horizontal != 0f) direccion = horizontal < 0f ? -1 : 1;
            float velocidadActual = Input.GetKey(KeyCode.LeftShift) ||
                                    Input.GetKey(KeyCode.RightShift)
                                    ? velocidadCarrera
                                    : Agachado ? velocidadAgachado : velocidad;

            if (Time.time < finImpulsoPared)
                rb.velocity = new Vector2(impulsoHorizontalPared, rb.velocity.y);
            else
                rb.velocity = new Vector2(horizontal * velocidadActual, rb.velocity.y);

            if (enPared && rb.velocity.y < -2f)
                rb.velocity = new Vector2(rb.velocity.x, -2f);
        }

        public void Saltar()
        {
            if ((!enSuelo && coyoteRestante <= 0f) || !saltoDisponible) return;
            saltoDisponible = false;
            coyoteRestante = 0f;
            rb.velocity = new Vector2(rb.velocity.x, fuerzaSalto);
            AudioBosque.Instancia?.SonidoSalto();
            RegistrarAccion("Saltar");
        }

        private void SaltarPared()
        {
            int direccionImpulso = -ladoPared;
            saltoDisponible = false;
            wallJumpBloqueado = true;
            estabaEnSuelo = false;
            direccion = direccionImpulso;
            impulsoHorizontalPared = direccionImpulso * fuerzaWallJumpHorizontal;
            finImpulsoPared = Time.time + 0.18f;
            rb.velocity = new Vector2(impulsoHorizontalPared, fuerzaWallJumpVertical);
            AudioBosque.Instancia?.SonidoSalto();
            RegistrarAccion("Wall jump");
        }

        private bool EstaEnSuelo()
        {
            if (colisionadores == null || colisionadores.Length == 0 || capaSuelo.value == 0) return false;
            Bounds limites = ObtenerLimitesColisionadores();
            Vector2 zonaPies = new Vector2(limites.center.x, limites.min.y - 0.025f);
            Vector2 tamano = new Vector2(Mathf.Max(0.2f, limites.size.x * 0.8f), 0.18f);
            return Physics2D.OverlapBox(zonaPies, tamano, 0f, capaSuelo) != null;
        }

        private bool HayPared(int lado)
        {
            if (colisionadores == null || colisionadores.Length == 0) return false;
            Bounds limites = ObtenerLimitesColisionadores();
            Vector2 origen = new Vector2(limites.center.x, limites.center.y);
            float distancia = limites.extents.x + 0.16f;
            return Physics2D.Raycast(origen, Vector2.right * lado, distancia, capaSuelo).collider != null;
        }

        private Bounds ObtenerLimitesColisionadores()
        {
            Bounds limites = colisionadores[0].bounds;
            for (int i = 1; i < colisionadores.Length; i++)
                limites.Encapsulate(colisionadores[i].bounds);
            return limites;
        }

        public void Atacar()
        {
            Vector2 centroAtaque = (Vector2)transform.position + Vector2.right * direccion * 0.9f;
            Collider2D[] objetivos = Physics2D.OverlapCircleAll(
                centroAtaque, radioAtaque, capaEnemigos);
            HashSet<JefeSlime> jefesAlcanzados = new HashSet<JefeSlime>();

            foreach (Collider2D objetivo in objetivos)
            {
                Enemigo enemigo = objetivo.GetComponent<Enemigo>();
                if (enemigo != null)
                    enemigo.RecibirDano(danoAtaque);
                else
                {
                    JefeSlime jefe = objetivo.GetComponentInParent<JefeSlime>();
                    if (jefe != null && jefesAlcanzados.Add(jefe))
                        jefe.RecibirDano(Mathf.Max(1, danoAtaque));
                }
            }

            // El jefe puede estar en la capa equivocada en una escena antigua;
            // su golpe se comprueba también por proximidad sin depender de capas.
            Collider2D[] colisionesCercanas = Physics2D.OverlapCircleAll(centroAtaque, radioAtaque);
            foreach (Collider2D colision in colisionesCercanas)
            {
                JefeSlime jefe = colision.GetComponentInParent<JefeSlime>();
                if (jefe != null && jefesAlcanzados.Add(jefe))
                    jefe.RecibirDano(Mathf.Max(1, danoAtaque));
            }

            JefeSlime jefeActivo = FindObjectOfType<JefeSlime>();
            if (jefeActivo != null && jefeActivo.gameObject.activeInHierarchy &&
                !jefesAlcanzados.Contains(jefeActivo))
            {
                Collider2D colisionJefe = jefeActivo.GetComponentInChildren<Collider2D>();
                float alcanceDirecto = Mathf.Max(2.25f, radioAtaque + 1.25f);
                bool dentroDelAlcance = Vector2.Distance(jefeActivo.transform.position, centroAtaque)
                    <= alcanceDirecto;
                if (!dentroDelAlcance && colisionJefe != null)
                    dentroDelAlcance = Vector2.Distance(
                        colisionJefe.ClosestPoint(centroAtaque), centroAtaque) <= radioAtaque;
                if (dentroDelAlcance)
                    jefeActivo.RecibirDano(Mathf.Max(1, danoAtaque));
            }

            if (imagenAtaque != null)
                StartCoroutine(MostrarPocion());
            AudioBosque.Instancia?.SonidoAtaque();
            RegistrarAccion("Atacar");
        }

        private IEnumerator MostrarPocion()
        {
            GameObject objeto = new GameObject("Pocion de ataque");
            objeto.transform.position = transform.position + new Vector3(direccion * 0.7f, 0.35f, -0.1f);
            objeto.transform.localScale = Vector3.one * 0.45f;
            SpriteRenderer dibujo = objeto.AddComponent<SpriteRenderer>();
            dibujo.sprite = imagenAtaque;
            dibujo.sortingOrder = 3;

            float tiempo = 0f;
            const float duracion = 0.35f;
            while (tiempo < duracion)
            {
                objeto.transform.position += Vector3.right * direccion * 7f * Time.deltaTime;
                objeto.transform.Rotate(0f, 0f, -720f * Time.deltaTime);
                tiempo += Time.deltaTime;
                yield return null;
            }

            Destroy(objeto);
        }

        public void RecibirDano(int cantidad)
        {
            if (reinicioEnCurso || cantidad <= 0) return;
            vidaActual = Mathf.Clamp(vidaActual - cantidad, 0, vidaMaxima);
            NotificarVidaActualizada();
            proximaRegeneracion = Time.time + 5f;
            AudioBosque.Instancia?.SonidoDano();
            RegistrarAccion("Recibir daño");

            if (vidaActual <= 0 && !reinicioEnCurso)
            {
                reinicioEnCurso = true;
                ActivarControles(false);
                GameManager.Instancia?.TerminarPorDerrota();
                Time.timeScale = 0f;
                StartCoroutine(ReiniciarNivelTrasDerrota());
            }
        }

        private IEnumerator ReiniciarNivelTrasDerrota()
        {
            yield return new WaitForSecondsRealtime(2.5f);
            Time.timeScale = 1f;
            // La escena vuelve a crear al jugador en el inicio; también restauramos
            // explícitamente el punto de aparición antes de solicitar la recarga.
            rb.velocity = Vector2.zero;
            rb.angularVelocity = 0f;
            transform.SetPositionAndRotation(posicionInicial, rotacionInicial);
            RecargarEscenaActual();
        }

        public static void RecargarEscenaActual()
        {
            Scene escena = SceneManager.GetActiveScene();
            if (escena.name == "nivel 2" && escena.buildIndex < 0)
            {
#if UNITY_EDITOR
                UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(
                    "Assets/Scenes/nivel 2.unity",
                    new LoadSceneParameters(LoadSceneMode.Single));
                return;
#else
                SceneManager.LoadScene("nivel 2");
                return;
#endif
            }

            if (escena.buildIndex >= 0)
                SceneManager.LoadScene(escena.buildIndex);
            else if (!string.IsNullOrEmpty(escena.name))
                SceneManager.LoadScene(escena.name);
        }

        public void Curar(int cantidad)
        {
            if (cantidad <= 0) return;
            int vidaAnterior = vidaActual;
            vidaActual = Mathf.Clamp(vidaActual + cantidad, 0, vidaMaxima);
            if (vidaActual != vidaAnterior) NotificarVidaActualizada();
        }

        private void NotificarVidaActualizada()
        {
            VidaActualizada?.Invoke(vidaActual, vidaMaxima);
        }

        private void RegenerarVida()
        {
            if (vidaActual >= vidaMaxima || Time.time < proximaRegeneracion) return;
            Curar(10);
            proximaRegeneracion = Time.time + 5f;
        }

        private void ActualizarColisionadoresAgachado()
        {
            if (colisionAgachada == Agachado) return;
            colisionAgachada = Agachado;

            for (int i = 0; i < colisionadores.Length; i++)
            {
                if (Agachado)
                {
                    float alturaNueva = tamanosNormales[i].y * 0.55f;
                    colisionadores[i].size = new Vector2(tamanosNormales[i].x, alturaNueva);
                    colisionadores[i].offset = offsetsNormales[i] + Vector2.down *
                        ((tamanosNormales[i].y - alturaNueva) * 0.5f);
                }
                else
                {
                    colisionadores[i].size = tamanosNormales[i];
                    colisionadores[i].offset = offsetsNormales[i];
                }
            }
        }

        public void ActivarControles(bool activar)
        {
            controlesActivos = activar;
            if (!activar && rb != null)
                rb.velocity = Vector2.zero;
        }

        private void RegistrarAccion(string accion)
        {
            if (GameManager.Instancia != null)
                GameManager.Instancia.RegistrarAccion(accion);
        }

        private void OnDrawGizmosSelected()
        {
            if (puntoAtaque == null) return;
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(puntoAtaque.position, radioAtaque);
        }
    }
}

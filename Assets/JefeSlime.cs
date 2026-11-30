using UnityEngine;

namespace ForestOfCurses
{
    /// <summary>Vida, barra de vida y daño de contacto del jefe slime.</summary>
    [RequireComponent(typeof(Collider2D), typeof(SpriteRenderer), typeof(Rigidbody2D))]
    public class JefeSlime : MonoBehaviour
    {
        [Header("Combate")]
        public int danoContacto = 18;
        public int danoProyectil = 10;
        public float velocidadMovimiento = 3.5f;
        public float fuerzaSalto = 12f;
        public float radioDeteccion = 80f;
        [Tooltip("Distancia máxima horizontal que el jefe puede alejarse de su plataforma inicial.")]
        public float limiteHorizontal = 2f;
        public float distanciaAtaque = 8f;
        public float intervaloAtaque = 1.8f;

        private GameManager gestor;
        private Jugador objetivo;
        private Jugador jugadorConColisionIgnorada;
        private Rigidbody2D cuerpo;
        private Collider2D colision;
        private int vidaMaxima;
        private int vida;
        private float proximoDano;
        private float proximoAtaque;
        private float proximoSalto;
        private Vector3 posicionInicial;
        private bool derrotado;
        private SpriteRenderer rellenoVida;
        private SpriteRenderer dibujo;
        private TextMesh textoNombre;
        private static Sprite spriteBarraVida;
        public bool Derrotado => derrotado;
        public int VidaActual => vida;

        public void Configurar(GameManager gameManager, int saludMaxima)
        {
            gestor = gameManager != null ? gameManager : GameManager.Instancia;
            vidaMaxima = Mathf.Max(1, saludMaxima);
            vida = vidaMaxima;
            derrotado = false;
            proximoDano = 0f;
            proximoAtaque = 0f;
            dibujo = GetComponent<SpriteRenderer>();
            if (dibujo != null)
            {
                dibujo.enabled = true;
                dibujo.color = Color.white;
            }
            InicializarFisica();
            CrearBarraVida();
        }

        public void PrepararVistaDeEdicion()
        {
            if (vidaMaxima <= 0) vidaMaxima = 40;
            if (vida <= 0) vida = vidaMaxima;
            dibujo = GetComponent<SpriteRenderer>();
            CrearBarraVida();
        }

        private void Awake()
        {
            dibujo = GetComponent<SpriteRenderer>();
            InicializarFisica();
        }

        private void Start()
        {
            if (gestor == null) gestor = GameManager.Instancia;
            objetivo = FindObjectOfType<Jugador>();
            posicionInicial = transform.position;
            IgnorarEmpujeDelJugador();
        }

        private void FixedUpdate()
        {
            if (derrotado || cuerpo == null || !Application.isPlaying) return;
            if (objetivo == null)
            {
                objetivo = FindObjectOfType<Jugador>();
                IgnorarEmpujeDelJugador();
            }
            if (objetivo == null) return;

            Vector2 diferencia = (Vector2)objetivo.transform.position - cuerpo.position;
            float distancia = diferencia.magnitude;
            HacerDanoSiTocaAlJugador();

            if (distancia > radioDeteccion)
            {
                Patrullar();
                return;
            }

            float limite = Mathf.Max(1f, limiteHorizontal);
            float bordeIzquierdo = posicionInicial.x - limite;
            float bordeDerecho = posicionInicial.x + limite;
            float objetivoX = Mathf.Clamp(objetivo.transform.position.x, bordeIzquierdo, bordeDerecho);
            float diferenciaX = objetivoX - cuerpo.position.x;
            float velocidadX = Mathf.Abs(diferenciaX) > 0.25f
                ? Mathf.Sign(diferenciaX) * velocidadMovimiento
                : 0f;
            if (cuerpo.position.x <= bordeIzquierdo && velocidadX < 0f) velocidadX = 0f;
            if (cuerpo.position.x >= bordeDerecho && velocidadX > 0f) velocidadX = 0f;
            if (Mathf.Abs(velocidadX) > 0.01f && !TieneSueloDelante(Mathf.Sign(velocidadX)))
                velocidadX = 0f;
            cuerpo.velocity = new Vector2(velocidadX, cuerpo.velocity.y);

            if (objetivo.transform.position.y > transform.position.y + 1.2f &&
                Time.time >= proximoSalto && EstaEnSuelo())
            {
                cuerpo.velocity = new Vector2(cuerpo.velocity.x, fuerzaSalto);
                proximoSalto = Time.time + 0.9f;
            }

            if (distancia <= distanciaAtaque && Time.time >= proximoAtaque)
                LanzarAtaque(diferencia.normalized);
        }

        private void HacerDanoSiTocaAlJugador()
        {
            if (objetivo == null || colision == null || Time.time < proximoDano) return;
            Collider2D[] colisionesJugador = objetivo.GetComponentsInChildren<Collider2D>();
            Bounds limitesJefe = colision.bounds;
            foreach (Collider2D colisionJugador in colisionesJugador)
            {
                if (colisionJugador == null || !colisionJugador.enabled ||
                    !limitesJefe.Intersects(colisionJugador.bounds)) continue;
                objetivo.RecibirDano(danoContacto);
                proximoDano = Time.time + 1.1f;
                return;
            }
        }

        public void RecibirDano(int cantidad)
        {
            if (derrotado || cantidad <= 0) return;
            if (vidaMaxima <= 0)
            {
                vidaMaxima = 6;
                vida = vidaMaxima;
            }
            vida = Mathf.Max(0, vida - cantidad);
            ActualizarBarraVida();
            ActualizarTextoVida();
            if (dibujo != null)
                dibujo.color = vida % 2 == 0 ? new Color(1f, 0.72f, 0.82f) : Color.white;

            if (vida > 0) return;
            derrotado = true;
            GameManager administrador = GameManager.Instancia != null
                ? GameManager.Instancia
                : gestor;
            if (administrador != null)
                administrador.JefeDerrotado(this);
            else
                gameObject.SetActive(false);
        }

        private void CrearBarraVida()
        {
            float altura = dibujo != null && dibujo.sprite != null
                ? dibujo.sprite.bounds.size.y
                : 2f;
            Transform fondoExistente = transform.Find("Fondo de vida del jefe");
            if (fondoExistente != null)
            {
                Transform rellenoExistente = fondoExistente.Find("Vida del jefe");
                if (rellenoExistente != null)
                {
                    SpriteRenderer rendererFondoExistente = fondoExistente.GetComponent<SpriteRenderer>();
                    if (rendererFondoExistente == null)
                        rendererFondoExistente = fondoExistente.gameObject.AddComponent<SpriteRenderer>();
                    rellenoVida = rellenoExistente.GetComponent<SpriteRenderer>();
                    if (rellenoVida == null) rellenoVida = rellenoExistente.gameObject.AddComponent<SpriteRenderer>();
                    rendererFondoExistente.sprite = ObtenerSpriteBarraVida();
                    rendererFondoExistente.color = new Color(0.08f, 0.04f, 0.1f);
                    rendererFondoExistente.sortingOrder = 5;
                    rellenoVida.sprite = ObtenerSpriteBarraVida();
                    rellenoVida.color = new Color(1f, 0.12f, 0.42f);
                    rellenoVida.sortingOrder = 6;
                    fondoExistente.localPosition = new Vector3(0f, altura + 0.18f, -0.1f);
                    fondoExistente.localScale = new Vector3(1.6f, 0.16f, 1f);
                    ActualizarBarraVida();
                    CrearNombreJefe(altura);
                    return;
                }
            }

            GameObject fondoBarra = new GameObject("Fondo de vida del jefe");
            fondoBarra.transform.SetParent(transform, false);
            fondoBarra.transform.localPosition = new Vector3(0f, altura + 0.18f, -0.1f);
            fondoBarra.transform.localScale = new Vector3(1.6f, 0.16f, 1f);
            SpriteRenderer fondo = fondoBarra.AddComponent<SpriteRenderer>();
            fondo.sprite = ObtenerSpriteBarraVida();
            fondo.color = new Color(0.08f, 0.04f, 0.1f);
            fondo.sortingOrder = 5;

            GameObject relleno = new GameObject("Vida del jefe");
            relleno.transform.SetParent(fondoBarra.transform, false);
            relleno.transform.localPosition = new Vector3(0f, 0f, -0.1f);
            relleno.transform.localScale = new Vector3(1.5f, 0.55f, 1f);
            rellenoVida = relleno.AddComponent<SpriteRenderer>();
            rellenoVida.sprite = ObtenerSpriteBarraVida();
            rellenoVida.color = new Color(1f, 0.12f, 0.42f);
            rellenoVida.sortingOrder = 6;
            ActualizarBarraVida();
            CrearNombreJefe(altura);
        }

        private void ActualizarBarraVida()
        {
            if (rellenoVida == null) return;
            float proporcion = Mathf.Clamp01((float)vida / Mathf.Max(1, vidaMaxima));
            float ancho = 0.9f * proporcion;
            rellenoVida.transform.localScale = new Vector3(ancho, 0.55f, 1f);
            // Mantén el extremo izquierdo fijo mientras la barra se vacía.
            rellenoVida.transform.localPosition = new Vector3((ancho - 1f) * 0.5f, 0f, -0.1f);
        }

        private static Sprite ObtenerSpriteBarraVida()
        {
            if (spriteBarraVida != null) return spriteBarraVida;
            Texture2D textura = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            textura.name = "Pixel de barra del jefe";
            textura.SetPixel(0, 0, Color.white);
            textura.Apply();
            spriteBarraVida = Sprite.Create(textura, new Rect(0, 0, 1, 1),
                new Vector2(0.5f, 0.5f), 1f);
            return spriteBarraVida;
        }

        private void CrearNombreJefe(float altura)
        {
            Transform nombreExistente = transform.Find("Nombre del jefe");
            GameObject nombreObjeto = nombreExistente != null
                ? nombreExistente.gameObject
                : new GameObject("Nombre del jefe");
            nombreObjeto.transform.SetParent(transform, false);
            nombreObjeto.transform.localPosition = new Vector3(0f, altura + 0.55f, -0.25f);

            textoNombre = nombreObjeto.GetComponent<TextMesh>();
            if (textoNombre == null) textoNombre = nombreObjeto.AddComponent<TextMesh>();
            textoNombre.anchor = TextAnchor.MiddleCenter;
            textoNombre.alignment = TextAlignment.Center;
            textoNombre.fontSize = 48;
            textoNombre.characterSize = 0.1f;
            textoNombre.color = new Color(1f, 0.9f, 0.32f);
            textoNombre.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            ActualizarTextoVida();
            MeshRenderer malla = nombreObjeto.GetComponent<MeshRenderer>();
            if (malla != null) malla.sortingOrder = 7;
        }

        private void ActualizarTextoVida()
        {
            if (textoNombre != null)
            {
                string nombreJefe = string.IsNullOrWhiteSpace(gameObject.name)
                    ? "JEFE"
                    : gameObject.name.ToUpperInvariant();
                textoNombre.text = nombreJefe + " " + Mathf.Max(0, vida) + "/" + Mathf.Max(1, vidaMaxima);
            }
        }

        private void InicializarFisica()
        {
            cuerpo = GetComponent<Rigidbody2D>();
            if (cuerpo == null) cuerpo = gameObject.AddComponent<Rigidbody2D>();
            cuerpo.bodyType = RigidbodyType2D.Dynamic;
            cuerpo.gravityScale = 4f;
            cuerpo.simulated = true;
            cuerpo.mass = 5f;
            cuerpo.constraints = RigidbodyConstraints2D.FreezeRotation;
            cuerpo.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            cuerpo.interpolation = RigidbodyInterpolation2D.Interpolate;
            cuerpo.velocity = Vector2.zero;

            colision = GetComponent<Collider2D>();
            if (colision != null)
            {
                colision.enabled = true;
                colision.isTrigger = false;
            }
        }

        private bool EstaEnSuelo()
        {
            if (colision == null) return false;
            int capaSuelo = LayerMask.GetMask("Ground");
            if (capaSuelo == 0) return false;
            Bounds limites = colision.bounds;
            Vector2 pies = new Vector2(limites.center.x, limites.min.y - 0.03f);
            Vector2 tamano = new Vector2(Mathf.Max(0.25f, limites.size.x * 0.75f), 0.18f);
            return Physics2D.OverlapBox(pies, tamano, 0f, capaSuelo) != null;
        }

        private bool TieneSueloDelante(float direccion)
        {
            int capaSuelo = LayerMask.GetMask("Ground");
            if (colision == null || capaSuelo == 0) return true;
            Bounds limites = colision.bounds;
            Vector2 origen = new Vector2(
                limites.center.x + direccion * (limites.extents.x + 0.12f),
                limites.min.y + 0.04f);
            return Physics2D.Raycast(origen, Vector2.down, 0.8f, capaSuelo).collider != null;
        }

        private void Patrullar()
        {
            float limite = Mathf.Max(1f, limiteHorizontal);
            float desplazamiento = Mathf.Sin(Time.time * 0.8f) * Mathf.Min(1.2f, limite);
            float destinoX = Mathf.Clamp(posicionInicial.x + desplazamiento,
                posicionInicial.x - limite, posicionInicial.x + limite);
            float velocidadX = Mathf.Abs(destinoX - cuerpo.position.x) > 0.2f
                ? Mathf.Sign(destinoX - cuerpo.position.x) * velocidadMovimiento * 0.55f
                : 0f;
            if (Mathf.Abs(velocidadX) > 0.01f && !TieneSueloDelante(Mathf.Sign(velocidadX)))
                velocidadX = 0f;
            cuerpo.velocity = new Vector2(velocidadX, cuerpo.velocity.y);
        }

        private void LanzarAtaque(Vector2 direccion)
        {
            if (direccion.sqrMagnitude < 0.01f) direccion = Vector2.left;
            proximoAtaque = Time.time + intervaloAtaque;

            GameObject proyectil = new GameObject("Bola del jefe slime");
            proyectil.layer = LayerMask.NameToLayer("Enemigo");
            proyectil.transform.position = transform.position + (Vector3)(direccion * 1.1f);
            proyectil.transform.localScale = Vector3.one * 0.85f;
            SpriteRenderer dibujoProyectil = proyectil.AddComponent<SpriteRenderer>();
            dibujoProyectil.sprite = ObtenerSpriteSolido();
            dibujoProyectil.color = new Color(0.55f, 1f, 0.08f);
            dibujoProyectil.sortingOrder = 8;

            CircleCollider2D zona = proyectil.AddComponent<CircleCollider2D>();
            zona.isTrigger = true;
            zona.radius = 0.5f;
            AtaqueEnemigo ataque = proyectil.AddComponent<AtaqueEnemigo>();
            ataque.Configurar(direccion, 7f, danoProyectil, 3f);
        }

        private void IgnorarEmpujeDelJugador()
        {
            if (objetivo == null || objetivo == jugadorConColisionIgnorada) return;
            Collider2D[] colisionesJefe = GetComponentsInChildren<Collider2D>();
            Collider2D[] colisionesJugador = objetivo.GetComponentsInChildren<Collider2D>();
            foreach (Collider2D colisionJefe in colisionesJefe)
                foreach (Collider2D colisionJugador in colisionesJugador)
                    if (colisionJefe != null && colisionJugador != null)
                        Physics2D.IgnoreCollision(colisionJefe, colisionJugador, true);
            jugadorConColisionIgnorada = objetivo;
        }

        private static Sprite spriteSolido;
        private static Sprite ObtenerSpriteSolido()
        {
            if (spriteSolido != null) return spriteSolido;
            spriteSolido = Resources.Load<Sprite>("PixelBlanco");
            if (spriteSolido != null) return spriteSolido;
            Texture2D textura = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            textura.SetPixel(0, 0, Color.white);
            textura.Apply();
            spriteSolido = Sprite.Create(textura, new Rect(0, 0, 1, 1),
                new Vector2(0.5f, 0.5f), 1f);
            return spriteSolido;
        }
    }
}

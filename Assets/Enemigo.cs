using UnityEngine;

namespace ForestOfCurses
{
    // Demonio del bosque: vuela y solo persigue al jugador cuando se acerca.
    public class Enemigo : MonoBehaviour
    {
        public int identificador = 1;
        public int vida = 6;
        public int danoContacto = 8;
        public float distanciaPatrulla = 5f;
        public float velocidad = 2f;
        public float rangoPersecucion = 7f;
        [Header("Detección y zona")]
        [Min(0.5f)] public float radioDeteccion = 8f;
        [Min(1f)] public float radioTerritorio = 5f;
        [Min(0f)] public float separacionVoladores = 2.2f;
        public float distanciaAtaque = 0.75f;
        [Range(30f, 180f)] public float anguloVision = 90f;
        public LayerMask capaObstaculos = 1 << 3;
        public bool perseguirSiempre;
        public bool volador = true;
        public float velocidadVuelo = 1.2f;
        public float amplitudVuelo = 0.45f;
        public int danoAtaque = 8;
        public float intervaloAtaque = 2.2f;

        private Vector3 posicionInicial;
        private int direccion = 1;
        private bool derrotado;
        private Jugador objetivo;
        private float proximoDano;
        private float proximoSalto;
        private float faseVuelo;
        protected float proximoAtaque;
        protected Jugador Objetivo { get { return objetivo; } }
        private Rigidbody2D rb;
        private BoxCollider2D colision;
        private Collider2D[] colisionesJugador;

        protected virtual void ConfigurarTipo() { }

        protected virtual void Start()
        {
            posicionInicial = transform.position;
            faseVuelo = Random.Range(0f, Mathf.PI * 2f);

            rb = GetComponent<Rigidbody2D>();
            if (rb == null) rb = gameObject.AddComponent<Rigidbody2D>();
            rb.bodyType = volador ? RigidbodyType2D.Kinematic : RigidbodyType2D.Dynamic;
            rb.gravityScale = volador ? 0f : 4.5f;
            rb.freezeRotation = true;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            if (!volador)
            {
                rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
                rb.velocity = Vector2.zero;
            }

            colision = GetComponent<BoxCollider2D>();
            if (colision == null) colision = gameObject.AddComponent<BoxCollider2D>();
            colision.isTrigger = volador;

            ResolverObjetivo();

            GameManager.Instancia?.RegistrarEnemigo(this);
        }

        private void FixedUpdate()
        {
            if (derrotado || rb == null) return;
            if (objetivo == null) ResolverObjetivo();
            if (objetivo == null) return;

            bool persiguiendo = EstaEnCampoVision();
            if (volador)
            {
                if (persiguiendo) PerseguirVolando();
                else PatrullarVolando();
            }
            else if (persiguiendo)
            {
                float diferenciaX = objetivo.transform.position.x - transform.position.x;
                direccion = diferenciaX < 0f ? -1 : 1;
                bool jugadorMasAlto = objetivo.transform.position.y > transform.position.y + 0.75f;
                if (Mathf.Abs(diferenciaX) > distanciaAtaque || jugadorMasAlto)
                {
                    float velocidadSeguimiento = jugadorMasAlto ? Mathf.Max(velocidad, 4.5f) : velocidad;
                    bool dentroDeZona = Mathf.Abs(transform.position.x - posicionInicial.x) < radioTerritorio;
                    if (dentroDeZona && PuedeAvanzarEnPlataforma(direccion))
                        rb.velocity = new Vector2(direccion * velocidadSeguimiento, rb.velocity.y);
                    else
                        rb.velocity = new Vector2(0f, rb.velocity.y);
                }
                else
                    rb.velocity = new Vector2(0f, rb.velocity.y);

                IntentarSaltar(jugadorMasAlto && Mathf.Abs(transform.position.x - posicionInicial.x) < radioTerritorio);
            }
            else
            {
                PatrullarRuta();
                IntentarSaltar(false);
            }

            HacerDanoSiEstaCerca();
            if (persiguiendo) IntentarAtaqueEspecial();
            SpriteRenderer dibujo = GetComponent<SpriteRenderer>();
            if (dibujo != null) dibujo.flipX = direccion < 0;
        }

        private void ResolverObjetivo()
        {
            Jugador nuevoObjetivo = FindObjectOfType<Jugador>();
            if (nuevoObjetivo == null) return;

            objetivo = nuevoObjetivo;
            colisionesJugador = objetivo.GetComponentsInChildren<Collider2D>();
            if (colision == null) colision = GetComponent<BoxCollider2D>();
            if (colision == null) return;

            foreach (Collider2D colisionJugador in colisionesJugador)
                if (colisionJugador != null)
                    Physics2D.IgnoreCollision(colision, colisionJugador, true);
        }

        private bool EstaEnCampoVision()
        {
            if (objetivo == null) return false;
            Vector2 haciaJugador = (Vector2)objetivo.transform.position - rb.position;
            float distancia = haciaJugador.magnitude;
            if (distancia > radioDeteccion) return false;
            if (!perseguirSiempre)
            {
                if (distancia > rangoPersecucion) return false;
                if (distancia > distanciaAtaque + 0.5f &&
                    Vector2.Angle(Vector2.right * direccion, haciaJugador) > anguloVision * 0.5f)
                    return false;

                if (!volador && capaObstaculos.value != 0 && Physics2D.Raycast(
                    rb.position, haciaJugador.normalized, distancia, capaObstaculos).collider != null)
                    return false;
            }

            return true;
        }

        private void PerseguirVolando()
        {
            Vector2 destino = objetivo.transform.position;
            Vector2 desdeInicio = destino - (Vector2)posicionInicial;
            if (desdeInicio.magnitude > radioTerritorio)
                destino = (Vector2)posicionInicial + desdeInicio.normalized * radioTerritorio;

            destino = SepararDeOtrosVoladores(destino);
            Vector2 diferencia = destino - rb.position;
            if (diferencia.x != 0f) direccion = diferencia.x < 0f ? -1 : 1;
            if (diferencia.magnitude <= distanciaAtaque) return;

            rb.MovePosition(Vector2.MoveTowards(rb.position, destino,
                velocidad * velocidadVuelo * Time.fixedDeltaTime));
        }

        private void PatrullarVolando()
        {
            float distanciaRuta = Mathf.Min(distanciaPatrulla, radioTerritorio);
            float limiteIzquierdo = posicionInicial.x - distanciaRuta;
            float limiteDerecho = posicionInicial.x + distanciaRuta;
            if (rb.position.x >= limiteDerecho) direccion = -1;
            else if (rb.position.x <= limiteIzquierdo) direccion = 1;

            float destinoX = direccion < 0 ? limiteIzquierdo : limiteDerecho;
            float destinoY = posicionInicial.y + Mathf.Sin(Time.time * velocidadVuelo + faseVuelo) * amplitudVuelo;
            rb.MovePosition(Vector2.MoveTowards(rb.position, new Vector2(destinoX, destinoY),
                velocidad * Time.fixedDeltaTime));
        }

        private void PatrullarRuta()
        {
            float distanciaRuta = Mathf.Min(distanciaPatrulla, radioTerritorio);
            float limiteIzquierdo = posicionInicial.x - distanciaRuta;
            float limiteDerecho = posicionInicial.x + distanciaRuta;
            if (rb.position.x >= limiteDerecho) direccion = -1;
            else if (rb.position.x <= limiteIzquierdo) direccion = 1;

            if (!PuedeAvanzarEnPlataforma(direccion))
            {
                direccion *= -1;
                if (!PuedeAvanzarEnPlataforma(direccion))
                {
                    rb.velocity = new Vector2(0f, rb.velocity.y);
                    return;
                }
            }

            rb.velocity = new Vector2(direccion * velocidad, rb.velocity.y);
        }

        private bool PuedeAvanzarEnPlataforma(int direccionMovimiento)
        {
            if (colision == null || capaObstaculos.value == 0) return true;
            Bounds limites = colision.bounds;
            Vector2 origen = new Vector2(
                limites.center.x + direccionMovimiento * (limites.extents.x + 0.12f),
                limites.min.y + 0.18f);
            return Physics2D.Raycast(origen, Vector2.down, 1.2f, capaObstaculos).collider != null;
        }

        private Vector2 SepararDeOtrosVoladores(Vector2 destino)
        {
            if (separacionVoladores <= 0f) return destino;

            Vector2 separacion = Vector2.zero;
            Collider2D[] cercanos = Physics2D.OverlapCircleAll(rb.position, separacionVoladores,
                LayerMask.GetMask("Enemigo"));
            foreach (Collider2D cercano in cercanos)
            {
                Enemigo otro = cercano.GetComponent<Enemigo>();
                if (otro == null || otro == this || !otro.volador) continue;

                Vector2 alejamiento = rb.position - (Vector2)otro.transform.position;
                float distancia = alejamiento.magnitude;
                if (distancia > 0.001f)
                    separacion += alejamiento.normalized * (separacionVoladores - distancia);
            }

            Vector2 ajustado = destino + separacion;
            Vector2 desdeInicio = ajustado - (Vector2)posicionInicial;
            if (desdeInicio.magnitude > radioTerritorio)
                ajustado = (Vector2)posicionInicial + desdeInicio.normalized * radioTerritorio;
            return ajustado;
        }

        private void IntentarSaltar(bool jugadorMasAlto)
        {
            if (Time.time < proximoSalto || !EstaEnSuelo()) return;

            Vector2 origen = rb.position + Vector2.up * 0.2f;
            bool hayObstaculo = Physics2D.Raycast(origen, Vector2.right * direccion,
                0.85f, capaObstaculos).collider != null;
            if (!jugadorMasAlto && !hayObstaculo) return;

            rb.velocity = new Vector2(rb.velocity.x, 13.5f);
            proximoSalto = Time.time + 0.45f;
        }

        private bool EstaEnSuelo()
        {
            if (colision == null || capaObstaculos.value == 0) return false;
            Bounds limites = colision.bounds;
            Vector2 zonaPies = new Vector2(limites.center.x, limites.min.y - 0.035f);
            Vector2 tamano = new Vector2(Mathf.Max(0.2f, limites.size.x * 0.55f), 0.12f);
            return Physics2D.OverlapBox(zonaPies, tamano, 0f, capaObstaculos) != null;
        }

        private void HacerDanoSiEstaCerca()
        {
            if (objetivo == null || colision == null || colisionesJugador == null ||
                Time.time < proximoDano) return;

            Bounds limitesEnemigo = colision.bounds;
            foreach (Collider2D colisionJugador in colisionesJugador)
            {
                if (colisionJugador == null || !colisionJugador.enabled) continue;
                bool enContacto = limitesEnemigo.Intersects(colisionJugador.bounds);
                if (!enContacto)
                {
                    Vector2 puntoEnemigo = colision.ClosestPoint(colisionJugador.bounds.center);
                    Vector2 puntoJugador = colisionJugador.ClosestPoint(puntoEnemigo);
                    float alcanceGolpe = Mathf.Max(0.18f, distanciaAtaque * 0.55f);
                    enContacto = Vector2.Distance(puntoEnemigo, puntoJugador) <= alcanceGolpe;
                }
                if (!enContacto) continue;

                objetivo.RecibirDano(danoContacto);
                proximoDano = Time.time + 1f;
                return;
            }
        }

        protected virtual void IntentarAtaqueEspecial()
        {
            if (objetivo == null || Time.time < proximoAtaque ||
                Vector2.Distance(transform.position, objetivo.transform.position) > rangoPersecucion * 0.8f) return;
            proximoAtaque = Time.time + intervaloAtaque;
            Vector2 direccionAtaque = ((Vector2)objetivo.transform.position - (Vector2)transform.position).normalized;
            CrearProyectil(direccionAtaque, new Color(0.75f, 0.15f, 0.85f), 7f, 0.32f, 0.4f);
        }

        protected void CrearProyectil(Vector2 direccionAtaque, Color color, float rapidez, float escala, float duracion)
        {
            GameObject ataque = new GameObject("Ataque visible de " + name);
            ataque.transform.position = transform.position + (Vector3)(direccionAtaque * 0.8f);
            ataque.transform.localScale = Vector3.one * escala;
            SpriteRenderer dibujo = ataque.AddComponent<SpriteRenderer>();
            dibujo.sprite = ObtenerSpriteAtaque();
            dibujo.color = color;
            dibujo.sortingOrder = 5;
            CircleCollider2D zona = ataque.AddComponent<CircleCollider2D>();
            zona.isTrigger = true;
            AtaqueEnemigo proyectil = ataque.AddComponent<AtaqueEnemigo>();
            proyectil.Configurar(direccionAtaque, rapidez, danoAtaque, duracion);
        }

        private static Sprite spriteAtaque;
        private static Sprite ObtenerSpriteAtaque()
        {
            if (spriteAtaque != null) return spriteAtaque;
            Texture2D textura = new Texture2D(16, 16, TextureFormat.RGBA32, false);
            textura.filterMode = FilterMode.Point;
            Color32[] pixeles = new Color32[256];
            for (int y = 0; y < 16; y++)
            for (int x = 0; x < 16; x++)
            {
                float dx = x - 7.5f, dy = y - 7.5f;
                if (dx * dx + dy * dy < 55f) pixeles[y * 16 + x] = Color.white;
            }
            textura.SetPixels32(pixeles);
            textura.Apply();
            spriteAtaque = Sprite.Create(textura, new Rect(0, 0, 16, 16), new Vector2(0.5f, 0.5f), 16f);
            return spriteAtaque;
        }

        public void RecibirDano(int cantidad)
        {
            if (derrotado) return;

            vida -= cantidad;
            if (vida <= 0)
            {
                derrotado = true;
                GameManager.Instancia?.EnemigoDerrotado(this);
                Destroy(gameObject);
            }
        }

        private void OnTriggerEnter2D(Collider2D other) { HacerDano(other); }
        private void OnTriggerStay2D(Collider2D other) { HacerDano(other); }
        private void OnCollisionEnter2D(Collision2D collision) { HacerDano(collision.collider); }
        private void OnCollisionStay2D(Collision2D collision) { HacerDano(collision.collider); }

        private void HacerDano(Collider2D other)
        {
            Jugador jugador = other.GetComponent<Jugador>();
            if (jugador == null || derrotado || Time.time < proximoDano) return;
            jugador.RecibirDano(danoContacto);
            proximoDano = Time.time + 1f;
        }
    }
}

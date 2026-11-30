using UnityEngine;

namespace ForestOfCurses
{
    // Anima solo el dibujo; los colisionadores y el Rigidbody permanecen quietos.
    [RequireComponent(typeof(Jugador), typeof(Rigidbody2D))]
    public class JugadorAnimacion : MonoBehaviour
    {
        [SerializeField] private KeyCode teclaAtaque = KeyCode.J;
        [SerializeField] private float duracionAtaque = 0.24f;

        private Rigidbody2D cuerpo;
        private Jugador jugador;
        private SpriteRenderer dibujo;
        private Transform visual;
        private float tiempoAtaque;
        private int direccion = 1;
        private bool estabaEnAire;

        private void Awake()
        {
            cuerpo = GetComponent<Rigidbody2D>();
            jugador = GetComponent<Jugador>();
            SpriteRenderer original = GetComponent<SpriteRenderer>();
            if (original == null || original.sprite == null) return;

            GameObject objetoVisual = new GameObject("Dibujo animado");
            visual = objetoVisual.transform;
            visual.SetParent(transform, false);
            dibujo = objetoVisual.AddComponent<SpriteRenderer>();
            dibujo.sprite = original.sprite;
            dibujo.color = original.color;
            dibujo.sharedMaterial = original.sharedMaterial;
            dibujo.sortingLayerID = original.sortingLayerID;
            dibujo.sortingOrder = original.sortingOrder;
            dibujo.maskInteraction = original.maskInteraction;
            original.enabled = false;
        }

        private void Update()
        {
            if (dibujo == null) return;

            if (Mathf.Abs(cuerpo.velocity.x) > 0.1f)
                direccion = cuerpo.velocity.x < 0f ? -1 : 1;
            dibujo.flipX = direccion < 0;

            if (Input.GetKeyDown(teclaAtaque))
                tiempoAtaque = duracionAtaque;
            tiempoAtaque = Mathf.Max(0f, tiempoAtaque - Time.deltaTime);

            bool enAire = Mathf.Abs(cuerpo.velocity.y) > 0.15f;
            float movimiento = Mathf.Abs(cuerpo.velocity.x);
            float paso = movimiento > 0.15f && !enAire
                ? Mathf.Sin(Time.time * 14f) * 0.045f
                : Mathf.Sin(Time.time * 2.5f) * 0.012f;
            float escalaY = jugador.Agachado ? 0.62f : enAire ? 1.08f : 1f;
            float inclinacion = enAire ? -direccion * 4f : 0f;
            float avanceAtaque = 0f;

            if (tiempoAtaque > 0f)
            {
                float progreso = 1f - tiempoAtaque / duracionAtaque;
                float golpe = Mathf.Sin(progreso * Mathf.PI);
                inclinacion += -direccion * 24f * golpe;
                avanceAtaque = direccion * 0.12f * golpe;
                escalaY -= 0.08f * golpe;
            }

            if (estabaEnAire && !enAire) paso -= 0.045f;
            estabaEnAire = enAire;
            visual.localPosition = new Vector3(avanceAtaque, paso, 0f);
            visual.localRotation = Quaternion.Euler(0f, 0f, inclinacion);
            visual.localScale = new Vector3(1f, escalaY, 1f);
        }
    }
}

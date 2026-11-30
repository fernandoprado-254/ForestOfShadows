using UnityEngine;

namespace ForestOfCurses
{
    /// <summary>Mueve una plataforma cinemática de un lado al otro de su recorrido.</summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlataformaMovil : MonoBehaviour
    {
        public float distanciaHorizontal = 4f;
        public float velocidad = 2f;

        private Rigidbody2D cuerpo;
        private Vector2 extremoIzquierdo;
        private Vector2 extremoDerecho;
        private Vector2 destino;

        private void Awake()
        {
            cuerpo = GetComponent<Rigidbody2D>();
            extremoIzquierdo = cuerpo.position + Vector2.left * distanciaHorizontal;
            extremoDerecho = cuerpo.position + Vector2.right * distanciaHorizontal;
            destino = extremoDerecho;
        }

        private void FixedUpdate()
        {
            cuerpo.MovePosition(Vector2.MoveTowards(
                cuerpo.position, destino, velocidad * Time.fixedDeltaTime));

            if (Vector2.Distance(cuerpo.position, destino) <= 0.04f)
                destino = destino == extremoDerecho ? extremoIzquierdo : extremoDerecho;
        }
    }
}

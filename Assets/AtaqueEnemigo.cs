using UnityEngine;

namespace ForestOfCurses
{
    /// <summary>Proyectil visible que avanza y daña al jugador al alcanzarlo.</summary>
    public class AtaqueEnemigo : MonoBehaviour
    {
        private Vector2 direccion;
        private float rapidez;
        private float vence;
        private int dano;

        public void Configurar(Vector2 rumbo, float velocidad, int cantidadDano, float duracion)
        {
            direccion = rumbo.normalized;
            rapidez = velocidad;
            dano = cantidadDano;
            vence = Time.time + duracion;
        }

        private void Update()
        {
            transform.position += (Vector3)(direccion * rapidez * Time.deltaTime);
            if (Time.time >= vence) Destroy(gameObject);
        }

        private void OnTriggerEnter2D(Collider2D otro)
        {
            Jugador jugador = otro.GetComponentInParent<Jugador>();
            if (jugador == null) return;
            jugador.RecibirDano(dano);
            Destroy(gameObject);
        }
    }
}

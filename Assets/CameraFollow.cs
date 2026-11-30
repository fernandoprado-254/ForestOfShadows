using UnityEngine;
using UnityEngine.SceneManagement;

namespace ForestOfCurses
{
    public class CameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform objetivo;
        [SerializeField] private Vector3 desplazamiento = new Vector3(0f, 1f, -10f);
        [SerializeField] private float suavidad = 0.15f;

        private Vector3 velocidadSuavizado;

        private void Awake()
        {
            ResolverJugador();
        }

        private void LateUpdate()
        {
            if (!EsJugador(objetivo)) ResolverJugador();
            if (objetivo == null) return;

            Vector3 posicionObjetivo = objetivo.position + desplazamiento;
            transform.position = Vector3.SmoothDamp(
                transform.position,
                posicionObjetivo,
                ref velocidadSuavizado,
                suavidad);
        }

        private void ResolverJugador()
        {
            Scene escenaCamara = gameObject.scene;
            Jugador[] jugadores = FindObjectsOfType<Jugador>();
            foreach (Jugador jugadorEnEscena in jugadores)
            {
                if (jugadorEnEscena != null && jugadorEnEscena.gameObject.scene == escenaCamara)
                {
                    objetivo = jugadorEnEscena.transform;
                    return;
                }
            }

            Jugador jugador = FindObjectOfType<Jugador>();
            objetivo = jugador != null ? jugador.transform : null;
        }

        private static bool EsJugador(Transform candidato)
        {
            return candidato != null && candidato.GetComponent<Jugador>() != null;
        }
    }
}

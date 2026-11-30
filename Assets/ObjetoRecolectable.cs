using UnityEngine;

namespace ForestOfCurses
{
    // Se coloca en el objeto llave o poción. El dibujo se asigna desde Unity.
    public class ObjetoRecolectable : MonoBehaviour
    {
        public enum TipoObjeto { Llave, Pocion, FragmentoLibro, ObjetoPersonalizado }

        public TipoObjeto tipo;
        public int curacion = 25;
        [Tooltip("Nombre del artículo en el inventario, para objetos personalizados.")]
        public string nombreInventario;

        private void OnTriggerEnter2D(Collider2D otro)
        {
            Jugador jugador = otro.GetComponentInParent<Jugador>();
            if (jugador == null) return;

            GameManager gestor = tipo == TipoObjeto.Llave
                ? GameManager.ObtenerOCrear()
                : GameManager.Instancia != null
                    ? GameManager.Instancia
                    : FindObjectOfType<GameManager>();

            if (gestor != null)
            {
                if (tipo == TipoObjeto.Llave)
                    gestor.RecogerLlave();
                else if (tipo == TipoObjeto.Pocion)
                    gestor.RecogerPocion(curacion);
                else if (tipo == TipoObjeto.FragmentoLibro)
                    gestor.RecogerFragmentoLibro();
                else if (!string.IsNullOrWhiteSpace(nombreInventario))
                    gestor.RecogerObjetoPersonalizado(nombreInventario);
            }
            else if (tipo == TipoObjeto.Pocion)
            {
                jugador.Curar(curacion);
            }

            Destroy(gameObject);
        }
    }
}

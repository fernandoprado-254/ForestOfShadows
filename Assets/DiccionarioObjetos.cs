using System.Collections.Generic;

namespace ForestOfCurses
{
    // Diccionario (Dictionary<K,V>): guarda el nombre de cada objeto y su cantidad.
    public class DiccionarioObjetos
    {
        private readonly Dictionary<string, int> cantidades =
            new Dictionary<string, int>();

        public void Agregar(string objeto, int cantidad = 1)
        {
            if (!cantidades.ContainsKey(objeto))
                cantidades[objeto] = 0;

            cantidades[objeto] += cantidad;
        }

        public int Consultar(string objeto)
        {
            return cantidades.TryGetValue(objeto, out int cantidad) ? cantidad : 0;
        }

        public IEnumerable<KeyValuePair<string, int>> ObtenerTodos()
        {
            return cantidades;
        }
    }
}

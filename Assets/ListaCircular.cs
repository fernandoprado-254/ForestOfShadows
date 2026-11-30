using System.Collections.Generic;

namespace ForestOfCurses
{
    // Lista circular: al cambiar de poción después de la última, vuelve a la primera.
    public class ListaCircular<T>
    {
        private class Nodo
        {
            public T Dato;
            public Nodo Siguiente;
            public Nodo(T dato) { Dato = dato; }
        }

        private Nodo actual;

        public void Agregar(T dato)
        {
            Nodo nuevo = new Nodo(dato);
            if (actual == null)
            {
                actual = nuevo;
                nuevo.Siguiente = nuevo;
                return;
            }

            Nodo ultimo = actual;
            while (ultimo.Siguiente != actual)
                ultimo = ultimo.Siguiente;

            ultimo.Siguiente = nuevo;
            nuevo.Siguiente = actual;
        }

        public T ObtenerActual()
        {
            return actual == null ? default(T) : actual.Dato;
        }

        public T Siguiente()
        {
            if (actual == null) return default(T);
            actual = actual.Siguiente;
            return actual.Dato;
        }
    }
}

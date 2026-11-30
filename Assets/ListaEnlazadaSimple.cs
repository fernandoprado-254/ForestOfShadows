namespace ForestOfCurses
{
    // Lista enlazada simple: almacena enemigos registrados en el nivel.
    public class ListaEnlazadaSimple<T>
    {
        private class Nodo
        {
            public T Dato;
            public Nodo Siguiente;
            public Nodo(T dato) { Dato = dato; }
        }

        private Nodo cabeza;

        public void Agregar(T dato)
        {
            Nodo nuevo = new Nodo(dato);
            if (cabeza == null) { cabeza = nuevo; return; }

            Nodo actual = cabeza;
            while (actual.Siguiente != null)
                actual = actual.Siguiente;

            actual.Siguiente = nuevo;
        }

        public bool Contiene(T dato)
        {
            Nodo actual = cabeza;
            while (actual != null)
            {
                if (Equals(actual.Dato, dato)) return true;
                actual = actual.Siguiente;
            }
            return false;
        }
    }
}

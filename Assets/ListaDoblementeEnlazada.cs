namespace ForestOfCurses
{
    // Lista doblemente enlazada: inventario que puede recorrerse hacia delante y atrás.
    public class ListaDoblementeEnlazada<T>
    {
        private class Nodo
        {
            public T Dato;
            public Nodo Anterior;
            public Nodo Siguiente;
            public Nodo(T dato) { Dato = dato; }
        }

        private Nodo primero;
        private Nodo ultimo;

        public void Agregar(T dato)
        {
            Nodo nuevo = new Nodo(dato);
            if (primero == null)
                primero = ultimo = nuevo;
            else
            {
                nuevo.Anterior = ultimo;
                ultimo.Siguiente = nuevo;
                ultimo = nuevo;
            }
        }

        public bool Contiene(T dato)
        {
            Nodo actual = primero;
            while (actual != null)
            {
                if (Equals(actual.Dato, dato)) return true;
                actual = actual.Siguiente;
            }
            return false;
        }
    }
}

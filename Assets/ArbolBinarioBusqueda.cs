namespace ForestOfCurses
{
    // Árbol binario de búsqueda: organiza enemigos por su identificador numérico.
    public class ArbolBinarioBusqueda<T>
    {
        private class Nodo
        {
            public int Clave;
            public T Valor;
            public Nodo Izquierda;
            public Nodo Derecha;

            public Nodo(int clave, T valor)
            {
                Clave = clave;
                Valor = valor;
            }
        }

        private Nodo raiz;

        public void Insertar(int clave, T valor)
        {
            raiz = InsertarRecursivo(raiz, clave, valor);
        }

        private Nodo InsertarRecursivo(Nodo nodo, int clave, T valor)
        {
            if (nodo == null) return new Nodo(clave, valor);

            if (clave < nodo.Clave)
                nodo.Izquierda = InsertarRecursivo(nodo.Izquierda, clave, valor);
            else if (clave > nodo.Clave)
                nodo.Derecha = InsertarRecursivo(nodo.Derecha, clave, valor);
            else
                nodo.Valor = valor;

            return nodo;
        }

        public T Buscar(int clave)
        {
            Nodo actual = raiz;
            while (actual != null)
            {
                if (clave == actual.Clave) return actual.Valor;
                actual = clave < actual.Clave ? actual.Izquierda : actual.Derecha;
            }
            return default(T);
        }
    }
}

namespace ForestOfCurses
{
    // Pila (Stack<T>): el último movimiento registrado es el primero que se consulta.
    public class Pila<T>
    {
        private readonly System.Collections.Generic.List<T> elementos =
            new System.Collections.Generic.List<T>();

        public int Cantidad => elementos.Count;
        public void Apilar(T dato) => elementos.Add(dato);

        public T Desapilar()
        {
            if (elementos.Count == 0) return default(T);
            int ultimo = elementos.Count - 1;
            T dato = elementos[ultimo];
            elementos.RemoveAt(ultimo);
            return dato;
        }

        public T VerTope()
        {
            return elementos.Count == 0 ? default(T) : elementos[elementos.Count - 1];
        }
    }
}

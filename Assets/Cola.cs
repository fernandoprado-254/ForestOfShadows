namespace ForestOfCurses
{
    // Cola (Queue<T>): los mensajes se atienden en el mismo orden en que llegan.
    public class Cola<T>
    {
        private readonly System.Collections.Generic.Queue<T> elementos =
            new System.Collections.Generic.Queue<T>();

        public int Cantidad => elementos.Count;
        public void Encolar(T dato) => elementos.Enqueue(dato);

        public T Desencolar()
        {
            return elementos.Count == 0 ? default(T) : elementos.Dequeue();
        }
    }
}

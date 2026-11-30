namespace ForestOfCurses
{
    // Matriz bidimensional que describe el mapa lógico del primer nivel.
    // 0 = vacío, 1 = suelo, 2 = plataforma, 3 = obstáculo.
    // Esta clase NO dibuja el escenario: los gráficos se colocarán en Unity.
    public class MapaBosque
    {
        public int[,] Celdas { get; private set; }

        public MapaBosque(int filas, int columnas)
        {
            Celdas = new int[filas, columnas];
            CrearMapaInicial();
        }

        private void CrearMapaInicial()
        {
            int columnas = Celdas.GetLength(1);

            for (int x = 0; x < columnas; x++)
                Celdas[0, x] = 1; // Fila inferior: suelo.

            // Plataformas de ejemplo para el bosque.
            ColocarPlataforma(8, 5, 4);
            ColocarPlataforma(6, 14, 4);
            ColocarPlataforma(8, 25, 5);
        }

        private void ColocarPlataforma(int fila, int inicio, int largo)
        {
            for (int x = inicio; x < inicio + largo && x < Celdas.GetLength(1); x++)
                Celdas[fila, x] = 2;
        }

        public int ObtenerCelda(int fila, int columna)
        {
            if (fila < 0 || columna < 0 ||
                fila >= Celdas.GetLength(0) || columna >= Celdas.GetLength(1))
                return -1;

            return Celdas[fila, columna];
        }
    }
}

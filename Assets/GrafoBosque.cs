using System.Collections.Generic;

namespace ForestOfCurses
{
    // Grafo con lista de adyacencia: representa las conexiones entre zonas del bosque.
    public class GrafoBosque
    {
        private readonly Dictionary<string, List<string>> adyacencia =
            new Dictionary<string, List<string>>();

        public GrafoBosque()
        {
            AgregarZona("Entrada");
            AgregarZona("Claro");
            AgregarZona("Sendero");
            AgregarZona("Puente");
            AgregarZona("Salida");

            Conectar("Entrada", "Claro");
            Conectar("Entrada", "Sendero");
            Conectar("Claro", "Puente");
            Conectar("Sendero", "Puente");
            Conectar("Puente", "Salida");
        }

        private void AgregarZona(string zona)
        {
            if (!adyacencia.ContainsKey(zona))
                adyacencia[zona] = new List<string>();
        }

        public void Conectar(string origen, string destino)
        {
            AgregarZona(origen);
            AgregarZona(destino);

            if (!adyacencia[origen].Contains(destino))
                adyacencia[origen].Add(destino);
            if (!adyacencia[destino].Contains(origen))
                adyacencia[destino].Add(origen);
        }

        public List<string> ObtenerConexiones(string zona)
        {
            return adyacencia.ContainsKey(zona)
                ? new List<string>(adyacencia[zona])
                : new List<string>();
        }
    }
}

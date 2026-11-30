namespace ForestOfCurses
{
    // Une las estructuras del inventario y ofrece métodos para recoger objetos.
    public class Inventario
    {
        public ListaDoblementeEnlazada<string> Objetos { get; private set; } =
            new ListaDoblementeEnlazada<string>();

        public ListaCircular<string> Pociones { get; private set; } =
            new ListaCircular<string>();

        public DiccionarioObjetos Cantidades { get; private set; } =
            new DiccionarioObjetos();

        public Inventario()
        {
            Pociones.Agregar("Curación");
            Pociones.Agregar("Fuego");
            Pociones.Agregar("Regeneración");
        }

        public void RecogerObjeto(string nombre)
        {
            Objetos.Agregar(nombre);
            Cantidades.Agregar(nombre);
        }

        public string CambiarPocion()
        {
            return Pociones.Siguiente();
        }

        public int CantidadDe(string nombre)
        {
            return Cantidades.Consultar(nombre);
        }
    }
}

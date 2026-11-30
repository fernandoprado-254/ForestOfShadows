using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ForestOfCurses
{
    /// <summary>Representa un artículo editable del inventario y su texto de cantidad.</summary>
    public class InventarioArticuloUI : MonoBehaviour, IPointerEnterHandler
    {
        public string id;
        public Text etiqueta;

        private UIJuegoEditable interfaz;
        private Text textoDescripcion;

        public void Configurar(UIJuegoEditable controlador, Text descripcion)
        {
            interfaz = controlador;
            textoDescripcion = descripcion;
        }

        public void Configurar(UIJuegoEditable controlador, Text descripcion,
            string identificador, Text textoEtiqueta)
        {
            Configurar(controlador, descripcion);
            id = identificador;
            etiqueta = textoEtiqueta;
        }

        public void Actualizar(GameManager gestor)
        {
            if (etiqueta == null || gestor == null) return;
            etiqueta.text = gestor.NombreDeObjeto(id) + "\nCantidad: " +
                gestor.CantidadDeObjeto(id);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (interfaz != null)
                interfaz.MostrarDescripcion(id);
            else if (textoDescripcion != null)
                textoDescripcion.text = string.Empty;
        }
    }
}

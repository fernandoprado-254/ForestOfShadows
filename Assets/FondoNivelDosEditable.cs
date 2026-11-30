using UnityEngine;

namespace ForestOfCurses
{
    /// <summary>Fondo como objeto de escena visible y movible en edición y en juego.</summary>
    [ExecuteAlways]
    [DisallowMultipleComponent]
    public sealed class FondoNivelDosEditable : MonoBehaviour
    {
        [SerializeField] private Sprite imagenFondo;
        [SerializeField] private int ordenDeDibujo = -100;

        private SpriteRenderer renderizador;

        private void OnEnable()
        {
            AplicarFondo();
        }

        private void OnValidate()
        {
            if (renderizador == null) renderizador = GetComponent<SpriteRenderer>();
            if (renderizador == null || imagenFondo == null) return;
            renderizador.sprite = imagenFondo;
            renderizador.sortingOrder = ordenDeDibujo;
        }

        public void Configurar(Sprite imagen)
        {
            imagenFondo = imagen;
            AplicarFondo();
        }

        private void AplicarFondo()
        {
            if (imagenFondo == null)
                imagenFondo = Resources.Load<Sprite>("Nivel2Fondo");
            if (imagenFondo == null) return;

            if (renderizador == null) renderizador = GetComponent<SpriteRenderer>();
            if (renderizador == null) renderizador = gameObject.AddComponent<SpriteRenderer>();
            renderizador.sprite = imagenFondo;
            renderizador.sortingOrder = ordenDeDibujo;
        }
    }
}

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ForestOfCurses
{
    /// <summary>Conecta los elementos de pausa e inventario que se pueden editar en la escena.</summary>
    public class UIJuegoEditable : MonoBehaviour
    {
        public GameManager gameManager;
        public GameObject panelPausa;
        public GameObject panelOpciones;
        public GameObject panelInventario;
        public Button botonPausa;
        public Button botonInventario;
        public Button botonReanudar;
        public Button botonOpciones;
        public Button botonMenuPrincipal;
        public Button botonRegresarOpciones;
        public Button botonCerrarInventario;
        public Slider sliderVolumen;
        public Text textoVolumen;
        public Text textoDescripcion;
        public InventarioArticuloUI[] articulos;

        private bool pausaActiva;

        private void Awake()
        {
            if (!Application.isPlaying) return;
            OcultarPaneles();
            if (gameManager == null) gameManager = GameManager.Instancia;
        }

        private void Start()
        {
            if (gameManager == null) gameManager = FindObjectOfType<GameManager>();
            if (botonPausa != null) botonPausa.onClick.AddListener(Pausar);
            if (botonInventario != null) botonInventario.onClick.AddListener(AbrirInventario);
            if (botonReanudar != null) botonReanudar.onClick.AddListener(Reanudar);
            if (botonOpciones != null) botonOpciones.onClick.AddListener(AbrirOpciones);
            if (botonMenuPrincipal != null) botonMenuPrincipal.onClick.AddListener(AbrirMenuPrincipal);
            if (botonRegresarOpciones != null) botonRegresarOpciones.onClick.AddListener(RegresarAPausa);
            if (botonCerrarInventario != null) botonCerrarInventario.onClick.AddListener(CerrarInventario);
            if (sliderVolumen != null)
            {
                sliderVolumen.SetValueWithoutNotify(AudioListener.volume);
                sliderVolumen.onValueChanged.AddListener(CambiarVolumen);
            }

            ActualizarVolumen(AudioListener.volume);
            ActualizarInventario();
        }

        private void Update()
        {
            if (!Application.isPlaying || MenuPrincipal.MenuAbierto ||
                (gameManager != null && gameManager.PartidaTerminada)) return;

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (panelOpciones != null && panelOpciones.activeSelf)
                    RegresarAPausa();
                else if (pausaActiva)
                    Reanudar();
                else
                    Pausar();
                return;
            }

            if (Input.GetKeyDown(KeyCode.I))
            {
                if (panelInventario != null && panelInventario.activeSelf)
                    CerrarInventario();
                else if (!pausaActiva)
                    AbrirInventario();
            }
        }

        private void LateUpdate()
        {
            if (!Application.isPlaying) return;
            if (botonPausa != null)
                botonPausa.gameObject.SetActive(!MenuPrincipal.MenuAbierto &&
                    (gameManager == null || !gameManager.PartidaTerminada));
            if (panelInventario != null && panelInventario.activeSelf)
                ActualizarInventario();
        }

        public void Configurar(GameManager gestor, GameObject pausa, GameObject opciones,
            GameObject inventario, Button pausaBtn, Button inventarioBtn,
            Button reanudarBtn, Button opcionesBtn, Button menuBtn, Button regresarBtn,
            Button cerrarInventarioBtn, Slider volumen, Text etiquetaVolumen,
            Text etiquetaDescripcion, InventarioArticuloUI[] items)
        {
            gameManager = gestor;
            panelPausa = pausa;
            panelOpciones = opciones;
            panelInventario = inventario;
            botonPausa = pausaBtn;
            botonInventario = inventarioBtn;
            botonReanudar = reanudarBtn;
            botonOpciones = opcionesBtn;
            botonMenuPrincipal = menuBtn;
            botonRegresarOpciones = regresarBtn;
            botonCerrarInventario = cerrarInventarioBtn;
            sliderVolumen = volumen;
            textoVolumen = etiquetaVolumen;
            textoDescripcion = etiquetaDescripcion;
            articulos = items;

            if (articulos != null)
                foreach (InventarioArticuloUI articulo in articulos)
                    if (articulo != null) articulo.Configurar(this, etiquetaDescripcion);
        }

        public void MostrarDescripcion(string id)
        {
            if (textoDescripcion == null || gameManager == null) return;
            string descripcion = gameManager.DescripcionDeObjeto(id);
            textoDescripcion.text = string.IsNullOrWhiteSpace(descripcion)
                ? gameManager.NombreDeObjeto(id)
                : descripcion;
        }

        public void ActualizarInventario()
        {
            if (articulos == null || gameManager == null) return;
            foreach (InventarioArticuloUI articulo in articulos)
                if (articulo != null) articulo.Actualizar(gameManager);
        }

        private void Pausar()
        {
            if (gameManager != null && gameManager.PartidaTerminada) return;
            pausaActiva = true;
            if (panelInventario != null) panelInventario.SetActive(false);
            if (panelOpciones != null) panelOpciones.SetActive(false);
            if (panelPausa != null) panelPausa.SetActive(true);
            Time.timeScale = 0f;
        }

        private void Reanudar()
        {
            pausaActiva = false;
            OcultarPaneles();
            Time.timeScale = 1f;
        }

        private void AbrirOpciones()
        {
            pausaActiva = true;
            if (panelPausa != null) panelPausa.SetActive(false);
            if (panelOpciones != null) panelOpciones.SetActive(true);
            if (sliderVolumen != null) sliderVolumen.SetValueWithoutNotify(AudioListener.volume);
            ActualizarVolumen(AudioListener.volume);
        }

        private void RegresarAPausa()
        {
            if (panelOpciones != null) panelOpciones.SetActive(false);
            if (panelPausa != null) panelPausa.SetActive(true);
        }

        private void AbrirMenuPrincipal()
        {
            pausaActiva = false;
            OcultarPaneles();
            Time.timeScale = 1f;
            MenuPrincipal.MostrarMenuPrincipal();
        }

        private void AbrirInventario()
        {
            if (gameManager != null && gameManager.PartidaTerminada) return;
            pausaActiva = false;
            if (panelPausa != null) panelPausa.SetActive(false);
            if (panelOpciones != null) panelOpciones.SetActive(false);
            if (panelInventario != null) panelInventario.SetActive(true);
            if (textoDescripcion != null)
                textoDescripcion.text = "Pasa el cursor sobre un artículo para ver su descripción.";
            ActualizarInventario();
        }

        private void CerrarInventario()
        {
            if (panelInventario != null) panelInventario.SetActive(false);
        }

        private void CambiarVolumen(float valor)
        {
            AudioListener.volume = valor;
            ActualizarVolumen(valor);
        }

        private void ActualizarVolumen(float valor)
        {
            if (textoVolumen != null)
                textoVolumen.text = "Volumen general: " + Mathf.RoundToInt(valor * 100f) + "%";
        }

        private void OcultarPaneles()
        {
            if (panelPausa != null) panelPausa.SetActive(false);
            if (panelOpciones != null) panelOpciones.SetActive(false);
            if (panelInventario != null) panelInventario.SetActive(false);
        }
    }
}

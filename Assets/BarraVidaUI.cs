using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ForestOfCurses
{
    /// <summary>HUD de diez corazones que también muestra la vida parcial.</summary>
    public class BarraVidaUI : MonoBehaviour
    {
        private const int Corazones = 10;
        private readonly Image[] rellenos = new Image[Corazones];
        private Jugador jugador;
        private Text etiquetaVida;
        private Text etiquetaPociones;
        private Image rellenoBarra;
        private Sprite spriteCorazon;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void RegistrarHUD()
        {
            SceneManager.sceneLoaded -= CrearHUDAlCargarEscena;
            SceneManager.sceneLoaded += CrearHUDAlCargarEscena;
        }

        private static void CrearHUDAlCargarEscena(Scene escena, LoadSceneMode modo)
        {
            if (FindObjectOfType<BarraVidaUI>() != null) return;
            new GameObject("HUD Vida").AddComponent<BarraVidaUI>();
        }

        private void Awake()
        {
            CrearInterfaz();
        }

        private void Start()
        {
            EnlazarJugador();
        }

        private void LateUpdate()
        {
            EnlazarJugador();
            if (jugador != null)
                ActualizarVista(jugador.vidaActual, jugador.vidaMaxima);
            ActualizarContadorPociones();
        }

        private void ActualizarContadorPociones()
        {
            if (etiquetaPociones == null) return;
            GameManager gestor = GameManager.Instancia;
            int pociones = gestor != null ? gestor.PocionesRecogidas : 0;
            int fragmentos = gestor != null ? gestor.FragmentosLibroRecogidos : 0;
            etiquetaPociones.text = $"Pociones: {pociones}    Fragmentos: {fragmentos}";
        }

        private void EnlazarJugador()
        {
            Jugador encontrado = FindObjectOfType<Jugador>();
            if (encontrado == jugador) return;
            if (jugador != null) jugador.VidaActualizada -= ActualizarVista;
            jugador = encontrado;
            if (jugador != null)
            {
                jugador.VidaActualizada += ActualizarVista;
                ActualizarVista(jugador.vidaActual, jugador.vidaMaxima);
            }
        }

        private void ActualizarVista(int vidaActual, int vidaMaxima)
        {
            if (etiquetaVida == null) return;
            int maximo = Mathf.Max(1, vidaMaxima);
            float vida = Mathf.Clamp(vidaActual, 0, maximo);
            float porCorazon = maximo / (float)Corazones;
            for (int i = 0; i < rellenos.Length; i++)
                rellenos[i].fillAmount = Mathf.Clamp01((vida - i * porCorazon) / porCorazon);

            etiquetaVida.text = $"{Mathf.CeilToInt(vida)} / {maximo}";
            if (rellenoBarra != null) rellenoBarra.fillAmount = vida / maximo;
        }

        private void CrearInterfaz()
        {
            Canvas canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 20;
            CanvasScaler scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            gameObject.AddComponent<GraphicRaycaster>();

            GameObject panelObjeto = new GameObject("Panel corazones", typeof(RectTransform), typeof(Image));
            panelObjeto.transform.SetParent(transform, false);
            RectTransform panel = panelObjeto.GetComponent<RectTransform>();
            panel.anchorMin = new Vector2(0, 1);
            panel.anchorMax = new Vector2(0, 1);
            panel.pivot = new Vector2(0, 1);
            panel.anchoredPosition = new Vector2(16, -16);
            panel.sizeDelta = new Vector2(400, 102);
            Image fondo = panelObjeto.GetComponent<Image>();
            fondo.color = new Color(0.035f, 0.055f, 0.045f, 0.82f);
            fondo.raycastTarget = false;

            spriteCorazon = CrearSpriteCorazon();
            for (int i = 0; i < Corazones; i++)
            {
                GameObject corazonObjeto = new GameObject($"Corazon {i + 1}", typeof(RectTransform));
                corazonObjeto.transform.SetParent(panel, false);
                RectTransform corazonRect = corazonObjeto.GetComponent<RectTransform>();
                corazonRect.anchorMin = new Vector2(0, 1);
                corazonRect.anchorMax = new Vector2(0, 1);
                corazonRect.pivot = new Vector2(0, 0.5f);
                corazonRect.anchoredPosition = new Vector2(11 + i * 25, -29);
                corazonRect.sizeDelta = new Vector2(23, 23);

                Image vacio = corazonObjeto.AddComponent<Image>();
                vacio.sprite = spriteCorazon;
                vacio.color = new Color(0.27f, 0.31f, 0.29f, 1f);
                vacio.raycastTarget = false;

                GameObject rellenoObjeto = new GameObject("Relleno", typeof(RectTransform));
                rellenoObjeto.transform.SetParent(corazonObjeto.transform, false);
                RectTransform rellenoRect = rellenoObjeto.GetComponent<RectTransform>();
                rellenoRect.anchorMin = Vector2.zero;
                rellenoRect.anchorMax = Vector2.one;
                rellenoRect.offsetMin = Vector2.zero;
                rellenoRect.offsetMax = Vector2.zero;
                Image relleno = rellenoObjeto.AddComponent<Image>();
                relleno.sprite = spriteCorazon;
                relleno.color = new Color(0.92f, 0.08f, 0.12f, 1f);
                relleno.type = Image.Type.Filled;
                relleno.fillMethod = Image.FillMethod.Horizontal;
                relleno.fillOrigin = (int)Image.OriginHorizontal.Left;
                relleno.raycastTarget = false;
                rellenos[i] = relleno;
            }

            GameObject fondoBarraObjeto = new GameObject("Fondo barra vida", typeof(RectTransform), typeof(Image));
            fondoBarraObjeto.transform.SetParent(panel, false);
            RectTransform fondoBarraRect = fondoBarraObjeto.GetComponent<RectTransform>();
            fondoBarraRect.anchorMin = new Vector2(0, 1);
            fondoBarraRect.anchorMax = new Vector2(0, 1);
            fondoBarraRect.pivot = new Vector2(0, 1);
            fondoBarraRect.anchoredPosition = new Vector2(11, -52);
            fondoBarraRect.sizeDelta = new Vector2(245, 6);
            Image fondoBarra = fondoBarraObjeto.GetComponent<Image>();
            fondoBarra.color = new Color(0.12f, 0.13f, 0.12f, 1f);
            fondoBarra.raycastTarget = false;

            GameObject rellenoBarraObjeto = new GameObject("Vida actual", typeof(RectTransform), typeof(Image));
            rellenoBarraObjeto.transform.SetParent(fondoBarraObjeto.transform, false);
            RectTransform rellenoBarraRect = rellenoBarraObjeto.GetComponent<RectTransform>();
            rellenoBarraRect.anchorMin = Vector2.zero;
            rellenoBarraRect.anchorMax = Vector2.one;
            rellenoBarraRect.offsetMin = Vector2.zero;
            rellenoBarraRect.offsetMax = Vector2.zero;
            rellenoBarra = rellenoBarraObjeto.GetComponent<Image>();
            rellenoBarra.color = new Color(0.25f, 0.82f, 0.3f, 1f);
            rellenoBarra.type = Image.Type.Filled;
            rellenoBarra.fillMethod = Image.FillMethod.Horizontal;
            rellenoBarra.fillOrigin = (int)Image.OriginHorizontal.Left;
            rellenoBarra.raycastTarget = false;

            GameObject textoObjeto = new GameObject("Texto vida", typeof(RectTransform), typeof(Text));
            textoObjeto.transform.SetParent(panel, false);
            RectTransform textoRect = textoObjeto.GetComponent<RectTransform>();
            textoRect.anchorMin = new Vector2(0, 1);
            textoRect.anchorMax = new Vector2(0, 1);
            textoRect.pivot = new Vector2(0, 0.5f);
            textoRect.anchoredPosition = new Vector2(267, -29);
            textoRect.sizeDelta = new Vector2(77, 32);
            etiquetaVida = textoObjeto.GetComponent<Text>();
            etiquetaVida.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            etiquetaVida.fontSize = 17;
            etiquetaVida.fontStyle = FontStyle.Bold;
            etiquetaVida.alignment = TextAnchor.MiddleLeft;
            etiquetaVida.color = Color.white;
            etiquetaVida.raycastTarget = false;

            GameObject contadorObjeto = new GameObject("Contador pociones", typeof(RectTransform), typeof(Text));
            contadorObjeto.transform.SetParent(panel, false);
            RectTransform contadorRect = contadorObjeto.GetComponent<RectTransform>();
            contadorRect.anchorMin = new Vector2(0, 1);
            contadorRect.anchorMax = new Vector2(0, 1);
            contadorRect.pivot = new Vector2(0, 0.5f);
            contadorRect.anchoredPosition = new Vector2(11, -79);
            contadorRect.sizeDelta = new Vector2(375, 26);
            etiquetaPociones = contadorObjeto.GetComponent<Text>();
            etiquetaPociones.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            etiquetaPociones.fontSize = 18;
            etiquetaPociones.fontStyle = FontStyle.Bold;
            etiquetaPociones.alignment = TextAnchor.MiddleLeft;
            etiquetaPociones.color = new Color(1f, 0.86f, 0.62f);
            etiquetaPociones.raycastTarget = false;
            ActualizarContadorPociones();

        }

        private static Sprite CrearSpriteCorazon()
        {
            string[] patron =
            {
                ".##..##.........",
                "####.####.......",
                "############....",
                "############....",
                ".##########.....",
                "..########......",
                "...######.......",
                "....####........",
                ".....##........."
            };
            const int ancho = 16;
            int alto = patron.Length;
            Texture2D textura = new Texture2D(ancho, alto, TextureFormat.RGBA32, false);
            textura.name = "Textura corazon HUD";
            textura.filterMode = FilterMode.Point;
            textura.wrapMode = TextureWrapMode.Clamp;
            Color32[] pixeles = new Color32[ancho * alto];
            for (int y = 0; y < alto; y++)
            for (int x = 0; x < ancho; x++)
                if (patron[y][x] == '#')
                    pixeles[(alto - 1 - y) * ancho + x] = Color.white;

            textura.SetPixels32(pixeles);
            textura.Apply();
            return Sprite.Create(textura, new Rect(0, 0, ancho, alto), new Vector2(0.5f, 0.5f), 100);
        }

        private void OnDestroy()
        {
            if (jugador != null) jugador.VidaActualizada -= ActualizarVista;
            if (spriteCorazon != null)
            {
                Texture2D textura = spriteCorazon.texture;
                Destroy(spriteCorazon);
                Destroy(textura);
            }
        }
    }
}

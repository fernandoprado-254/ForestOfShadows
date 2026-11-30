using System.Collections;
using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ForestOfCurses
{
    /// <summary>Menú de inicio dibujado en pantalla sobre la imagen del título.</summary>
    public class MenuPrincipal : MonoBehaviour
    {
        private const string RutaNivelInicial = "Assets/Scenes/nivel 1.unity";
        private static readonly string[] TitulosCreditos =
        {
            "IDEA E HISTORIA",
            "DIRECCIÓN Y LIDERAZGO",
            "DISEÑO DE MECÁNICAS",
            "ARTE CONCEPTUAL",
            "PROGRAMACIÓN E INTEGRACIÓN EN UNITY",
            "ESCENARIOS Y PLATAFORMAS",
            "SPRITES Y ARTE FINAL",
            "COLOR, ILUMINACIÓN Y AMBIENTACIÓN"
        };

        private static readonly string[] AportesCreditos =
        {
            "Fernando Prado Guerrero — idea original y coautor de la historia.\nJiroo Yael Reyes Dominguez — coautor de la historia.",
            "Alan Alexis Fernandez Perez — líder de desarrollo y coordinación del equipo.",
            "Fernando Prado Guerrero — diseño de las mecánicas del juego.",
            "Fernando Prado Guerrero — creación de ideas y artes conceptuales.",
            "Jiroo Yael Reyes Dominguez — programación e integración de elementos en Unity.\nFernando Prado Guerrero — programación junto con Jiroo.",
            "Cristian Huesca Rodriguez — diseño de escenarios, plataformas y recorrido.",
            "Luis Felipe Sanchez Sanchez — sprites y dibujos finales de protagonistas, enemigos, jefes y objetos.",
            "Cristian Huesca Rodriguez — iluminación y ambientación de escenarios.\nLuis Felipe Sanchez Sanchez — color y acabado visual de personajes.\nAlan Alexis Fernandez Perez — revisión de la dirección visual."
        };
        private const string NombreEquipo = "Los BULLY/LIGUE paps";

        private static MenuPrincipal instancia;
        public static bool MenuAbierto => instancia != null;
        private Texture2D imagenFondo;
        private Texture2D fotoEquipo;
        private bool mostrarOpciones;
        private bool mostrarCreditos;
        private float inicioCreditos;
        private float duracionCreditos = 181f;
        private bool creditosObligatorios;
        private Action alTerminarCreditos;
        private float volumen = 1f;
        private GUIStyle estiloBoton;
        private GUIStyle estiloTituloOpciones;
        private GUIStyle estiloTexto;
        private GUIStyle estiloTituloCredito;
        private GUIStyle estiloCuerpoCredito;
        private GUIStyle estiloNombreEquipo;
        private GUIStyle estiloTextoCreditos;
        private static Texture2D texturaResplandor;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void CrearMenuAlIniciar()
        {
            MostrarMenuPrincipal();
        }

        public static void MostrarMenuPrincipal()
        {
            if (instancia != null) return;
            GameObject raiz = new GameObject("Menu Principal");
            DontDestroyOnLoad(raiz);
            raiz.AddComponent<MenuPrincipal>();
        }

        public static void MostrarCreditosFinales(Action alTerminar)
        {
            MostrarMenuPrincipal();
            if (instancia != null)
                instancia.IniciarCreditos(true, alTerminar);
            else
                alTerminar?.Invoke();
        }

        private void Awake()
        {
            if (instancia != null && instancia != this)
            {
                Destroy(gameObject);
                return;
            }

            instancia = this;
            Time.timeScale = 0f;
            volumen = AudioListener.volume;
            imagenFondo = Resources.Load<Texture2D>("MenuPrincipalFondo");
            fotoEquipo = Resources.Load<Texture2D>("FotoEquipoCreditos");
            AudioBosque.AsegurarInstancia().CambiarMusicaMenu();
        }

        private void OnGUI()
        {
            PrepararEstilos();
            float escala = Mathf.Clamp(Mathf.Min(Screen.width / 1920f, Screen.height / 1080f), 0.55f, 1.35f);
            GUI.depth = -100;

            GUI.color = new Color(0.08f, 0.025f, 0.13f, 1f);
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
            if (imagenFondo != null)
            {
                GUI.color = Color.white;
                GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height),
                    imagenFondo, ScaleMode.ScaleToFit, true);
            }
            GUI.color = Color.white;

            if (mostrarOpciones)
                DibujarOpciones(escala);
            else if (mostrarCreditos)
            {
                DibujarCreditos(escala);
            }
            else
                DibujarMenuPrincipal(escala);
        }

        private void Update()
        {
            if (!mostrarCreditos) return;

            if ((!creditosObligatorios && Input.GetKeyDown(KeyCode.Escape)) ||
                Time.unscaledTime - inicioCreditos >= duracionCreditos)
                CerrarCreditos();
        }

        private void PrepararEstilos()
        {
            if (estiloBoton != null) return;

            Color dorado = new Color(1f, 0.84f, 0.55f);
            estiloBoton = new GUIStyle(GUI.skin.button)
            {
                alignment = TextAnchor.MiddleCenter,
                fontStyle = FontStyle.Bold,
                normal = { textColor = dorado },
                hover = { textColor = Color.white },
                active = { textColor = dorado }
            };
            estiloTituloOpciones = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontStyle = FontStyle.Bold,
                normal = { textColor = dorado }
            };
            estiloTexto = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontStyle = FontStyle.Bold,
                wordWrap = true,
                normal = { textColor = Color.white }
            };
            estiloTituloCredito = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontStyle = FontStyle.Bold,
                wordWrap = true,
                normal = { textColor = new Color(1f, 0.84f, 0.45f) }
            };
            estiloCuerpoCredito = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                wordWrap = true,
                normal = { textColor = new Color(0.93f, 0.96f, 1f) }
            };
            estiloNombreEquipo = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontStyle = FontStyle.BoldAndItalic,
                wordWrap = true,
                normal = { textColor = new Color(1f, 0.82f, 0.34f) }
            };
            estiloTextoCreditos = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontStyle = FontStyle.Bold,
                wordWrap = true,
                normal = { textColor = Color.white }
            };

            Font fuenteDinamica = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (fuenteDinamica != null)
            {
                estiloBoton.font = fuenteDinamica;
                estiloTituloOpciones.font = fuenteDinamica;
                estiloTexto.font = fuenteDinamica;
                estiloTituloCredito.font = fuenteDinamica;
                estiloCuerpoCredito.font = fuenteDinamica;
                estiloNombreEquipo.font = fuenteDinamica;
                estiloTextoCreditos.font = fuenteDinamica;
            }

            // Se conserva la fuente dinámica del skin de Unity. Las fuentes estáticas
            // generan advertencias al cambiar fontSize/fontStyle para cada resolución.
        }

        private void DibujarMenuPrincipal(float escala)
        {
            float panelAncho = 420f * escala;
            float panelAlto = 350f * escala;
            float x = Screen.width * 0.76f - panelAncho * 0.5f;
            float y = Screen.height * 0.59f;
            DibujarPanel(new Rect(x, y, panelAncho, panelAlto));

            estiloBoton.fontSize = Mathf.RoundToInt(25f * escala);
            float botonAncho = 360f * escala;
            float botonAlto = 58f * escala;
            float botonX = x + (panelAncho - botonAncho) * 0.5f;
            float separacion = 70f * escala;
            float botonY = y + 20f * escala;

            if (GUI.Button(new Rect(botonX, botonY, botonAncho, botonAlto), "JUGAR", estiloBoton))
                Jugar();
            if (GUI.Button(new Rect(botonX, botonY + separacion, botonAncho, botonAlto), "OPCIONES", estiloBoton))
                mostrarOpciones = true;
            if (GUI.Button(new Rect(botonX, botonY + separacion * 2f, botonAncho, botonAlto), "SALIR", estiloBoton))
                Application.Quit();
            Rect botonCreditos = new Rect(botonX, botonY + separacion * 3f, botonAncho, botonAlto);
            if (GUI.Button(botonCreditos, "CREDITOS", estiloBoton))
                AbrirCreditos();
            DibujarTildeCreditos(botonCreditos);
        }

        private void DibujarTildeCreditos(Rect boton)
        {
            // Press Start 2P puede no dibujar la É compuesta en algunas versiones de Unity.
            // Se dibuja la E normal y se añade la tilde como un trazo pixelado encima.
            float anchoTexto = estiloBoton.CalcSize(new GUIContent("CREDITOS")).x;
            float anchoLetra = anchoTexto / 8f;
            float centroE = boton.center.x - anchoTexto * 0.5f + anchoLetra * 2.5f;
            float tamano = Mathf.Max(5f, estiloBoton.fontSize * 0.38f);
            Rect tilde = new Rect(centroE - tamano * 0.5f,
                boton.center.y - estiloBoton.fontSize * 0.72f, tamano, Mathf.Max(2f, tamano * 0.24f));
            Vector2 pivote = new Vector2(tilde.center.x, tilde.center.y);
            GUIUtility.RotateAroundPivot(-45f, pivote);
            GUI.color = new Color(1f, 0.84f, 0.55f);
            GUI.DrawTexture(tilde, Texture2D.whiteTexture);
            GUI.color = Color.white;
            GUIUtility.RotateAroundPivot(45f, pivote);
        }

        private void AbrirCreditos()
        {
            IniciarCreditos(false, null);
        }

        private void IniciarCreditos(bool obligatorios, Action alTerminar)
        {
            mostrarOpciones = false;
            mostrarCreditos = true;
            creditosObligatorios = obligatorios;
            alTerminarCreditos = alTerminar;
            duracionCreditos = AudioBosque.Instancia != null
                ? AudioBosque.Instancia.DuracionMusicaCreditos
                : 181f;
            inicioCreditos = Time.unscaledTime;
            AudioBosque.Instancia?.CambiarMusicaCreditos();
        }

        private void CerrarCreditos()
        {
            mostrarCreditos = false;
            if (creditosObligatorios)
            {
                creditosObligatorios = false;
                Action alTerminar = alTerminarCreditos;
                alTerminarCreditos = null;
                Destroy(gameObject);
                AudioBosque.Instancia?.ReanudarMusicaDeEscenaActual();
                alTerminar?.Invoke();
                return;
            }
            AudioBosque.Instancia?.CambiarMusicaMenu();
        }

        private void DibujarCreditos(float escala)
        {
            float ancho = Mathf.Min(1000f * escala, Screen.width * 0.9f);
            float alto = Mathf.Min(820f * escala, Screen.height * 0.9f);
            Rect panel = new Rect((Screen.width - ancho) * 0.5f,
                (Screen.height - alto) * 0.5f, ancho, alto);

            GUI.color = new Color(0.005f, 0.012f, 0.025f, 0.7f);
            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = Color.white;
            DibujarPanel(panel);

            DibujarLucesCreditos(panel);

            estiloTituloCredito.fontSize = Mathf.RoundToInt(38f * escala);
            estiloTextoCreditos.fontSize = Mathf.RoundToInt(16f * escala);

            float encabezadoAlto = 86f * escala;
            GUI.Label(new Rect(panel.x + 20f * escala, panel.y + 16f * escala,
                ancho - 40f * escala, 48f * escala), "CRÉDITOS", estiloTituloCredito);

            float margen = 34f * escala;
            float barraPie = 54f * escala;
            Rect ventana = new Rect(panel.x + margen, panel.y + encabezadoAlto,
                ancho - margen * 2f, alto - encabezadoAlto - barraPie);
            estiloTituloCredito.fontSize = Mathf.RoundToInt(25f * escala);
            estiloCuerpoCredito.fontSize = Mathf.RoundToInt(18f * escala);

            float separacion = 43f * escala;
            float altoTitular = 38f * escala;
            float anchoTexto = Mathf.Max(100f, ventana.width - 44f * escala);
            float[] altosCuerpo = new float[AportesCreditos.Length];
            for (int i = 0; i < AportesCreditos.Length; i++)
            {
                altosCuerpo[i] = estiloCuerpoCredito.CalcHeight(
                    new GUIContent(AportesCreditos[i]), anchoTexto);
            }

            float maxAnchoFoto = Mathf.Min(700f * escala, ventana.width - 56f * escala);
            float maxAltoFoto = Mathf.Min(560f * escala, ventana.height - 36f * escala);
            float anchoFoto = 0f;
            float altoFoto = 0f;
            if (fotoEquipo != null && fotoEquipo.width > 0 && fotoEquipo.height > 0)
            {
                float escalaFoto = Mathf.Min(maxAnchoFoto / fotoEquipo.width,
                    maxAltoFoto / fotoEquipo.height);
                anchoFoto = fotoEquipo.width * escalaFoto;
                altoFoto = fotoEquipo.height * escalaFoto;
            }
            float altoNombreEquipo = 66f * escala;
            float espacioFinal = 26f * escala;
            float espacioLogo = 32f * escala;
            float anchoLogo = 0f;
            float altoLogo = 0f;
            if (imagenFondo != null && imagenFondo.width > 0 && imagenFondo.height > 0)
            {
                float maxAnchoLogo = Mathf.Min(700f * escala, ventana.width - 56f * escala);
                float maxAltoLogo = Mathf.Min(380f * escala, ventana.height * 0.72f);
                float escalaLogo = Mathf.Min(maxAnchoLogo / imagenFondo.width,
                    maxAltoLogo / imagenFondo.height);
                anchoLogo = imagenFondo.width * escalaLogo;
                altoLogo = imagenFondo.height * escalaLogo;
            }

            float centroLogoDesdeInicio = 12f * escala +
                altoNombreEquipo + espacioFinal + altoFoto + espacioLogo + altoLogo * 0.5f;
            for (int i = 0; i < altosCuerpo.Length; i++)
                centroLogoDesdeInicio += altoTitular + altosCuerpo[i] + separacion;

            float transcurrido = Mathf.Max(0f, Time.unscaledTime - inicioCreditos);
            float tiempoPausaFinal = Mathf.Min(2f, duracionCreditos * 0.04f);
            float duracionDesplazamiento = Mathf.Max(1f, duracionCreditos - tiempoPausaFinal);
            float tiempoFrenado = Mathf.Min(4f, duracionDesplazamiento * 0.08f);
            float inicioFrenado = duracionDesplazamiento - tiempoFrenado;
            float progresoDesplazamiento;
            if (transcurrido < inicioFrenado)
                progresoDesplazamiento = Mathf.Clamp01(transcurrido / duracionDesplazamiento);
            else
            {
                float porcentajeAntesDeFrenar = inicioFrenado / duracionDesplazamiento;
                float progresoFrenado = Mathf.Clamp01((transcurrido - inicioFrenado) /
                    Mathf.Max(0.1f, tiempoFrenado));
                progresoDesplazamiento = Mathf.Lerp(porcentajeAntesDeFrenar, 1f,
                    progresoFrenado * progresoFrenado * (3f - 2f * progresoFrenado));
            }
            float progreso = Mathf.Clamp01(transcurrido / Mathf.Max(1f, duracionCreditos));
            float centroLogoFinal = Screen.height * 0.5f - ventana.y;
            float yInicial = ventana.height + 20f * escala;
            float yFinal = centroLogoFinal - centroLogoDesdeInicio;
            float y = Mathf.Lerp(yInicial, yFinal, progresoDesplazamiento);
            GUI.BeginGroup(ventana);
            for (int i = 0; i < TitulosCreditos.Length; i++)
            {
                float x = 22f * escala;
                GUI.Label(new Rect(x, y, ventana.width - x * 2f, altoTitular),
                    TitulosCreditos[i], estiloTituloCredito);
                y += altoTitular;
                GUI.Label(new Rect(x, y, ventana.width - x * 2f, altosCuerpo[i]),
                    AportesCreditos[i], estiloCuerpoCredito);
                y += altosCuerpo[i] + separacion;
            }

            y += 12f * escala;
            estiloNombreEquipo.fontSize = Mathf.RoundToInt(46f * escala);
            Rect tituloEquipo = new Rect(22f * escala, y, ventana.width - 44f * escala,
                altoNombreEquipo);
            GUI.color = new Color(0.4f, 0.26f, 1f, 0.9f);
            GUI.Label(new Rect(tituloEquipo.x + 2f * escala, tituloEquipo.y + 3f * escala,
                tituloEquipo.width, tituloEquipo.height), NombreEquipo, estiloNombreEquipo);
            GUI.color = Color.white;
            GUI.Label(tituloEquipo, NombreEquipo, estiloNombreEquipo);
            y += altoNombreEquipo + espacioFinal;

            if (fotoEquipo != null)
            {
                Rect fotoRect = new Rect((ventana.width - anchoFoto) * 0.5f, y,
                    anchoFoto, altoFoto);
                GUI.color = new Color(1f, 1f, 1f, 1f);
                GUI.DrawTexture(fotoRect, fotoEquipo, ScaleMode.ScaleToFit, true);
            }
            y += altoFoto + espacioLogo;
            if (imagenFondo != null && anchoLogo > 0f && altoLogo > 0f)
            {
                Rect logoRect = new Rect((ventana.width - anchoLogo) * 0.5f,
                    y, anchoLogo, altoLogo);
                if (texturaResplandor == null) texturaResplandor = CrearTexturaResplandor();
                float pulso = 0.75f + Mathf.Sin(Time.unscaledTime * 1.5f) * 0.12f;
                float resplandorAncho = anchoLogo * 1.12f;
                float resplandorAlto = altoLogo * 1.18f;
                GUI.color = new Color(0.52f, 0.3f, 1f, 0.18f * pulso);
                GUI.DrawTexture(new Rect((ventana.width - resplandorAncho) * 0.5f,
                    logoRect.center.y - resplandorAlto * 0.5f,
                    resplandorAncho, resplandorAlto), texturaResplandor,
                    ScaleMode.StretchToFill, true);
                GUI.color = Color.white;
                GUI.DrawTexture(logoRect, imagenFondo, ScaleMode.ScaleToFit, true);
            }
            GUI.EndGroup();

            float restante = Mathf.Max(0f, duracionCreditos - transcurrido);
            int minutosRestantes = Mathf.FloorToInt(restante / 60f);
            int segundosRestantes = Mathf.FloorToInt(restante % 60f);
            int minutosTotal = Mathf.FloorToInt(duracionCreditos / 60f);
            int segundosTotal = Mathf.FloorToInt(duracionCreditos % 60f);
            float barraX = panel.x + margen;
            float barraY = panel.y + alto - 34f * escala;
            float barraAncho = ancho - margen * 2f;
            GUI.color = new Color(0.1f, 0.12f, 0.17f, 1f);
            GUI.DrawTexture(new Rect(barraX, barraY, barraAncho, 7f * escala), Texture2D.whiteTexture);
            GUI.color = Color.Lerp(new Color(0.28f, 0.95f, 0.52f),
                new Color(1f, 0.75f, 0.27f), progreso);
            GUI.DrawTexture(new Rect(barraX, barraY, barraAncho * progreso, 7f * escala), Texture2D.whiteTexture);
            GUI.color = Color.white;
            GUI.Label(new Rect(panel.x + margen, panel.y + alto - 27f * escala,
                barraAncho, 22f * escala),
                "Duración " + minutosTotal.ToString("00") + ":" + segundosTotal.ToString("00") +
                "   •   Quedan " + minutosRestantes.ToString("00") + ":" +
                segundosRestantes.ToString("00") + "   •   ESC para salir", estiloTextoCreditos);
        }

        private void DibujarLucesCreditos(Rect panel)
        {
            if (texturaResplandor == null) texturaResplandor = CrearTexturaResplandor();
            float pulso = 0.6f + Mathf.Sin(Time.unscaledTime * 1.8f) * 0.2f;
            GUI.color = new Color(0.12f, 0.94f, 0.48f, 0.24f * pulso);
            GUI.DrawTexture(new Rect(panel.x - panel.width * 0.12f,
                panel.y + panel.height * 0.12f, panel.width * 0.55f, panel.height * 0.55f),
                texturaResplandor, ScaleMode.StretchToFill, true);
            GUI.color = new Color(0.56f, 0.38f, 1f, 0.2f * pulso);
            GUI.DrawTexture(new Rect(panel.x + panel.width * 0.54f,
                panel.y + panel.height * 0.38f, panel.width * 0.56f, panel.height * 0.56f),
                texturaResplandor, ScaleMode.StretchToFill, true);
            GUI.color = Color.white;
        }

        private static Texture2D CrearTexturaResplandor()
        {
            const int lado = 64;
            Texture2D textura = new Texture2D(lado, lado, TextureFormat.RGBA32, false);
            textura.name = "Resplandor suave de créditos";
            textura.hideFlags = HideFlags.HideAndDontSave;
            Color[] pixeles = new Color[lado * lado];
            for (int y = 0; y < lado; y++)
            for (int x = 0; x < lado; x++)
            {
                float dx = (x + 0.5f) / lado * 2f - 1f;
                float dy = (y + 0.5f) / lado * 2f - 1f;
                float intensidad = Mathf.Clamp01(1f - Mathf.Sqrt(dx * dx + dy * dy));
                pixeles[y * lado + x] = new Color(1f, 1f, 1f, intensidad * intensidad * 0.8f);
            }
            textura.SetPixels(pixeles);
            textura.Apply();
            return textura;
        }

        private void DibujarOpciones(float escala)
        {
            float ancho = Mathf.Min(640f * escala, Screen.width * 0.92f);
            float alto = 390f * escala;
            Rect panel = new Rect((Screen.width - ancho) * 0.5f,
                (Screen.height - alto) * 0.5f, ancho, alto);
            DibujarPanel(panel);

            estiloTituloOpciones.fontSize = Mathf.RoundToInt(42f * escala);
            estiloTexto.fontSize = Mathf.RoundToInt(22f * escala);
            estiloBoton.fontSize = Mathf.RoundToInt(24f * escala);
            GUI.Label(new Rect(panel.x + 28f * escala, panel.y + 35f * escala,
                ancho - 56f * escala, 60f * escala),
                "OPCIONES", estiloTituloOpciones);
            GUI.Label(new Rect(panel.x + 24f * escala, panel.y + 112f * escala,
                ancho - 48f * escala, 54f * escala),
                "Volumen general: " + Mathf.RoundToInt(volumen * 100f) + "%", estiloTexto);

            GUI.color = new Color(0.8f, 0.6f, 1f, 1f);
            volumen = GUI.HorizontalSlider(new Rect(panel.x + 80f * escala,
                panel.y + 182f * escala, ancho - 160f * escala, 24f * escala), volumen, 0f, 1f);
            GUI.color = Color.white;
            AudioListener.volume = volumen;

            float botonAncho = 300f * escala;
            if (GUI.Button(new Rect(panel.center.x - botonAncho * 0.5f,
                panel.y + 280f * escala, botonAncho, 64f * escala), "REGRESAR", estiloBoton))
                mostrarOpciones = false;
        }

        private static void DibujarPanel(Rect rect)
        {
            GUI.color = new Color(0.045f, 0.018f, 0.075f, 0.9f);
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = Color.white;
        }

        private void Jugar()
        {
            int indiceNivelInicial = SceneUtility.GetBuildIndexByScenePath(RutaNivelInicial);
            if (indiceNivelInicial < 0)
            {
                Debug.LogError("El nivel inicial no está habilitado en Build Settings: " + RutaNivelInicial);
                return;
            }

            // Conserva el menú visible mientras Unity termina la carga y cambia
            // siempre al nivel 1, sin depender de cuál escena esté activa en el editor.
            instancia = null;
            GameManager.IniciarPartidaNueva();
            Time.timeScale = 1f;
            AudioBosque.Instancia?.CambiarMusicaJuego();
            StartCoroutine(CargarNivelInicial(indiceNivelInicial));
        }

        private IEnumerator CargarNivelInicial(int indiceNivelInicial)
        {
            AsyncOperation carga = null;
            try
            {
                carga = SceneManager.LoadSceneAsync(indiceNivelInicial, LoadSceneMode.Single);
            }
            catch (Exception error)
            {
                Debug.LogException(error, this);
            }

            if (carga == null)
            {
                instancia = this;
                Time.timeScale = 0f;
                AudioBosque.Instancia?.CambiarMusicaMenu();
                yield break;
            }

            while (!carga.isDone)
                yield return null;

            Time.timeScale = 1f;
            Destroy(gameObject);
        }

        private void OnDestroy()
        {
            if (instancia == this) instancia = null;
        }
    }
}

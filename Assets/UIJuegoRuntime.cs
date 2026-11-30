using UnityEngine;

namespace ForestOfCurses
{
    /// <summary>
    /// Pausa e inventario de respaldo para niveles que no tengan la UI editable
    /// configurada en la escena.
    /// </summary>
    public class UIJuegoRuntime : MonoBehaviour
    {
        private GameManager gestor;
        private bool pausaAbierta;
        private bool inventarioAbierto;
        private bool opcionesAbiertas;
        private float volumen = 1f;
        private GUIStyle titulo;
        private GUIStyle texto;

        private void Awake()
        {
            gestor = GetComponent<GameManager>();
            if (gestor == null) gestor = GameManager.Instancia;
            volumen = AudioListener.volume;
        }

        private void Update()
        {
            if (gestor == null) gestor = GameManager.Instancia;
            if (gestor == null || MenuPrincipal.MenuAbierto || gestor.PartidaTerminada) return;

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (inventarioAbierto)
                    inventarioAbierto = false;
                else if (pausaAbierta)
                {
                    if (opcionesAbiertas) opcionesAbiertas = false;
                    else Reanudar();
                }
                else
                    Pausar();
            }

            if (Input.GetKeyDown(KeyCode.I) && !pausaAbierta)
                inventarioAbierto = !inventarioAbierto;
        }

        private void OnGUI()
        {
            if (!Application.isPlaying || gestor == null ||
                MenuPrincipal.MenuAbierto || gestor.PartidaTerminada) return;

            PrepararEstilos();
            float escala = Mathf.Clamp(Mathf.Min(Screen.width / 1920f, Screen.height / 1080f), 0.65f, 1.35f);
            GUI.depth = -80;

            if (!pausaAbierta && !inventarioAbierto)
            {
                if (GUI.Button(new Rect(20f * escala, 20f * escala, 145f * escala, 48f * escala), "Pausa"))
                    Pausar();
                if (GUI.Button(new Rect(175f * escala, 20f * escala, 185f * escala, 48f * escala), "Inventario"))
                    inventarioAbierto = true;
                return;
            }

            GUI.color = new Color(0f, 0f, 0f, 0.72f);
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = Color.white;

            float ancho = 560f * escala;
            float alto = (inventarioAbierto ? 480f : 430f) * escala;
            Rect tarjeta = new Rect((Screen.width - ancho) * 0.5f, (Screen.height - alto) * 0.5f, ancho, alto);
            GUI.color = new Color(0.08f, 0.13f, 0.1f, 0.98f);
            GUI.DrawTexture(tarjeta, Texture2D.whiteTexture);
            GUI.color = Color.white;

            GUILayout.BeginArea(new Rect(tarjeta.x + 28f * escala, tarjeta.y + 22f * escala,
                tarjeta.width - 56f * escala, tarjeta.height - 44f * escala));
            GUILayout.Label(inventarioAbierto ? "INVENTARIO" : opcionesAbiertas ? "OPCIONES" : "PAUSA", titulo);
            GUILayout.Space(20f * escala);

            if (inventarioAbierto)
            {
                DibujarArticulo("Poción de curación", escala);
                DibujarArticulo("Fragmento del libro mágico", escala);
                DibujarArticulo("Llaves", escala);
                DibujarArticulo("Enemigos derrotados", escala);
                GUILayout.FlexibleSpace();
                if (GUILayout.Button("Cerrar inventario  [I / Esc]", GUILayout.Height(48f * escala)))
                    inventarioAbierto = false;
            }
            else if (opcionesAbiertas)
            {
                GUILayout.Label("Volumen general: " + Mathf.RoundToInt(volumen * 100f) + "%", texto);
                float nuevoVolumen = GUILayout.HorizontalSlider(volumen, 0f, 1f, GUILayout.Height(32f * escala));
                if (!Mathf.Approximately(volumen, nuevoVolumen))
                {
                    volumen = nuevoVolumen;
                    AudioListener.volume = volumen;
                }
                GUILayout.FlexibleSpace();
                if (GUILayout.Button("Regresar", GUILayout.Height(48f * escala))) opcionesAbiertas = false;
            }
            else
            {
                if (GUILayout.Button("Reanudar  [Esc]", GUILayout.Height(48f * escala))) Reanudar();
                GUILayout.Space(10f * escala);
                if (GUILayout.Button("Inventario  [I]", GUILayout.Height(48f * escala)))
                {
                    pausaAbierta = false;
                    inventarioAbierto = true;
                    Time.timeScale = 1f;
                }
                GUILayout.Space(10f * escala);
                if (GUILayout.Button("Opciones", GUILayout.Height(48f * escala))) opcionesAbiertas = true;
                GUILayout.Space(10f * escala);
                if (GUILayout.Button("Menú principal", GUILayout.Height(48f * escala)))
                {
                    Reanudar();
                    MenuPrincipal.MostrarMenuPrincipal();
                }
            }

            GUILayout.EndArea();
        }

        private void DibujarArticulo(string id, float escala)
        {
            string nombre = gestor.NombreDeObjeto(id);
            if (string.IsNullOrWhiteSpace(nombre)) nombre = id;
            GUILayout.Label(nombre + "    Cantidad: " + gestor.CantidadDeObjeto(id), texto,
                GUILayout.Height(48f * escala));
        }

        private void Pausar()
        {
            if (gestor != null && gestor.PartidaTerminada) return;
            pausaAbierta = true;
            inventarioAbierto = false;
            opcionesAbiertas = false;
            Time.timeScale = 0f;
        }

        private void Reanudar()
        {
            pausaAbierta = false;
            inventarioAbierto = false;
            opcionesAbiertas = false;
            Time.timeScale = 1f;
        }

        private void PrepararEstilos()
        {
            if (titulo != null) return;
            titulo = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontStyle = FontStyle.Bold,
                normal = { textColor = new Color(1f, 0.84f, 0.48f) }
            };
            texto = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                wordWrap = true,
                normal = { textColor = Color.white }
            };
        }
    }
}

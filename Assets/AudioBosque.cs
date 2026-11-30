using UnityEngine;
using UnityEngine.SceneManagement;

namespace ForestOfCurses
{
    // Música del menú y del nivel desde archivos de audio; efectos locales sencillos.
    public class AudioBosque : MonoBehaviour
    {
        public static AudioBosque Instancia { get; private set; }
        public static bool MenuAbierto => MenuPrincipal.MenuAbierto;

        /// <summary>Garantiza una instancia persistente incluso al iniciar desde una escena.</summary>
        public static AudioBosque AsegurarInstancia()
        {
            if (Instancia != null) return Instancia;

            GameObject raiz = new GameObject("Audio del juego");
            DontDestroyOnLoad(raiz);
            return raiz.AddComponent<AudioBosque>();
        }

        private AudioSource musica;
        private AudioSource efectos;
        private AudioClip musicaMenu;
        private AudioClip musicaNivel1;
        private AudioClip musicaCreditos;
        private AudioClip salto;
        private AudioClip ataque;
        private AudioClip dano;

        public float DuracionMusicaCreditos
        {
            get
            {
                if (musicaCreditos == null)
                    musicaCreditos = Resources.Load<AudioClip>("CreditosEquipo");
                return musicaCreditos != null && musicaCreditos.length > 0f
                    ? musicaCreditos.length
                    : 181f;
            }
        }

        private void Awake()
        {
            if (Instancia != null && Instancia != this)
            {
                Destroy(gameObject);
                return;
            }

            Instancia = this;
            DontDestroyOnLoad(gameObject);
            AudioListener escucha = GetComponent<AudioListener>();
            if (escucha == null) escucha = gameObject.AddComponent<AudioListener>();
            escucha.enabled = true;
            SceneManager.sceneLoaded -= AlCargarEscena;
            SceneManager.sceneLoaded += AlCargarEscena;
            musica = GetComponent<AudioSource>();
            if (musica == null) musica = gameObject.AddComponent<AudioSource>();
            musica.enabled = true;
            musica.mute = false;
            musica.playOnAwake = false;
            musica.loop = true;
            musica.spatialBlend = 0f;
            musica.ignoreListenerPause = true;

            musicaMenu = Resources.Load<AudioClip>("MenuForest");
            musicaNivel1 = Resources.Load<AudioClip>("Nivel1Forest");
            musicaCreditos = Resources.Load<AudioClip>("CreditosEquipo");
            if (MenuAbierto)
            {
                if (musicaMenu == null)
                    Debug.LogError("No se encontró Assets/Resources/MenuForest.ogg.", this);
                else
                    CambiarMusicaMenu();
            }
            else
                AplicarMusicaDeEscena(SceneManager.GetActiveScene());

            efectos = GetComponent<AudioSource>();
            if (efectos == musica) efectos = null;
            if (efectos == null) efectos = gameObject.AddComponent<AudioSource>();
            efectos.enabled = true;
            efectos.mute = false;
            efectos.playOnAwake = false;
            efectos.spatialBlend = 0f;
            salto = CrearTono("Salto", 300f, 620f, 0.22f);
            ataque = CrearTono("Ataque", 820f, 1180f, 0.12f);
            dano = CrearImpacto();
        }

        public void SonidoSalto() { efectos?.PlayOneShot(salto, 0.45f); }
        public void SonidoAtaque() { efectos?.PlayOneShot(ataque, 0.35f); }

        public void SonidoDano()
        {
            if (efectos != null && dano != null)
                efectos.PlayOneShot(dano, 0.85f);
        }

        public void CambiarMusicaMenu()
        {
            ReproducirMusica(musicaMenu, 0.65f);
        }

        public void CambiarMusicaJuego()
        {
            ReproducirMusica(musicaNivel1, 0.65f);
        }

        public void CambiarMusicaNivel2()
        {
            // Nivel 2 usa explícitamente el mismo tema estable del nivel 1.
            ReproducirMusica(musicaNivel1, 0.65f);
        }

        private void AlCargarEscena(Scene escena, LoadSceneMode modo)
        {
            if (MenuAbierto) return;
            AplicarMusicaDeEscena(escena);
        }

        private void AplicarMusicaDeEscena(Scene escena)
        {
            string nombre = escena.name.ToLowerInvariant();
            if (nombre.Contains("credito") || nombre.Contains("credits"))
                CambiarMusicaCreditos();
            else if (nombre == "nivel 2")
                CambiarMusicaNivel2();
            else if (nombre == "nivel 1")
                CambiarMusicaJuego();
            else if (MenuAbierto)
                CambiarMusicaMenu();
            else
                PararMusica();
        }

        private void PararMusica()
        {
            if (musica == null) return;
            musica.Stop();
            musica.clip = null;
        }

        public void CambiarMusicaCreditos()
        {
            if (musicaCreditos == null)
                musicaCreditos = Resources.Load<AudioClip>("CreditosEquipo");
            if (musicaCreditos == null)
            {
                Debug.LogError("No se encontró Assets/Resources/CreditosEquipo.mp3.", this);
                return;
            }
            ReproducirMusica(musicaCreditos, 0.65f, false);
        }

        private void ReproducirMusica(AudioClip pista, float volumen, bool repetir = true)
        {
            if (musica == null)
            {
                Debug.LogError("No está disponible el reproductor de música persistente.", this);
                return;
            }
            if (pista == null)
            {
                Debug.LogError("No se pudo cargar la pista solicitada desde Assets/Resources.", this);
                return;
            }
            if (musica.clip == pista && musica.isPlaying && musica.loop == repetir)
            {
                musica.volume = volumen;
                return;
            }

            musica.Stop();
            musica.clip = pista;
            musica.volume = volumen;
            musica.loop = repetir;
            musica.Play();
            if (!musica.isPlaying)
                Debug.LogError("Unity no inició la reproducción de la pista de música.", this);
        }

        public void ReanudarMusicaDeEscenaActual()
        {
            AplicarMusicaDeEscena(SceneManager.GetActiveScene());
        }

        private void OnApplicationFocus(bool tieneFoco)
        {
            if (tieneFoco && musica != null && !musica.isPlaying)
                ReanudarMusicaDeEscenaActual();
        }

        private void OnApplicationPause(bool pausada)
        {
            if (!pausada && musica != null && !musica.isPlaying)
                ReanudarMusicaDeEscenaActual();
        }

        private static AudioClip CrearTono(string nombre, float inicioHz, float finHz, float duracion)
        {
            const int frecuenciaMuestreo = 22050;
            int cantidad = Mathf.CeilToInt(frecuenciaMuestreo * duracion);
            float[] muestras = new float[cantidad];
            for (int i = 0; i < cantidad; i++)
            {
                float t = (float)i / frecuenciaMuestreo;
                float progreso = t / duracion;
                float hz = Mathf.Lerp(inicioHz, finHz, progreso);
                float fade = Mathf.Min(1f, t / 0.005f, (duracion - t) / 0.005f);
                float envolvente = Mathf.Pow(1f - progreso, 2f) * Mathf.Clamp01(fade);
                muestras[i] = Mathf.Sin(2f * Mathf.PI * hz * t) * envolvente * 0.6f;
            }

            AudioClip clip = AudioClip.Create(nombre, cantidad, 1, frecuenciaMuestreo, false);
            clip.SetData(muestras, 0);
            return clip;
        }

        private static AudioClip CrearImpacto()
        {
            const int frecuenciaMuestreo = 22050;
            const float duracion = 0.28f;
            int cantidad = Mathf.CeilToInt(frecuenciaMuestreo * duracion);
            float[] muestras = new float[cantidad];
            for (int i = 0; i < cantidad; i++)
            {
                float t = (float)i / frecuenciaMuestreo;
                float envolvente = Mathf.Exp(-t * 18f) * Mathf.Clamp01(1f - t / duracion);
                float tonoGrave = Mathf.Sin(2f * Mathf.PI * Mathf.Lerp(125f, 68f, t / duracion) * t);
                float golpe = Random.Range(-1f, 1f);
                muestras[i] = (tonoGrave * 0.65f + golpe * 0.35f) * envolvente * 0.8f;
            }

            AudioClip clip = AudioClip.Create("Golpe de daño", cantidad, 1,
                frecuenciaMuestreo, false);
            clip.SetData(muestras, 0);
            return clip;
        }

        private void OnDestroy()
        {
            if (Instancia != this) return;
            SceneManager.sceneLoaded -= AlCargarEscena;
            Instancia = null;
        }
    }
}

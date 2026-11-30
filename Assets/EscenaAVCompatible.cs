using UnityEngine;
using UnityEngine.SceneManagement;

namespace ForestOfCurses
{
    /// <summary>Garantiza cámara y listener activos tras cada carga de escena.</summary>
    internal static class EscenaAVCompatible
    {
        private static Camera camaraDeRespaldo;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Registrar()
        {
            SceneManager.sceneLoaded -= AlCargarEscena;
            SceneManager.sceneLoaded += AlCargarEscena;
            CrearCamaraDeArranque();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void RevisarEscenaInicial()
        {
            AsegurarSalidaVisualYDeAudio();
        }

        private static void AlCargarEscena(Scene escena, LoadSceneMode modo)
        {
            AsegurarSalidaVisualYDeAudio();
        }

        private static void AsegurarSalidaVisualYDeAudio()
        {
            Camera[] camaras = Object.FindObjectsOfType<Camera>(true);
            Scene escenaActiva = SceneManager.GetActiveScene();
            Camera principal = null;
            foreach (Camera camara in camaras)
            {
                if (camara == null || camara.gameObject.scene != escenaActiva) continue;
                if (principal == null || camara.CompareTag("MainCamera")) principal = camara;
                if (camara.CompareTag("MainCamera")) break;
            }
            if (principal == null)
            {
                principal = camaraDeRespaldo;
                if (principal == null)
                {
                    foreach (Camera camara in camaras)
                    {
                        if (camara == null) continue;
                        principal = camara;
                        break;
                    }
                }
            }

            if (principal == null)
            {
                CrearCamaraDeArranque();
                principal = camaraDeRespaldo;
            }

            if (principal != null)
            {
                principal.gameObject.SetActive(true);
                principal.enabled = true;
                if (!principal.CompareTag("MainCamera")) principal.tag = "MainCamera";
                principal.targetDisplay = 0;
                principal.rect = new Rect(0f, 0f, 1f, 1f);
                if (principal.cullingMask == 0) principal.cullingMask = -1;
                CameraFollow seguimiento = principal.GetComponent<CameraFollow>();
                if (seguimiento == null) principal.gameObject.AddComponent<CameraFollow>();
                else seguimiento.enabled = true;
            }

            // El listener vive en el objeto de audio persistente, nunca en las cámaras
            // de escena. Así no hay un frame de duplicación durante los cambios de nivel.
            AudioBosque audio = AudioBosque.AsegurarInstancia();
            AudioListener listenerPrincipal = audio.GetComponent<AudioListener>();
            AudioListener[] listeners = Object.FindObjectsOfType<AudioListener>(true);
            foreach (AudioListener listener in listeners)
            {
                if (listener == null || listener == listenerPrincipal) continue;
                listener.enabled = false;
            }

            if (principal != camaraDeRespaldo && camaraDeRespaldo != null)
            {
                Object.Destroy(camaraDeRespaldo.gameObject);
                camaraDeRespaldo = null;
            }
        }

        private static void CrearCamaraDeArranque()
        {
            if (camaraDeRespaldo != null) return;
            GameObject objetoCamara = new GameObject("Cámara de arranque");
            objetoCamara.tag = "MainCamera";
            objetoCamara.transform.position = new Vector3(0f, 0f, -10f);
            camaraDeRespaldo = objetoCamara.AddComponent<Camera>();
            camaraDeRespaldo.orthographic = true;
            camaraDeRespaldo.depth = -100f;
            camaraDeRespaldo.clearFlags = CameraClearFlags.SolidColor;
            camaraDeRespaldo.backgroundColor = Color.black;
            Object.DontDestroyOnLoad(objetoCamara);
        }
    }
}

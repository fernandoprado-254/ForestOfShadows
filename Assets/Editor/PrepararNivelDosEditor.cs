#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using ForestOfCurses;

namespace ForestOfCurses.Editor
{
    /// <summary>
    /// Mantiene Nivel 2 como contenido normal de escena para que lo creado se vea
    /// y pueda moverse desde el modo de edición y desde el modo de juego.
    /// </summary>
    [InitializeOnLoad]
    internal static class PrepararNivelDosEditor
    {
        private const string RutaNivel1 = "Assets/Scenes/nivel 1.unity";
        private const string RutaNivel2 = "Assets/Scenes/nivel 2.unity";
        private const string RutaImagenFondo = "Assets/Resources/Nivel2Fondo.jpg";
        private static bool preparandoEscena;

        static PrepararNivelDosEditor()
        {
            EditorSceneManager.sceneOpened -= AlAbrirEscena;
            EditorSceneManager.sceneOpened += AlAbrirEscena;
            EditorApplication.delayCall += PrepararEscenaActiva;
        }

        private static void PrepararEscenaActiva()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            AsegurarEscenasEnBuild();

            Scene activa = SceneManager.GetActiveScene();
            if (EsNivelDelProyecto(activa))
                RepararFisicaDeEscena(activa);
            Scene nivel2 = SceneManager.GetSceneByPath(RutaNivel2);
            bool abrirTemporalmente = !nivel2.IsValid() || !nivel2.isLoaded;
            if (abrirTemporalmente &&
                AssetDatabase.LoadAssetAtPath<SceneAsset>(RutaNivel2) != null)
            {
                preparandoEscena = true;
                try
                {
                    nivel2 = EditorSceneManager.OpenScene(RutaNivel2, OpenSceneMode.Additive);
                }
                finally
                {
                    preparandoEscena = false;
                }
            }

            if (nivel2.IsValid() && nivel2.isLoaded)
            {
                RepararFisicaDeEscena(nivel2);
                PrepararNivel2(nivel2);
            }

            Scene nivel1 = SceneManager.GetSceneByPath(RutaNivel1);
            bool abrirNivel1Temporalmente = !nivel1.IsValid() || !nivel1.isLoaded;
            if (abrirNivel1Temporalmente &&
                AssetDatabase.LoadAssetAtPath<SceneAsset>(RutaNivel1) != null)
            {
                preparandoEscena = true;
                try
                {
                    nivel1 = EditorSceneManager.OpenScene(RutaNivel1, OpenSceneMode.Additive);
                }
                finally
                {
                    preparandoEscena = false;
                }
            }
            if (nivel1.IsValid() && nivel1.isLoaded)
                RepararFisicaDeEscena(nivel1);
            if (abrirNivel1Temporalmente && nivel1.IsValid() && nivel1.isLoaded)
                EditorSceneManager.CloseScene(nivel1, true);

            if (abrirTemporalmente && nivel2.IsValid() && nivel2.isLoaded)
                EditorSceneManager.CloseScene(nivel2, true);
            if (activa.IsValid() && activa.isLoaded)
                SceneManager.SetActiveScene(activa);
        }

        private static void AlAbrirEscena(Scene escena, OpenSceneMode modo)
        {
            if (preparandoEscena || EditorApplication.isPlayingOrWillChangePlaymode) return;
            AsegurarEscenasEnBuild();
            if (EsNivelDelProyecto(escena))
                RepararFisicaDeEscena(escena);
            if (escena.path == RutaNivel2)
                PrepararNivel2(escena);
        }

        private static bool EsNivelDelProyecto(Scene escena)
        {
            return escena.IsValid() &&
                (escena.path == RutaNivel1 || escena.path == RutaNivel2);
        }

        private static void RepararFisicaDeEscena(Scene escena)
        {
            if (!escena.IsValid() || !escena.isLoaded) return;
            bool cambio = false;
            int capaSuelo = LayerMask.NameToLayer("Ground");

            foreach (GameObject raiz in escena.GetRootGameObjects())
            {
                foreach (Transform nodo in raiz.GetComponentsInChildren<Transform>(true))
                {
                    string nombre = nodo.name;
                    bool esSuelo = nombre.StartsWith("Suelo", System.StringComparison.OrdinalIgnoreCase) ||
                                   nombre.StartsWith("Piso", System.StringComparison.OrdinalIgnoreCase);
                    if (esSuelo)
                    {
                        if (capaSuelo >= 0 && nodo.gameObject.layer != capaSuelo)
                        {
                            nodo.gameObject.layer = capaSuelo;
                            cambio = true;
                        }

                        foreach (Collider2D colision in nodo.GetComponents<Collider2D>())
                        {
                            if (colision == null || !(colision is BoxCollider2D)) continue;
                            if (colision.isTrigger)
                            {
                                colision.isTrigger = false;
                                cambio = true;
                            }

                            BoxCollider2D caja = (BoxCollider2D)colision;
                            SpriteRenderer imagenSuelo = nodo.GetComponent<SpriteRenderer>();
                            if (imagenSuelo != null && imagenSuelo.sprite != null)
                            {
                                Vector2 tamanoVisible = imagenSuelo.drawMode == SpriteDrawMode.Simple
                                    ? (Vector2)imagenSuelo.sprite.bounds.size
                                    : imagenSuelo.size;
                                if ((caja.size - tamanoVisible).sqrMagnitude > 0.0004f)
                                {
                                    caja.size = tamanoVisible;
                                    cambio = true;
                                }
                            }
                            if (caja.bounds.size.x <= caja.bounds.size.y * 1.5f) continue;
                            if (!caja.usedByEffector)
                            {
                                caja.usedByEffector = true;
                                cambio = true;
                            }

                            PlatformEffector2D efector = nodo.GetComponent<PlatformEffector2D>();
                            if (efector == null)
                            {
                                efector = Undo.AddComponent<PlatformEffector2D>(nodo.gameObject);
                                cambio = true;
                            }
                            if (!efector.useOneWay || efector.useOneWayGrouping ||
                                !Mathf.Approximately(efector.surfaceArc, 180f))
                            {
                                efector.useOneWay = true;
                                efector.useOneWayGrouping = false;
                                efector.surfaceArc = 180f;
                                cambio = true;
                            }
                        }
                    }

                    JefeSlime jefe = nodo.GetComponent<JefeSlime>();
                    if (jefe != null)
                    {
                        Rigidbody2D cuerpo = nodo.GetComponent<Rigidbody2D>();
                        if (cuerpo == null)
                        {
                            cuerpo = Undo.AddComponent<Rigidbody2D>(nodo.gameObject);
                            cambio = true;
                        }
                        if (cuerpo.bodyType != RigidbodyType2D.Dynamic ||
                            !Mathf.Approximately(cuerpo.gravityScale, 4f) ||
                            !cuerpo.freezeRotation ||
                            cuerpo.collisionDetectionMode != CollisionDetectionMode2D.Continuous)
                        {
                            cuerpo.bodyType = RigidbodyType2D.Dynamic;
                            cuerpo.gravityScale = 4f;
                            cuerpo.freezeRotation = true;
                            cuerpo.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
                            cuerpo.interpolation = RigidbodyInterpolation2D.Interpolate;
                            cambio = true;
                        }
                        foreach (Collider2D colision in nodo.GetComponents<Collider2D>())
                            if (colision != null && colision.isTrigger)
                            {
                                colision.isTrigger = false;
                                cambio = true;
                            }
                    }
                }
            }

            if (ActualizarSpritesPrincipales(escena)) cambio = true;
            if (AsegurarUIJuegoEditable(escena)) cambio = true;

            if (cambio)
            {
                EditorSceneManager.MarkSceneDirty(escena);
                EditorSceneManager.SaveScene(escena);
            }
        }

        private static bool AsegurarUIJuegoEditable(Scene escena)
        {
            if (BuscarComponente<UIJuegoEditable>(escena) != null) return false;
            GameManager gestor = BuscarComponente<GameManager>(escena);
            if (gestor == null) return false;

            GameObject lienzoObjeto = new GameObject("UI editable de pausa e inventario",
                typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler),
                typeof(GraphicRaycaster), typeof(UIJuegoEditable));
            SceneManager.MoveGameObjectToScene(lienzoObjeto, escena);
            Canvas lienzo = lienzoObjeto.GetComponent<Canvas>();
            lienzo.renderMode = RenderMode.ScreenSpaceOverlay;
            lienzo.sortingOrder = 30;
            CanvasScaler escalador = lienzoObjeto.GetComponent<CanvasScaler>();
            escalador.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            escalador.referenceResolution = new Vector2(1920f, 1080f);
            escalador.matchWidthOrHeight = 0.5f;

            GameObject pausa = CrearPanel(lienzoObjeto.transform, "Panel pausa editable",
                new Color(0f, 0f, 0f, 0.58f), true);
            GameObject tarjetaPausa = CrearPanel(pausa.transform, "Tarjeta pausa",
                new Color(0.045f, 0.075f, 0.065f, 0.98f), false);
            AjustarRect(tarjetaPausa, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(520f, 430f));
            CrearTexto(tarjetaPausa.transform, "Título pausa", "PAUSA",
                new Vector2(0f, 151f), new Vector2(440f, 64f), 42, new Color(1f, 0.84f, 0.48f), true);
            Button reanudar = CrearBoton(tarjetaPausa.transform, "Botón reanudar", "Reanudar",
                new Vector2(0f, 60f), new Vector2(330f, 58f));
            Button opcionesBoton = CrearBoton(tarjetaPausa.transform, "Botón opciones pausa", "Opciones",
                new Vector2(0f, -18f), new Vector2(330f, 58f));
            Button menuBoton = CrearBoton(tarjetaPausa.transform, "Botón menú principal", "Menú principal",
                new Vector2(0f, -96f), new Vector2(330f, 58f));

            GameObject opciones = CrearPanel(lienzoObjeto.transform, "Panel opciones pausa",
                new Color(0f, 0f, 0f, 0.58f), false);
            GameObject tarjetaOpciones = CrearPanel(opciones.transform, "Tarjeta opciones pausa",
                new Color(0.045f, 0.075f, 0.065f, 0.98f), false);
            AjustarRect(tarjetaOpciones, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(560f, 390f));
            CrearTexto(tarjetaOpciones.transform, "Título opciones pausa", "OPCIONES",
                new Vector2(0f, 126f), new Vector2(480f, 60f), 36, new Color(1f, 0.84f, 0.48f), true);
            Text volumenEtiqueta = CrearTexto(tarjetaOpciones.transform, "Texto volumen pausa",
                "Volumen general: 100%", new Vector2(0f, 52f), new Vector2(450f, 44f),
                23, Color.white, false);
            Slider sliderVolumen = CrearSlider(tarjetaOpciones.transform,
                new Vector2(0f, -22f), new Vector2(420f, 28f));
            Button regresarBoton = CrearBoton(tarjetaOpciones.transform,
                "Botón regresar opciones pausa", "Regresar",
                new Vector2(0f, -116f), new Vector2(300f, 58f));

            GameObject inventario = CrearPanel(lienzoObjeto.transform, "Panel inventario editable",
                new Color(0f, 0f, 0f, 0.62f), false);
            GameObject tarjetaInventario = CrearPanel(inventario.transform, "Tarjeta inventario",
                new Color(0.055f, 0.075f, 0.09f, 0.98f), false);
            AjustarRect(tarjetaInventario, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(760f, 500f));
            CrearTexto(tarjetaInventario.transform, "Título inventario", "INVENTARIO",
                new Vector2(0f, 207f), new Vector2(600f, 50f), 30, new Color(1f, 0.84f, 0.48f), true);
            Button cerrarInventario = CrearBoton(tarjetaInventario.transform,
                "Botón cerrar inventario", "Cerrar [I]",
                new Vector2(0f, -210f), new Vector2(250f, 48f));
            Text descripcion = CrearTexto(tarjetaInventario.transform, "Descripción artículo",
                "Pasa el cursor sobre un artículo para ver su descripción.",
                new Vector2(0f, -144f), new Vector2(660f, 72f), 17, Color.white, false);
            descripcion.horizontalOverflow = HorizontalWrapMode.Wrap;
            descripcion.verticalOverflow = VerticalWrapMode.Overflow;

            var slots = new List<InventarioArticuloUI>();
            TextAsset archivoCatalogo = AssetDatabase.LoadAssetAtPath<TextAsset>(
                "Assets/Resources/DescripcionesRecolectables.json");
            GameManager.CatalogoRecolectables catalogo = archivoCatalogo != null
                ? JsonUtility.FromJson<GameManager.CatalogoRecolectables>(archivoCatalogo.text)
                : null;
            if (catalogo != null && catalogo.objetos != null)
            {
                for (int i = 0; i < catalogo.objetos.Length; i++)
                {
                    DescripcionRecolectable objeto = catalogo.objetos[i];
                    if (objeto == null || string.IsNullOrWhiteSpace(objeto.id)) continue;
                    int columna = i % 2;
                    int fila = i / 2;
                    Vector2 posicion = new Vector2(columna == 0 ? -178f : 178f,
                        126f - fila * 78f);
                    Button slotBoton = CrearBoton(tarjetaInventario.transform,
                        "Artículo " + objeto.nombre, objeto.nombre + "\nCantidad: 0",
                        posicion, new Vector2(330f, 64f));
                    Text etiqueta = slotBoton.GetComponentInChildren<Text>();
                    InventarioArticuloUI articuloUI = slotBoton.gameObject
                        .AddComponent<InventarioArticuloUI>();
                    articuloUI.Configurar(null, descripcion, objeto.id, etiqueta);
                    slots.Add(articuloUI);
                }
            }

            Button pausaBoton = CrearBoton(lienzoObjeto.transform, "Botón pausa superior", "",
                Vector2.zero, new Vector2(54f, 54f), new Vector2(1f, 1f),
                new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-20f, -20f));
            CrearBarraIcono(pausaBoton.transform, "Barra pausa izquierda", new Vector2(-5f, 0f));
            CrearBarraIcono(pausaBoton.transform, "Barra pausa derecha", new Vector2(5f, 0f));
            Button inventarioBoton = CrearBoton(lienzoObjeto.transform,
                "Botón inventario superior", "INVENTARIO [I]",
                Vector2.zero, new Vector2(190f, 44f), new Vector2(1f, 1f),
                new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-20f, -82f));

            GameObject controladorObjeto = lienzoObjeto;
            UIJuegoEditable controlador = controladorObjeto.GetComponent<UIJuegoEditable>();
            controlador.Configurar(gestor, pausa, opciones, inventario, pausaBoton,
                inventarioBoton, reanudar, opcionesBoton, menuBoton, regresarBoton,
                cerrarInventario, sliderVolumen, volumenEtiqueta, descripcion, slots.ToArray());
            EditorUtility.SetDirty(controlador);
            EditorUtility.SetDirty(lienzoObjeto);

            if (BuscarComponente<EventSystem>(escena) == null)
            {
                GameObject eventos = new GameObject("EventSystem", typeof(EventSystem),
                    typeof(StandaloneInputModule));
                SceneManager.MoveGameObjectToScene(eventos, escena);
            }
            return true;
        }

        private static GameObject CrearPanel(Transform padre, string nombre, Color color,
            bool cubrirPantalla)
        {
            GameObject objeto = new GameObject(nombre, typeof(RectTransform), typeof(Image));
            objeto.transform.SetParent(padre, false);
            RectTransform rect = objeto.GetComponent<RectTransform>();
            if (cubrirPantalla)
                AjustarRect(objeto, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f),
                    Vector2.zero, Vector2.zero);
            else
                AjustarRect(objeto, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                    new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(520f, 430f));
            Image imagen = objeto.GetComponent<Image>();
            imagen.color = color;
            imagen.raycastTarget = true;
            return objeto;
        }

        private static void AjustarRect(GameObject objeto, Vector2 anclaMin, Vector2 anclaMax,
            Vector2 pivote, Vector2 posicion, Vector2 tamano)
        {
            RectTransform rect = objeto.GetComponent<RectTransform>();
            AjustarRect(rect, anclaMin, anclaMax, pivote, posicion, tamano);
        }

        private static void AjustarRect(RectTransform rect, Vector2 anclaMin, Vector2 anclaMax,
            Vector2 pivote, Vector2 posicion, Vector2 tamano)
        {
            rect.anchorMin = anclaMin;
            rect.anchorMax = anclaMax;
            rect.pivot = pivote;
            rect.anchoredPosition = posicion;
            rect.sizeDelta = tamano;
            if (anclaMin == Vector2.zero && anclaMax == Vector2.one)
            {
                rect.offsetMin = Vector2.zero;
                rect.offsetMax = Vector2.zero;
            }
        }

        private static Text CrearTexto(Transform padre, string nombre, string contenido,
            Vector2 posicion, Vector2 tamano, int fuente, Color color, bool negrita)
        {
            GameObject objeto = new GameObject(nombre, typeof(RectTransform), typeof(Text));
            objeto.transform.SetParent(padre, false);
            AjustarRect(objeto, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f), posicion, tamano);
            Text texto = objeto.GetComponent<Text>();
            texto.text = contenido;
            texto.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            texto.fontSize = fuente;
            texto.fontStyle = negrita ? FontStyle.Bold : FontStyle.Normal;
            texto.alignment = TextAnchor.MiddleCenter;
            texto.color = color;
            texto.raycastTarget = false;
            texto.horizontalOverflow = HorizontalWrapMode.Wrap;
            texto.verticalOverflow = VerticalWrapMode.Truncate;
            return texto;
        }

        private static Button CrearBoton(Transform padre, string nombre, string etiqueta,
            Vector2 posicion, Vector2 tamano, Vector2? anclaMin = null,
            Vector2? anclaMax = null, Vector2? pivote = null, Vector2? posicionAnclada = null)
        {
            GameObject objeto = new GameObject(nombre, typeof(RectTransform), typeof(Image), typeof(Button));
            objeto.transform.SetParent(padre, false);
            Vector2 min = anclaMin ?? new Vector2(0.5f, 0.5f);
            Vector2 max = anclaMax ?? new Vector2(0.5f, 0.5f);
            AjustarRect(objeto, min, max, pivote ?? new Vector2(0.5f, 0.5f),
                posicionAnclada ?? posicion, tamano);
            Image imagen = objeto.GetComponent<Image>();
            imagen.color = new Color(0.13f, 0.2f, 0.16f, 1f);
            Button boton = objeto.GetComponent<Button>();
            boton.targetGraphic = imagen;
            ColorBlock colores = boton.colors;
            colores.normalColor = new Color(0.16f, 0.25f, 0.19f, 1f);
            colores.highlightedColor = new Color(0.3f, 0.43f, 0.29f, 1f);
            colores.pressedColor = new Color(0.09f, 0.15f, 0.11f, 1f);
            boton.colors = colores;
            Text texto = CrearTexto(objeto.transform, "Texto", etiqueta, Vector2.zero,
                Vector2.zero, 22, Color.white, true);
            RectTransform textoRect = texto.GetComponent<RectTransform>();
            textoRect.anchorMin = Vector2.zero;
            textoRect.anchorMax = Vector2.one;
            textoRect.offsetMin = new Vector2(8f, 4f);
            textoRect.offsetMax = new Vector2(-8f, -4f);
            return boton;
        }

        private static Slider CrearSlider(Transform padre, Vector2 posicion, Vector2 tamano)
        {
            GameObject objeto = new GameObject("Control de volumen", typeof(RectTransform),
                typeof(Image), typeof(Slider));
            objeto.transform.SetParent(padre, false);
            AjustarRect(objeto, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f), posicion, tamano);
            Image fondo = objeto.GetComponent<Image>();
            fondo.color = new Color(0.1f, 0.14f, 0.12f, 1f);

            GameObject rellenoArea = new GameObject("Área de relleno", typeof(RectTransform));
            rellenoArea.transform.SetParent(objeto.transform, false);
            RectTransform areaRect = rellenoArea.GetComponent<RectTransform>();
            areaRect.anchorMin = Vector2.zero;
            areaRect.anchorMax = Vector2.one;
            areaRect.offsetMin = new Vector2(4f, 4f);
            areaRect.offsetMax = new Vector2(-4f, -4f);
            GameObject rellenoObjeto = new GameObject("Relleno", typeof(RectTransform), typeof(Image));
            rellenoObjeto.transform.SetParent(rellenoArea.transform, false);
            RectTransform rellenoRect = rellenoObjeto.GetComponent<RectTransform>();
            rellenoRect.anchorMin = Vector2.zero;
            rellenoRect.anchorMax = Vector2.one;
            rellenoRect.offsetMin = Vector2.zero;
            rellenoRect.offsetMax = Vector2.zero;
            Image relleno = rellenoObjeto.GetComponent<Image>();
            relleno.color = new Color(0.43f, 0.76f, 0.42f, 1f);

            GameObject mangoArea = new GameObject("Área del mango", typeof(RectTransform));
            mangoArea.transform.SetParent(objeto.transform, false);
            RectTransform mangoAreaRect = mangoArea.GetComponent<RectTransform>();
            mangoAreaRect.anchorMin = Vector2.zero;
            mangoAreaRect.anchorMax = Vector2.one;
            mangoAreaRect.offsetMin = Vector2.zero;
            mangoAreaRect.offsetMax = Vector2.zero;
            GameObject mangoObjeto = new GameObject("Mango", typeof(RectTransform), typeof(Image));
            mangoObjeto.transform.SetParent(mangoArea.transform, false);
            RectTransform mangoRect = mangoObjeto.GetComponent<RectTransform>();
            mangoRect.anchorMin = new Vector2(0f, 0.5f);
            mangoRect.anchorMax = new Vector2(0f, 0.5f);
            mangoRect.pivot = new Vector2(0.5f, 0.5f);
            mangoRect.sizeDelta = new Vector2(26f, 34f);
            Image mango = mangoObjeto.GetComponent<Image>();
            mango.color = new Color(0.94f, 0.82f, 0.53f, 1f);

            Slider slider = objeto.GetComponent<Slider>();
            slider.fillRect = rellenoRect;
            slider.handleRect = mangoRect;
            slider.targetGraphic = mango;
            slider.direction = Slider.Direction.LeftToRight;
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = 1f;
            return slider;
        }

        private static void CrearBarraIcono(Transform padre, string nombre, Vector2 posicion)
        {
            GameObject barra = new GameObject(nombre, typeof(RectTransform), typeof(Image));
            barra.transform.SetParent(padre, false);
            AjustarRect(barra, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f), posicion, new Vector2(5f, 20f));
            Image imagen = barra.GetComponent<Image>();
            imagen.color = Color.white;
            imagen.raycastTarget = false;
        }

        private static void AsegurarEscenasEnBuild()
        {
            var escenas = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            bool cambio = false;
            AgregarEscenaSiExiste(RutaNivel1, escenas, ref cambio);
            AgregarEscenaSiExiste(RutaNivel2, escenas, ref cambio);

            EditorBuildSettingsScene nivel1 = escenas.Find(escena => escena.path == RutaNivel1);
            EditorBuildSettingsScene nivel2 = escenas.Find(escena => escena.path == RutaNivel2);
            if (nivel1 != null && nivel2 != null)
            {
                bool ordenCorrecto = escenas.Count >= 2 &&
                    escenas[0].path == RutaNivel1 && escenas[0].enabled &&
                    escenas[1].path == RutaNivel2 && escenas[1].enabled;
                nivel1.enabled = true;
                nivel2.enabled = true;
                if (!ordenCorrecto)
                {
                    escenas.RemoveAll(escena => escena.path == RutaNivel1 || escena.path == RutaNivel2);
                    escenas.Insert(0, nivel1);
                    escenas.Insert(1, nivel2);
                    cambio = true;
                }
            }

            if (cambio) EditorBuildSettings.scenes = escenas.ToArray();
        }

        private static void AgregarEscenaSiExiste(string ruta,
            List<EditorBuildSettingsScene> escenas, ref bool cambio)
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ruta) == null) return;
            foreach (EditorBuildSettingsScene escena in escenas)
                if (escena.path == ruta) return;

            escenas.Add(new EditorBuildSettingsScene(ruta, true));
            cambio = true;
        }

        private static void PrepararNivel2(Scene escenaNivel2)
        {
            if (preparandoEscena || !escenaNivel2.IsValid() || !escenaNivel2.isLoaded) return;
            preparandoEscena = true;
            bool cambio = false;
            Scene escenaFuente = default;
            bool abrirFuente = false;

            try
            {
                Sprite imagen = PrepararSpriteFondo();
                if (imagen != null)
                {
                    FondoNivelDosEditable fondo = BuscarComponente<FondoNivelDosEditable>(escenaNivel2);
                    if (fondo == null)
                    {
                        GameObject objetoFondo = new GameObject("Fondo del nivel 2");
                        SceneManager.MoveGameObjectToScene(objetoFondo, escenaNivel2);
                        objetoFondo.transform.SetPositionAndRotation(new Vector3(0f, 0f, 10f),
                            Quaternion.identity);
                        fondo = objetoFondo.AddComponent<FondoNivelDosEditable>();
                        cambio = true;
                    }

                    fondo.Configurar(imagen);
                    EditorUtility.SetDirty(fondo);
                    EditorUtility.SetDirty(fondo.gameObject);
                    cambio = true;
                }

                Jugador jugador = BuscarComponente<Jugador>(escenaNivel2);
                if (jugador == null)
                {
                    escenaFuente = SceneManager.GetSceneByPath(RutaNivel1);
                    if (!escenaFuente.IsValid() || !escenaFuente.isLoaded)
                    {
                        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(RutaNivel1) != null)
                        {
                            escenaFuente = EditorSceneManager.OpenScene(RutaNivel1,
                                OpenSceneMode.Additive);
                            abrirFuente = true;
                        }
                    }

                    Jugador jugadorOriginal = escenaFuente.IsValid() && escenaFuente.isLoaded
                        ? BuscarComponente<Jugador>(escenaFuente)
                        : null;
                    if (jugadorOriginal != null)
                    {
                        GameObject copia = Object.Instantiate(jugadorOriginal.transform.root.gameObject);
                        copia.name = "Player";
                        SceneManager.MoveGameObjectToScene(copia, escenaNivel2);
                        copia.transform.SetPositionAndRotation(new Vector3(-40.3f, 0.9f, 0f),
                            Quaternion.identity);
                        jugador = copia.GetComponentInChildren<Jugador>(true);
                        if (jugador != null) EditorUtility.SetDirty(jugador);
                        EditorUtility.SetDirty(copia);
                        cambio = true;
                    }
                }

                if (jugador != null)
                {
                    GameManager gestor = BuscarComponente<GameManager>(escenaNivel2);
                    if (gestor == null)
                    {
                        GameObject objetoGestor = new GameObject("Game Manager");
                        SceneManager.MoveGameObjectToScene(objetoGestor, escenaNivel2);
                        gestor = objetoGestor.AddComponent<GameManager>();
                        cambio = true;
                    }

                    gestor.jugador = jugador;
                    EditorUtility.SetDirty(gestor);
                    EditorUtility.SetDirty(gestor.gameObject);
                    cambio = true;

                    Camera camara = AsegurarCamaraUnica(escenaNivel2);
                    if (camara != null)
                    {
                        CameraFollow seguimiento = camara.GetComponent<CameraFollow>();
                        if (seguimiento == null)
                        {
                            seguimiento = camara.gameObject.AddComponent<CameraFollow>();
                            cambio = true;
                        }

                        SerializedObject serializedSeguimiento = new SerializedObject(seguimiento);
                        SerializedProperty objetivo = serializedSeguimiento.FindProperty("objetivo");
                        if (objetivo != null && objetivo.objectReferenceValue != jugador.transform)
                        {
                            objetivo.objectReferenceValue = jugador.transform;
                            serializedSeguimiento.ApplyModifiedProperties();
                            cambio = true;
                        }
                        EditorUtility.SetDirty(seguimiento);
                    }
                }

                if (AsegurarEnemigosNivel2(escenaNivel2)) cambio = true;

                if (!TienePlataformaAscenso(escenaNivel2))
                {
                    if (!escenaFuente.IsValid() || !escenaFuente.isLoaded)
                    {
                        escenaFuente = SceneManager.GetSceneByPath(RutaNivel1);
                        if (!escenaFuente.IsValid() || !escenaFuente.isLoaded)
                        {
                            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(RutaNivel1) != null)
                            {
                                escenaFuente = EditorSceneManager.OpenScene(RutaNivel1,
                                    OpenSceneMode.Additive);
                                abrirFuente = true;
                            }
                        }
                    }

                    GameObject plataformaOriginal = BuscarPlataformaAscenso(escenaFuente);
                    if (plataformaOriginal != null)
                    {
                        GameObject plataforma = Object.Instantiate(plataformaOriginal);
                        plataforma.name = "Plataforma de ascenso - Nivel 2";
                        SceneManager.MoveGameObjectToScene(plataforma, escenaNivel2);
                        plataforma.transform.SetPositionAndRotation(new Vector3(2f, -0.5f, 0f),
                            plataformaOriginal.transform.rotation);
                        EditorUtility.SetDirty(plataforma);
                        cambio = true;
                    }
                }

                SceneManager.SetActiveScene(escenaNivel2);
                if (cambio)
                {
                    EditorSceneManager.MarkSceneDirty(escenaNivel2);
                    EditorSceneManager.SaveScene(escenaNivel2);
                }
            }
            finally
            {
                if (abrirFuente && escenaFuente.IsValid() && escenaFuente.isLoaded)
                    EditorSceneManager.CloseScene(escenaFuente, true);
                if (escenaNivel2.IsValid() && escenaNivel2.isLoaded)
                    SceneManager.SetActiveScene(escenaNivel2);
                preparandoEscena = false;
            }
        }

        private static bool ActualizarSpritesPrincipales(Scene escena)
        {
            bool cambio = false;
            Sprite magoAzul = CargarSpritePixelado("Assets/Resources/Sprites/MagoAzul.png");
            Sprite llaveNueva = CargarSpritePixelado("Assets/Resources/Sprites/LlaveBosqueNueva.png");

            foreach (GameObject raiz in escena.GetRootGameObjects())
            {
                foreach (Jugador jugador in raiz.GetComponentsInChildren<Jugador>(true))
                {
                    SpriteRenderer dibujo = jugador.GetComponent<SpriteRenderer>();
                    if (dibujo != null && magoAzul != null && dibujo.sprite != magoAzul)
                    {
                        dibujo.sprite = magoAzul;
                        EditorUtility.SetDirty(dibujo);
                        cambio = true;
                    }
                }

                foreach (ObjetoRecolectable objeto in raiz.GetComponentsInChildren<ObjetoRecolectable>(true))
                {
                    if (objeto.tipo != ObjetoRecolectable.TipoObjeto.Llave) continue;
                    SpriteRenderer dibujo = objeto.GetComponent<SpriteRenderer>();
                    if (dibujo != null && llaveNueva != null && dibujo.sprite != llaveNueva)
                    {
                        dibujo.sprite = llaveNueva;
                        EditorUtility.SetDirty(dibujo);
                        cambio = true;
                    }
                    if (llaveNueva != null)
                    {
                        // The supplied key art is a wide image; keep its visible width near one game unit.
                        float escalaLlave = 0.9f / Mathf.Max(0.01f, llaveNueva.bounds.size.x);
                        Vector3 escalaDeseada = Vector3.one * escalaLlave;
                        if ((objeto.transform.localScale - escalaDeseada).sqrMagnitude > 0.000001f)
                        {
                            objeto.transform.localScale = escalaDeseada;
                            CircleCollider2D zonaLlave = objeto.GetComponent<CircleCollider2D>();
                            if (zonaLlave != null)
                                zonaLlave.radius = Mathf.Min(20f, 0.35f / escalaLlave);
                            EditorUtility.SetDirty(objeto.transform);
                            if (zonaLlave != null) EditorUtility.SetDirty(zonaLlave);
                            cambio = true;
                        }
                    }
                }
            }
            return cambio;
        }

        private static bool AsegurarEnemigosNivel2(Scene escena)
        {
            bool cambio = false;
            Sprite tentaculos = CargarSpritePixelado("Assets/Resources/Sprites/MonstruoTentaculos.png");
            Sprite ciclope = CargarSpritePixelado("Assets/Resources/Sprites/MonstruoCiclope.png");

            if (BuscarComponente<MonstruoTentaculos>(escena) == null)
            {
                CrearMonstruo<MonstruoTentaculos>(escena, "Monstruo de tentáculos",
                    new Vector3(-4.9f, 2.1f, 0f), tentaculos, 0.9f);
                cambio = true;
            }
            if (BuscarComponente<MonstruoCiclope>(escena) == null)
            {
                CrearMonstruo<MonstruoCiclope>(escena, "Monstruo cíclope",
                    new Vector3(12f, 1.25f, 0f), ciclope, 1f);
                cambio = true;
            }
            return cambio;
        }

        private static void CrearMonstruo<T>(Scene escena, string nombre, Vector3 posicion,
            Sprite sprite, float escala) where T : Enemigo
        {
            GameObject monstruo = new GameObject(nombre, typeof(SpriteRenderer),
                typeof(BoxCollider2D), typeof(T));
            SceneManager.MoveGameObjectToScene(monstruo, escena);
            monstruo.transform.SetPositionAndRotation(posicion, Quaternion.identity);
            monstruo.transform.localScale = Vector3.one * escala;

            int capaEnemigo = LayerMask.NameToLayer("Enemigo");
            if (capaEnemigo >= 0) monstruo.layer = capaEnemigo;

            SpriteRenderer dibujo = monstruo.GetComponent<SpriteRenderer>();
            dibujo.sprite = sprite;
            dibujo.sortingOrder = 4;

            BoxCollider2D caja = monstruo.GetComponent<BoxCollider2D>();
            if (sprite != null)
            {
                caja.size = sprite.bounds.size * 0.78f;
                caja.offset = new Vector2(0f, -sprite.bounds.extents.y * 0.2f);
            }
            else caja.size = new Vector2(1.1f, 1.5f);
            EditorUtility.SetDirty(monstruo);
        }

        private static Sprite CargarSpritePixelado(string ruta)
        {
            AssetDatabase.ImportAsset(ruta, ImportAssetOptions.ForceSynchronousImport);
            TextureImporter importador = AssetImporter.GetAtPath(ruta) as TextureImporter;
            if (importador != null &&
                (importador.textureType != TextureImporterType.Sprite ||
                 importador.spriteImportMode != SpriteImportMode.Single ||
                 importador.filterMode != FilterMode.Point ||
                 importador.textureCompression != TextureImporterCompression.Uncompressed ||
                 !Mathf.Approximately(importador.spritePixelsPerUnit, 32f)))
            {
                importador.textureType = TextureImporterType.Sprite;
                importador.spriteImportMode = SpriteImportMode.Single;
                importador.spritePixelsPerUnit = 32f;
                importador.filterMode = FilterMode.Point;
                importador.textureCompression = TextureImporterCompression.Uncompressed;
                importador.alphaIsTransparency = true;
                importador.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(ruta);
        }

        private static Sprite PrepararSpriteFondo()
        {
            TextureImporter importador = AssetImporter.GetAtPath(RutaImagenFondo) as TextureImporter;
            if (importador == null)
            {
                AssetDatabase.ImportAsset(RutaImagenFondo,
                    ImportAssetOptions.ForceSynchronousImport);
                importador = AssetImporter.GetAtPath(RutaImagenFondo) as TextureImporter;
            }
            if (importador == null) return null;

            if (importador.textureType != TextureImporterType.Sprite ||
                importador.spriteImportMode != SpriteImportMode.Single ||
                !Mathf.Approximately(importador.spritePixelsPerUnit, 90f))
            {
                importador.textureType = TextureImporterType.Sprite;
                importador.spriteImportMode = SpriteImportMode.Single;
                importador.spritePixelsPerUnit = 90f;
                importador.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Sprite>(RutaImagenFondo);
        }

        private static Camera AsegurarCamaraUnica(Scene escena)
        {
            var camaras = new List<Camera>();
            foreach (GameObject raiz in escena.GetRootGameObjects())
                camaras.AddRange(raiz.GetComponentsInChildren<Camera>(true));

            if (camaras.Count == 0) return null;

            Camera principal = null;
            foreach (Camera camara in camaras)
                if (camara.CompareTag("MainCamera"))
                {
                    principal = camara;
                    break;
                }
            if (principal == null) principal = camaras[0];
            principal.tag = "MainCamera";

            foreach (Camera camara in camaras)
                if (camara != principal)
                    Undo.DestroyObjectImmediate(camara);

            var escuchas = new List<AudioListener>();
            foreach (GameObject raiz in escena.GetRootGameObjects())
                escuchas.AddRange(raiz.GetComponentsInChildren<AudioListener>(true));
            bool conservarEscucha = false;
            foreach (AudioListener escucha in escuchas)
            {
                if (escucha.gameObject == principal.gameObject && !conservarEscucha)
                {
                    conservarEscucha = true;
                    continue;
                }
                if (conservarEscucha || escucha.gameObject != principal.gameObject)
                    Undo.DestroyObjectImmediate(escucha);
            }

            EditorUtility.SetDirty(principal.gameObject);
            return principal;
        }

        private static bool TienePlataformaAscenso(Scene escena)
        {
            foreach (GameObject raiz in escena.GetRootGameObjects())
                foreach (Transform hijo in raiz.GetComponentsInChildren<Transform>(true))
                    if (hijo.name.StartsWith("Plataforma de ascenso", System.StringComparison.OrdinalIgnoreCase))
                        return true;
            return false;
        }

        private static GameObject BuscarPlataformaAscenso(Scene escena)
        {
            if (!escena.IsValid() || !escena.isLoaded) return null;
            foreach (GameObject raiz in escena.GetRootGameObjects())
                foreach (Transform hijo in raiz.GetComponentsInChildren<Transform>(true))
                {
                    if (!hijo.name.StartsWith("Plataforma de ascenso", System.StringComparison.OrdinalIgnoreCase))
                        continue;
                    if (hijo.GetComponent<Collider2D>() != null && hijo.GetComponent<SpriteRenderer>() != null)
                        return hijo.gameObject;
                }
            return null;
        }

        private static T BuscarComponente<T>(Scene escena) where T : Component
        {
            foreach (GameObject raiz in escena.GetRootGameObjects())
            {
                T encontrado = raiz.GetComponentInChildren<T>(true);
                if (encontrado != null) return encontrado;
            }

            return null;
        }
    }
}
#endif

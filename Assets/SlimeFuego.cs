using UnityEngine;

namespace ForestOfCurses
{
    // Slime de fuego: inflige mucho daño y persigue con rapidez.
    public class SlimeFuego : Enemigo
    {
        private void Awake()
        {
            volador = false;
            ConfigurarTipo();
        }

        protected override void ConfigurarTipo()
        {
            vida = 5;
            danoContacto = 18;
            velocidad = 2.8f;
            rangoPersecucion = 55f;
            radioDeteccion = 6.5f;
            radioTerritorio = 3.2f;
            distanciaPatrulla = 3.5f;
            perseguirSiempre = true;
            volador = false;
        }

        protected override void IntentarAtaqueEspecial()
        {
            if (Objetivo == null || Time.time < proximoAtaque) return;
            proximoAtaque = Time.time + 2.1f;
            Vector2 rumbo = ((Vector2)Objetivo.transform.position - (Vector2)transform.position).normalized;
            CrearProyectil(rumbo, new Color(1f, 0.28f, 0.04f), 6.5f, 0.48f, 0.7f);
        }
    }
}

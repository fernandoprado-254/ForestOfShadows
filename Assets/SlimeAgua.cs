using UnityEngine;

namespace ForestOfCurses
{
    // Slime de agua: lento y resistente, persigue al jugador sin descanso.
    public class SlimeAgua : Enemigo
    {
        private void Awake()
        {
            volador = false;
            ConfigurarTipo();
        }

        protected override void ConfigurarTipo()
        {
            vida = 8;
            danoContacto = 10;
            velocidad = 2.1f;
            rangoPersecucion = 50f;
            radioDeteccion = 5.5f;
            radioTerritorio = 2.8f;
            distanciaPatrulla = 3f;
            perseguirSiempre = true;
            volador = false;
        }

        protected override void IntentarAtaqueEspecial()
        {
            if (Objetivo == null || Time.time < proximoAtaque) return;
            proximoAtaque = Time.time + 3f;
            Vector2 rumbo = ((Vector2)Objetivo.transform.position - (Vector2)transform.position).normalized;
            CrearProyectil(rumbo, new Color(0.12f, 0.72f, 1f), 3.6f, 0.68f, 1.4f);
        }
    }
}

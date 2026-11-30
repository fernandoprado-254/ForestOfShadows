using UnityEngine;

namespace ForestOfCurses
{
    // Slime normal: equilibrio entre aguante y velocidad, siempre busca al jugador.
    public class SlimeVerde : Enemigo
    {
        private void Awake()
        {
            volador = false;
            ConfigurarTipo();
        }

        protected override void ConfigurarTipo()
        {
            vida = 5;
            danoContacto = 12;
            velocidad = 2.6f;
            rangoPersecucion = 50f;
            radioDeteccion = 6.5f;
            radioTerritorio = 3.2f;
            distanciaPatrulla = 3f;
            perseguirSiempre = true;
            volador = false;
        }

        protected override void IntentarAtaqueEspecial()
        {
            if (Objetivo == null || Time.time < proximoAtaque) return;
            proximoAtaque = Time.time + 2.5f;
            Vector2 rumbo = ((Vector2)Objetivo.transform.position - (Vector2)transform.position).normalized;
            CrearProyectil(rumbo, new Color(0.25f, 1f, 0.28f), 5f, 0.38f, 0.55f);
        }
    }
}

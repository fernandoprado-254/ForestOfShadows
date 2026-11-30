using UnityEngine;

namespace ForestOfCurses
{
    // Slime de rayo: el más rápido, pero tiene poca vida.
    public class SlimeRayo : Enemigo
    {
        private void Awake()
        {
            volador = false;
            ConfigurarTipo();
        }

        protected override void ConfigurarTipo()
        {
            vida = 3;
            danoContacto = 15;
            velocidad = 3.3f;
            rangoPersecucion = 60f;
            radioDeteccion = 8f;
            radioTerritorio = 3.5f;
            distanciaAtaque = 0.65f;
            distanciaPatrulla = 4f;
            perseguirSiempre = true;
            volador = false;
        }

        protected override void IntentarAtaqueEspecial()
        {
            if (Objetivo == null || Time.time < proximoAtaque) return;
            proximoAtaque = Time.time + 1.8f;
            Vector2 rumbo = ((Vector2)Objetivo.transform.position - (Vector2)transform.position).normalized;
            CrearProyectil(rumbo, new Color(1f, 0.95f, 0.08f), 10f, 0.28f, 0.48f);
        }
    }
}

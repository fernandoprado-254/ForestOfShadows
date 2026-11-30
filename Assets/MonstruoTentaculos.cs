using UnityEngine;

namespace ForestOfCurses
{
    /// <summary>Enemigo terrestre de nivel 2: detecta al mago con un radar y golpea a corta distancia.</summary>
    public class MonstruoTentaculos : Enemigo
    {
        private void Awake()
        {
            volador = false;
            ConfigurarTipo();
        }

        protected override void ConfigurarTipo()
        {
            vida = 7;
            danoContacto = 14;
            danoAtaque = 0;
            velocidad = 2.35f;
            distanciaPatrulla = 2.5f;
            radioDeteccion = 9f;
            rangoPersecucion = 9f;
            radioTerritorio = 7f;
            distanciaAtaque = 0.9f;
            anguloVision = 180f;
            perseguirSiempre = false;
            volador = false;
        }

        // Su ataque es el golpe físico de contacto de Enemigo, no un proyectil.
        protected override void IntentarAtaqueEspecial() { }
    }
}

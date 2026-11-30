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
            danoContacto = 18;
            danoAtaque = 0;
            velocidad = 3.4f;
            distanciaPatrulla = 3f;
            radioDeteccion = 100f;
            rangoPersecucion = 100f;
            radioTerritorio = 100f;
            distanciaAtaque = 1.15f;
            anguloVision = 180f;
            perseguirSiempre = true;
            volador = false;
        }

        // Su ataque es el golpe físico de contacto de Enemigo, no un proyectil.
        protected override void IntentarAtaqueEspecial() { }
    }
}

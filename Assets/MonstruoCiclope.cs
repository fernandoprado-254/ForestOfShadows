using UnityEngine;

namespace ForestOfCurses
{
    /// <summary>Enemigo terrestre de nivel 2: robusto, detecta al mago y ataca solo cuerpo a cuerpo.</summary>
    public class MonstruoCiclope : Enemigo
    {
        private void Awake()
        {
            volador = false;
            ConfigurarTipo();
        }

        protected override void ConfigurarTipo()
        {
            vida = 10;
            danoContacto = 26;
            danoAtaque = 0;
            velocidad = 2.8f;
            distanciaPatrulla = 2.5f;
            radioDeteccion = 100f;
            rangoPersecucion = 100f;
            radioTerritorio = 100f;
            distanciaAtaque = 1.25f;
            anguloVision = 180f;
            perseguirSiempre = true;
            volador = false;
        }

        // El cíclope golpea al tocar al jugador; nunca dispara proyectiles.
        protected override void IntentarAtaqueEspecial() { }
    }
}

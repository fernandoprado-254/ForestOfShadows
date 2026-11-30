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
            danoContacto = 20;
            danoAtaque = 0;
            velocidad = 1.9f;
            distanciaPatrulla = 2f;
            radioDeteccion = 10f;
            rangoPersecucion = 10f;
            radioTerritorio = 7.5f;
            distanciaAtaque = 1.05f;
            anguloVision = 180f;
            perseguirSiempre = false;
            volador = false;
        }

        // El cíclope golpea al tocar al jugador; nunca dispara proyectiles.
        protected override void IntentarAtaqueEspecial() { }
    }
}

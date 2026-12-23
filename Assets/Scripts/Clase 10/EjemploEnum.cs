using UnityEngine;

public class EjemploEnum : MonoBehaviour
{
    public enum EstadoEnemigo
    {
        Patrullando,
        Persiguiendo,
        Atacando,
        Muerto
    }

    public EstadoEnemigo estadoActual = EstadoEnemigo.Patrullando;

    void Update()
    {
        switch (estadoActual)
        {
            case EstadoEnemigo.Patrullando:
                //MoverEnRuta();
                break;
            case EstadoEnemigo.Persiguiendo:
                //SeguirJugador();
                break;
            case EstadoEnemigo.Atacando:
                //EjecutarAtaque();
                break;
        }
    }
}

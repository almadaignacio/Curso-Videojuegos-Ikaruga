using UnityEngine;

public class Conjurer : Enemy
{
    public void Fireball()
    {
        Debug.Log("El Conjurer lanza un ataque a distancia");
    }

    public override void Attack()
    {
        Debug.Log("El Conjurer realiza un ataque a distancia");
    }
}

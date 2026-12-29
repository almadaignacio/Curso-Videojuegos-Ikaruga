using UnityEngine;

public class Conjurer : Enemy
{
    // No necesita sobrescribir TakeDamage si recibe el daño normal.
    // Ya es IDamageable automáticamente por ser hijo de Enemy.

    protected override void Die()
    {
        Debug.Log("El Conjurer libera una explosión mágica al morir.");
        base.Die(); // Ejecuta la suma de puntos y el Destroy del padre
    }
}

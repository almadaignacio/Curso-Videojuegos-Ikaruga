using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private int health = 100;
    [SerializeField] private float speed = 3f;
    [SerializeField] private int damage = 10;

    public void TakeDamage(int amount)
    {
        health -= amount;

        if (health <= 0)
        {
            Debug.Log("Enemigo eliminado");
        }
    }

    public virtual void Attack()
    {
        Debug.Log("Ataque básico");
    }
}

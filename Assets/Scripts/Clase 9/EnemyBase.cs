using UnityEngine;

public class EnemyBase
{
    public virtual void Attack()
    {
        Debug.Log("Ataque básico");
    }
}

public class MeleeEnemy : EnemyBase
{
    public override void Attack()
    {
        Debug.Log("Ataque cuerpo a cuerpo");
    }
}

public class RangedEnemy : EnemyBase
{
    public override void Attack()
    {
        Debug.Log("Ataque a distancia");
    }
}
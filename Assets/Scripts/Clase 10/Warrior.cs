using UnityEngine;

public class Warrior : Enemy
{
    [Header("Warrior Specifics")]
    public int armorReduction = 2;

    // Sobrescribimos TakeDamage para aplicar su armadura
    public override void TakeDamage(int amount)
    {
        // Calculamos el daño reducido (mínimo 1 de daño)
        int finalDamage = Mathf.Max(1, amount - armorReduction);

        // Llamamos a la lógica del padre (Enemy) con el daño ya calculado
        base.TakeDamage(finalDamage);
    }
}

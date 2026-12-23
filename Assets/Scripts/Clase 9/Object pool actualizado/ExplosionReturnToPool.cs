using UnityEngine;

public class ExplosionReturnToPool : MonoBehaviour
{
    [Tooltip("Tiempo en segundos que dura la explosión antes de volver al pool")]
    public float duracion = 1.5f;

    private ParticleSystem ps;

    private void Awake()
    {
        ps = GetComponent<ParticleSystem>();
    }

    private void OnEnable()
    {
        // Reinicia y reproduce el sistema de partículas desde cero
        if (ps != null)
        {
            ps.Clear();
            ps.Play();
        }

        // Programa el regreso al pool
        Invoke(nameof(DesactivarExplosion), duracion);
    }

    private void OnDisable()
    {
        CancelInvoke();
    }

    private void DesactivarExplosion()
    {
        gameObject.SetActive(false);
    }
}

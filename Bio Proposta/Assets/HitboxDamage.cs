using UnityEngine;

public class HitboxDamage : MonoBehaviour
{
    public int damage = 1;

    // Essa função é nativa da Unity. Ela roda automaticamente
    // quando a caixa "Is Trigger" encosta em outro colisor.
    void OnTriggerEnter(Collider other)
    {
        // Verifica se no que batemos tem a tag "Enemy"
        if (other.CompareTag("Enemy"))
        {
            // Pega o script de vida do inimigo
            DummyHealth enemyHealth = other.GetComponent<DummyHealth>();

            // Se ele realmente tiver o script, aplica o dano
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(damage);
            }
        }
    }
}
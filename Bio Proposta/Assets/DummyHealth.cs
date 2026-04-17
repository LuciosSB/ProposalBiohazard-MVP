using System.Collections;
using UnityEngine;

public class DummyHealth : MonoBehaviour
{
    public int maxHealth = 5;
    private int currentHealth;

    // Variáveis para o efeito de piscar em vermelho
    private Renderer rend;
    private Color originalColor;

    void Start()
    {
        currentHealth = maxHealth;
        rend = GetComponent<Renderer>();
        originalColor = rend.material.color; // Salva a cor original
    }

    // Função que será chamada quando o Bean bater nele
    public void TakeDamage(int damageAmount)
    {
        currentHealth -= damageAmount;
        Debug.Log("Dummy levou dano! Vida restante: " + currentHealth);

        // Inicia o efeito visual de dano
        StartCoroutine(DamageFlash());

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private IEnumerator DamageFlash()
    {
        rend.material.color = Color.red; // Fica vermelho
        yield return new WaitForSeconds(0.1f); // Espera um piscar de olhos
        rend.material.color = originalColor; // Volta ao normal
    }

    void Die()
    {
        Debug.Log("Dummy foi destruído!");
        // Destrói o objeto do jogo
        Destroy(gameObject);
    }
}
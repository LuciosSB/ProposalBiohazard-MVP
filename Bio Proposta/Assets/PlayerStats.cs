using UnityEngine;

public enum MutationStrain
{
    Brutal,   // Foco em Defesa
    Parasite, // Foco em Esquiva
    Hybrid    // Balanceado
}

public class PlayerStats : MonoBehaviour
{
    [Header("Atributos Base")]
    public int maxHealth = 5;
    public int currentHealth;
    
    [Header("Energia Simbiótica")]
    public float maxEnergy = 100f;
    public float currentEnergy;
    public float energyRegenRate = 5f;

    [Header("Mutação Atual")]
    public MutationStrain currentMutation = MutationStrain.Hybrid;

    void Start()
    {
        currentHealth = maxHealth;
        currentEnergy = maxEnergy;
    }

    void Update()
    {
        // Regeneração passiva de energia
        if (currentEnergy < maxEnergy)
        {
            currentEnergy += energyRegenRate * Time.deltaTime;
            currentEnergy = Mathf.Clamp(currentEnergy, 0, maxEnergy);
        }
    }

    // Função que consome energia e retorna verdadeiro se foi possível
    public bool UseEnergy(float amount)
    {
        if (currentEnergy >= amount)
        {
            currentEnergy -= amount;
            return true;
        }
        return false;
    }

    // --- FUNÇÕES DE CONSULTA PARA OS OUTROS SCRIPTS ---

    // Retorna a velocidade do dash baseada na mutação
    public float GetDashSpeedMultiplier()
    {
        switch (currentMutation)
        {
            case MutationStrain.Brutal: return 0.4f; // Dash super lento e ineficaz
            case MutationStrain.Parasite: return 1.5f; // Dash muito rápido e longo
            default: return 1.0f; // Híbrido normal
        }
    }

    // Retorna o nível de defesa baseada na mutação (1 a 3)
    public int GetDefenseLevel()
    {
        switch (currentMutation)
        {
            case MutationStrain.Parasite: return 1; // Defesa fraca, quebra fácil
            case MutationStrain.Brutal: return 3; // Impenetrável
            default: return 2; // Híbrido normal
        }
    }

    // --- SISTEMA DE DANO E DEFESA ---
    public void TakeDamage(int damageAmount)
    {
        // Vai buscar o script de combate para saber se estamos a defender
        PlayerCombat combat = GetComponent<PlayerCombat>();
        
        if (combat != null && combat.isBlocking)
        {
            int defLevel = GetDefenseLevel();
            
            // Lógica simples: Tanque (Nível 3) bloqueia tudo. Ladino (Nível 1) leva o dano todo. Híbrido (Nível 2) leva metade.
            if (defLevel == 3)
            {
                Debug.Log("Bloqueio Impenetrável! 0 de Dano.");
                return; // Sai da função sem tirar vida
            }
            else if (defLevel == 2)
            {
                Debug.Log("Bloqueio Parcial!");
                damageAmount = Mathf.Max(1, damageAmount / 2); // Reduz o dano a metade (mínimo 1)
            }
            else
            {
                Debug.Log("A defesa do Ladino quebrou!");
            }
        }

        currentHealth -= damageAmount;
        Debug.Log("Caeté sofreu dano! Vida restante: " + currentHealth);

        if (currentHealth <= 0)
        {
            Debug.Log("Game Over! (O Caeté morreu)");
            // Aqui entra a lógica de voltar para a base depois
        }
    }
}
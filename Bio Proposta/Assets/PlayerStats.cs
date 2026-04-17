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
}
using UnityEngine;
using UnityEngine.UI; // ESSENCIAL para manipular a interface

public class PlayerHUD : MonoBehaviour
{
    [Header("Conexões")]
    public PlayerStats playerStats; 
    public Image healthBarFill;     
    public Image energyBarFill;     

    void Update()
    {
        if (playerStats != null)
        {
            if (healthBarFill != null)
            {
                healthBarFill.fillAmount = (float)playerStats.currentHealth / playerStats.maxHealth;
            }

            if (energyBarFill != null)
            {
                energyBarFill.fillAmount = playerStats.currentEnergy / playerStats.maxEnergy;
            }
        }
    }
}
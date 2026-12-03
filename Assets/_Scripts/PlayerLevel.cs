using UnityEngine;

public class PlayerLevel : MonoBehaviour
{
    public int level = 1;
    public int currentXP = 0;
    public int xpToNextLevel = 100;

    public int attackDamage = 10;

    private PlayerHealth playerHealth;

    private void Awake()
    {
        playerHealth = GetComponent<PlayerHealth>();
    }

    public void AddXP(int amount)
    {
        currentXP += amount;

        Debug.Log("Gained " + amount + " XP!");

        while (currentXP >= xpToNextLevel)
        {
            LevelUp();
        }
    }

    private void LevelUp()
    {
        currentXP -= xpToNextLevel;

        level++;

        xpToNextLevel += 50;

        attackDamage += 5;

        if (playerHealth != null)
        {
            playerHealth.IncreaseMaxHealth(1);
        }

        Debug.Log("LEVEL UP! Level: " + level);
        Debug.Log("Attack Damage: " + attackDamage);
    }
}

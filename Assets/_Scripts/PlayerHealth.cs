using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 5;

    public Transform heartPlacement; //Basically this is an empty child layout group. I learned the layout groups at the game jam when I was working on the hud (The Hotbar)
    //Basically what a layout group is, is when it just auto spaces out objects that add or get removed.

    public GameObject heartPrefab; //Handle it by adding and removing prefabs 

    private int currentHealth;

    private void Awake()
    {
        currentHealth = maxHealth;
        GetHearts();
        Debug.Log($"Player Health: {currentHealth}/{maxHealth}");
    }

    public void TakeDamage(int amount)
    {
        currentHealth = Mathf.Max(currentHealth - amount, 0);
        GetHearts();
        Debug.Log($"Player took {amount} damage! Current Health: {currentHealth}/{maxHealth}");

        if (currentHealth <= 0)
        {
            Debug.Log("Player defeated!");
            SceneManager.LoadScene("MainMenu");
        }
    }

    private void GetHearts()
    {
        int numsOfHearts = heartPlacement.childCount;

        if (numsOfHearts < currentHealth)
        {
            int heartprefabAdd = currentHealth - numsOfHearts;
            for (int i = 0; i < heartprefabAdd; i++)
            {
                Instantiate(heartPrefab, heartPlacement);
            }
        }

        else if (numsOfHearts > currentHealth) { 
            int getRidOfHearts = numsOfHearts - currentHealth;

            for(int i = 0; i < getRidOfHearts; i++)
            {
                Transform heartsToDestroy = heartPlacement.GetChild(numsOfHearts - 1 - i); //Use GetChild because the heartPrefab is a Child of the heartPlacement Layout group
                Destroy(heartsToDestroy.gameObject);
            }
        
        }

    }

    public void IncreaseMaxHealth(int amount)
    {
        maxHealth += amount;
        currentHealth += maxHealth;

        GetHearts();

        Debug.Log("Maximum Health: " + maxHealth);
    }
}
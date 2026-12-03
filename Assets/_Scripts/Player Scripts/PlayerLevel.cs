using UnityEngine;
using TMPro;
using UnityEngine.UIElements;
using System.Collections;

public class PlayerLevel : MonoBehaviour
{
    public int level = 1;
    public int currentXP = 0;
    public int xpToNextLevel = 100;

    private PlayerHealth playerHealth;

    public TextMeshProUGUI levelUptxt; //Just where the text will be stored
    [SerializeField] private float howLongTextWillDisplay = 2f; //This is how I will dictate how long the text stays on the screen for

    private Coroutine displayUI;

    private void Awake()
    {
        playerHealth = GetComponent<PlayerHealth>();

        if (levelUptxt != null)
        {
            levelUptxt.gameObject.SetActive(false); //This is just to make sure that on awake the text isn't showing immedietly. It's good to implement checks like this in general
        }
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

        if (playerHealth != null)
        {
            playerHealth.IncreaseMaxHealth(1);
        }

        Debug.Log("LEVEL UP! Level: " + level);
        ShowLevelUpText(); //The level up Ui method being called
    }


    private void ShowLevelUpText()
    {
        if (levelUptxt == null) //Again just setting up a check
        {
            return;
        }

        levelUptxt.text = "You leveled up! You are now level" + " " + level; //What the text will display
        levelUptxt.gameObject.SetActive(true);

        if(displayUI != null)
        {
            StopCoroutine(displayUI);
        }
        displayUI = StartCoroutine(hidlevelUpText());
    }

    private IEnumerator hidlevelUpText()
    {
        yield return new WaitForSeconds(howLongTextWillDisplay); //Wait for seconds just sets the interval for how long it will pause in a coroutine
        levelUptxt.gameObject.SetActive(false);
    }
}

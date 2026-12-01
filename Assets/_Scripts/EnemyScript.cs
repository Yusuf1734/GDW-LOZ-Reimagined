using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class EnemyScript : MonoBehaviour
{

    [SerializeField] float enemySpeed = 4.5f; //Obviously just move speed and stuff
    [SerializeField] float enemytoPlayerRange = 9f; //This is a variable set up so the enemy knows at what point it should start chasing the player

    [SerializeField] private Transform Player; //Put the player in the transform so it knows what to track

    void Start()
    {
        GameObject detectplayer = GameObject.FindGameObjectWithTag("Player"); 
    }

    
    void Update()
    {
        if(Player == null) 
        {
            return; //so it does not run if theres no player
        }

        float playertracker = Vector2.Distance(transform.position, Player.position); //Vector2.Distance just calculates the path in a straight line pretty much

        if (playertracker <  enemytoPlayerRange)
        {
            transform.position = Vector2.MoveTowards(transform.position, Player.position, enemySpeed * Time.deltaTime);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            SceneManager.LoadScene("MainMenu");
        }
    }
}

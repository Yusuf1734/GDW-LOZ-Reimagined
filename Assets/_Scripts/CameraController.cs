using UnityEngine;

public class CameraController : MonoBehaviour
{

    public Transform player;
    public float screenWidth = 16f;
    public float screenHeight = 9f;

    void Update()
    {
        if (player.position.x > transform.position.x + screenWidth / 2)
        {
            transform.position += new Vector3(screenWidth, 0, 0);
        }
        else if (player.position.x < transform.position.x - screenWidth / 2)
        {
            transform.position += new Vector3(-screenWidth, 0, 0);
        }

        if (player.position.y > transform.position.y + screenHeight / 2)
        {
            transform.position += new Vector3(0, screenHeight, 0);
        }
        else if (player.position.y < transform.position.y - screenHeight / 2)
        {
            transform.position += new Vector3(0, -screenHeight, 0);
        }
    }
}

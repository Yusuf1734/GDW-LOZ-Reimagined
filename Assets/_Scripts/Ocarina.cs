using System.Collections;
using UnityEngine;

public class Ocarina : MonoBehaviour
{
    [SerializeField] private float offsetY = 0.5f;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player"))
            return;
        StartCoroutine(Pickup(collision));
        
    }
    private IEnumerator Pickup(Collider2D player)
    {
        var controller = player.GetComponent<PlayerController>();
        transform.position = (controller.transform.position + new Vector3(0f, offsetY, 0f));
        controller.GainOcarina();
        yield return new WaitForSeconds(1);
        Destroy(gameObject);
    }
}

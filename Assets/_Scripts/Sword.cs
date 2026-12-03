using System.Collections.Generic;
using UnityEngine;

public class Sword : MonoBehaviour
{
    [SerializeField] private int damage = 1;
    [SerializeField] private string enemyTag = "Enemy";
    private PlayerLevel playerLevel;

    private readonly HashSet<GameObject> hitEnemies = new HashSet<GameObject>();

    private void Awake()
    {
        playerLevel = GetComponent<PlayerLevel>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(enemyTag)) return;

        GameObject enemyRoot = other.attachedRigidbody != null
            ? other.attachedRigidbody.gameObject
            : other.gameObject;

        if (!hitEnemies.Add(enemyRoot)) return;

        if (enemyRoot.TryGetComponent(out Enemy enemy))
        {
            int currentDamage = damage;

            if (playerLevel != null)
            {
                currentDamage = playerLevel.attackDamage;
            }
            enemy.takeDamage(damage, transform.up);
        }
    }
    private void OnEnable()
    {
        hitEnemies.Clear();
    }
}
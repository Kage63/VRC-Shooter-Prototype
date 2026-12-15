using UdonSharp;
using UnityEngine;

public class Target : UdonSharpBehaviour
{
    public int health = 10; // Target's health

    public void TakeDamage(int damage)
    {
        health -= damage; // Reduce health by damage
        Debug.Log($"TakeDamage called on {gameObject.name}. Damage: {damage}, Remaining health: {health}");

        if (health <= 0)
        {
            DestroyTarget(); // Call destroy function if health is 0 or below
        }
    }

    private void DestroyTarget()
    {
        Debug.Log($"Target destroyed! Root object: {transform.root.name}");
        Destroy(transform.root.gameObject); // Destroy the entire parent object
    }
}


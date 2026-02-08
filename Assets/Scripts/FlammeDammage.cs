using UnityEngine;

public class FlammeDammage : MonoBehaviour
{
    public int damage = 1;

    void Start()
    {
        string difficulty = PlayerPrefs.GetString("difficulty", "easy");

        if (difficulty == "easy")
        {
            damage = 1;
        }
        else if (difficulty == "Medium")
        {
            damage = 2;
        }
        else if (difficulty == "hard")
        {
            damage = 3;
        }

        Debug.Log("Difficulté : " + difficulty + " | Dégâts des flammes : " + damage);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerHealth playerHealth = collision.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(1);
            }
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerHealth playerHealth = collision.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(1);
            }
        }
    }
}

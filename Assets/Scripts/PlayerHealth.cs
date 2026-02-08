using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    private int currentHealth;
    private Animator anim;
    public Spawner spawner;
    private PlayerMovement playerMovement;
    [SerializeField] private GameObject gameoverUI;

    void Start()
    {
        anim = GetComponent<Animator>();
        playerMovement = GetComponent<PlayerMovement>();
        currentHealth = 3;
        if (gameoverUI != null)
        {
            gameoverUI.SetActive(false);
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        Heartmgmt.health = currentHealth;
        if (Heartmgmt.health < 0)
            Heartmgmt.health = 0;
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        AudioManager.Instance.PlayDeathSound();
        if (playerMovement != null)
        {
            playerMovement.SetDead(true);
        }
        if (spawner != null)
        {
            spawner.StopSpawning();
        }
        if (gameoverUI != null)
        {
            gameoverUI.SetActive(true);
        }
        anim.SetTrigger("die");
    }

    public void RestartGame()
    {
        SceneManager.LoadScene("Niveau1");
    }
}

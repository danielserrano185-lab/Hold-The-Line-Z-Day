using TMPro;
using UnityEngine;

public class BarricadeEngine : MonoBehaviour
{
    public float maxHealth = 500f;

    private float currentHealth;
    public TextMeshProUGUI healthText;

    public GameObject damageParticles;
    public float particleOffsetY = 1.0f;

    public GameObject gameOverScreen;
    public TextMeshProUGUI finalScoreText;

    void Start()
    {
        currentHealth = maxHealth;
        Debug.Log("Barricade has been placed with " + maxHealth + " health.");

        UpdateHealthText();

        if (gameOverScreen != null)
        {
            gameOverScreen.SetActive(false);
        }
    }

    public void TakeDamage(float damageAmount)
    {
        currentHealth -= damageAmount;
        Debug.Log("Barricade took " + damageAmount + " damage. Remaining health: " + currentHealth);

        if (damageParticles != null)
        {
            Vector3 spawnPosition = transform.position + new Vector3(0, particleOffsetY, -0.1f);

            GameObject particles = Instantiate(damageParticles, spawnPosition, Quaternion.identity);

            //Destroy(particles, particles.GetComponent<ParticleSystem>().main.duration);
        }
        UpdateHealthText();

        if (currentHealth <= 0)
        {
            DestroyBarricade();
        }
    }

    void UpdateHealthText()
    {
        if (healthText != null)
        {
            healthText.text = "HP: " + currentHealth + "/" + maxHealth;
        }
    }
    void DestroyBarricade()
    {
        Debug.Log("The barricade has been destroyed!");

        if (finalScoreText != null && GameManager.instance != null)
        {
            finalScoreText.text = "End Score: " + GameManager.instance.GetScore();
        }

        if (gameOverScreen != null)
        {
            gameOverScreen.SetActive(true);
        }
        Time.timeScale = 0f;

        Destroy(gameObject);
    }
}

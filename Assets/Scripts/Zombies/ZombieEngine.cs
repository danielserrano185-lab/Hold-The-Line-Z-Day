using UnityEngine;

public class ZombieEngine : MonoBehaviour
{
    public float maxHealth = 100f;
    public float moveSpeed = 1f;
    public int scoreValue = 10;

    public Vector2 startingScale = new Vector2(0.5f, 0.5f);
    public Vector2 endingScale = new Vector2(1.5f, 1.5f);

    private GameObject barricade;
    public float barricadeDamage = 10f;
    public float attackRate = 2f;
    private float nextAttackTime = 0f;
    private bool hasReachedBarricade = false;

    private float currentHealth;
    private bool hasDied = false;
    private bool diedFromHeadshot = false;
    private SpriteRenderer spriteRenderer;
    private int spawnOffset;
    private AudioSource audioSource;

    [Header("Audio")]
    public AudioClip[] growlSounds;
    public float minGrowlInterval = 5f;
    public float maxGrowlInterval = 10f;
    private float nextGrowlTime = 0f;

    [Header("Procedural Animation")]
    public float wobbleSpeed = 3f;
    public float wobbleAmount = 0.05f;
    public float tiltAmount = 5f;
    public float lungeMultiplier = 1.2f;

    private float animationTimer;
    private Vector2 currentGrowthScale;

    [Header("Hit Feedback")]
    public float flinchDuration = 0.1f;
    public float flinchRotation = 15f;
    public float flinchCooldown = 0.3f;
    private float flinchTimer = 0f;
    private float cooldownTimer = 0f;

    void Start()
    {
        currentHealth = maxHealth;
        currentGrowthScale = startingScale * Random.Range(0.01f, 0.03f);
        transform.localScale = currentGrowthScale;

        spriteRenderer = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();

        spawnOffset = Random.Range(0, 10);
        barricade = GameObject.FindGameObjectWithTag("Barricade");
        nextGrowlTime = Time.time + Random.Range(minGrowlInterval, maxGrowlInterval);
    }

    void Update()
    {
        if (hasDied) return;

        HandleGrowls();
        HandleFlinchTimers();

        if (!hasReachedBarricade)
        {
            HandleMovementAndGrowth();
            HandleWalkingAnimation();
        }
        else
        {
            HandleAttackLogic();
            HandleBarricadeAnimation();
        }

        HandleSorting();
    }

    void HandleFlinchTimers()
    {
        if (cooldownTimer > 0) cooldownTimer -= Time.deltaTime;
        if (flinchTimer > 0) flinchTimer -= Time.deltaTime;
    }

    void HandleMovementAndGrowth()
    {
        currentGrowthScale = Vector2.MoveTowards(currentGrowthScale, endingScale, moveSpeed * Time.deltaTime);
        if (currentGrowthScale.x >= endingScale.x)
        {
            hasReachedBarricade = true;
            nextAttackTime = Time.time;
        }
    }

    void HandleWalkingAnimation()
    {
        animationTimer += Time.deltaTime * wobbleSpeed;
        float sineValue = Mathf.Sin(animationTimer);
        float squash = 1f + (sineValue * wobbleAmount);
        float stretch = 1f - (sineValue * wobbleAmount);

        transform.localScale = new Vector3(currentGrowthScale.x * squash, currentGrowthScale.y * stretch, 1f);

        if (flinchTimer > 0)
            transform.rotation = Quaternion.Euler(0f, 0f, flinchRotation);
        else
            transform.rotation = Quaternion.Euler(0, 0, Mathf.Cos(animationTimer) * tiltAmount);
    }

    void HandleBarricadeAnimation()
    {
        if (flinchTimer > 0)
            transform.rotation = Quaternion.Euler(0f, 0f, flinchRotation);
        else
            transform.rotation = Quaternion.identity;
    }

    void HandleAttackLogic()
    {
        if (barricade != null && Time.time >= nextAttackTime)
        {
            BarricadeEngine barricadeScript = barricade.GetComponent<BarricadeEngine>();
            if (barricadeScript != null)
            {
                barricadeScript.TakeDamage(barricadeDamage);
                StartCoroutine(AttackLunge());
                nextAttackTime = Time.time + attackRate;
            }
        }
    }

    public void TakeDamage(float damage, Vector2 hitPoint, bool isHeadshot = false)
    {
        if (hasDied) return;

        float actualDamage = isHeadshot ? (damage * 2f) : damage;
        currentHealth -= actualDamage;

        if (currentHealth <= 0 && isHeadshot)
        {
            diedFromHeadshot = true;
        }

        if (cooldownTimer <= 0)
        {
            flinchTimer = flinchDuration;
            cooldownTimer = flinchCooldown;
        }

        if (currentHealth <= 0) Die();
    }

    public void Headshot(float damage, Vector2 hitPoint)
    {
        TakeDamage(damage, hitPoint, true);
    }

    void HandleGrowls()
    {
        if (Time.time >= nextGrowlTime && growlSounds.Length > 0 && audioSource != null)
        {
            audioSource.PlayOneShot(growlSounds[Random.Range(0, growlSounds.Length)]);
            nextGrowlTime = Time.time + Random.Range(minGrowlInterval, maxGrowlInterval);
        }
    }

    void HandleSorting()
    {
        if (spriteRenderer != null)
            spriteRenderer.sortingOrder = Mathf.RoundToInt(currentGrowthScale.x * 100) + spawnOffset;
    }

    private System.Collections.IEnumerator AttackLunge()
    {
        float lungeTime = attackRate * 0.2f;
        float recoverTime = attackRate * 0.8f;
        Vector3 originalScale = new Vector3(endingScale.x, endingScale.y, 1f);
        Vector3 lungeScale = originalScale * lungeMultiplier;

        float timer = 0;
        while (timer < lungeTime)
        {
            if (hasDied) yield break;
            timer += Time.deltaTime;
            transform.localScale = Vector3.Lerp(originalScale, lungeScale, timer / lungeTime);
            yield return null;
        }

        timer = 0;
        while (timer < recoverTime)
        {
            if (hasDied) yield break;
            timer += Time.deltaTime;
            transform.localScale = Vector3.Lerp(lungeScale, originalScale, timer / recoverTime);
            yield return null;
        }
        if (!hasDied) transform.localScale = originalScale;
    }

    void Die()
    {
        if (hasDied) return;
        hasDied = true;

        if (EnemiesManager.instance != null)
        {
            EnemiesManager.instance.EnemyDied();
        }

        int finalScore = diedFromHeadshot ? (scoreValue * 2) : scoreValue;
        GameManager.instance.AddScore(finalScore);
        Destroy(gameObject);
    }
}

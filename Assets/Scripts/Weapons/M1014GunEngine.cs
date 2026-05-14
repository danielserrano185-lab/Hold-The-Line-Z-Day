using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class M1014GunEngine : MonoBehaviour
{
    public Transform firePoint;
    public GameObject muzzleFlash;
    public float reloadTime = 1.5f;
    public int maxAmmo = 4;
    public AudioClip shootSound;
    public AudioClip reloadSound;
    public float damage = 10f;
    public int pelletsPerShot = 6; 
    public float spreadAngle = 5f; 

    private int currentAmmo;
    private bool isReloading = false;
    private Vector3 originalPosition;

    public Texture2D crosshairsTexture;
    public Transform gunTransform;

    private GunsManager gunsManager;

    private float xAxisOffset = 2.2f;
    private float yAxisPosition = -4;

    void Start()
    {
        gunsManager = FindAnyObjectByType<GunsManager>();

        Vector2 hotspot = new Vector2(crosshairsTexture.width / 2, crosshairsTexture.height / 2);
        Cursor.SetCursor(crosshairsTexture, hotspot, CursorMode.Auto);

        currentAmmo = maxAmmo;
        gunsManager.UpdateAmmoUI(currentAmmo, maxAmmo);

        originalPosition = gunTransform.localPosition;
    }

    private void OnEnable()
    {
        gunsManager.UpdateAmmoUI(currentAmmo, maxAmmo);
        gunTransform.localPosition = originalPosition;
    }

    void Update()
    {
        if (isReloading) return;

        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        transform.position = new Vector2(mousePosition.x + xAxisOffset, yAxisPosition);

        transform.rotation = Quaternion.identity;

        if (Input.GetMouseButtonDown(0) && currentAmmo > 0)
        {
            if (EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            Shoot();
        }

        if (Input.GetMouseButtonDown(1))
        {
            if (EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            StartCoroutine(Reload());
        }
    }

    void Shoot()
    {
        currentAmmo--;
        GetComponent<AudioSource>().PlayOneShot(shootSound);
        muzzleFlash.SetActive(true);
        StartCoroutine(DeactivateMuzzleFlash());

        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0;

        float spreadRadius = 0.3f;

        for (int i = 0; i < pelletsPerShot; i++)
        {
            Vector2 randomOffset = Random.insideUnitCircle * spreadRadius;
            Vector2 pelletTargetPos = (Vector2)mousePos + randomOffset;

            Debug.DrawLine(firePoint.position, pelletTargetPos, Color.red, 0.5f);

            Collider2D[] hits = Physics2D.OverlapPointAll(pelletTargetPos);

            foreach (Collider2D hitCollider in hits)
            {
                ZombieEngine zombie = hitCollider.GetComponentInParent<ZombieEngine>();
                if (zombie != null)
                {
                    if (hitCollider.CompareTag("HeadShot"))
                    {
                        zombie.Headshot(damage, pelletTargetPos);
                        break;
                    }
                    else if (hitCollider.CompareTag("Zombie"))
                    {
                        zombie.TakeDamage(damage, pelletTargetPos);
                        break;
                    }
                }
            }
        }

        gunsManager.UpdateAmmoUI(currentAmmo, maxAmmo);
    }

    IEnumerator Reload()
    {
        isReloading = true;
        GetComponent<AudioSource>().PlayOneShot(reloadSound);
        gunTransform.localPosition = new Vector3(gunTransform.localPosition.x, gunTransform.localPosition.y - 10, gunTransform.localPosition.z);
        yield return new WaitForSeconds(reloadTime);
        currentAmmo = maxAmmo;
        gunTransform.localPosition = originalPosition;
        isReloading = false;
        gunsManager.UpdateAmmoUI(currentAmmo, maxAmmo);
    }

    IEnumerator DeactivateMuzzleFlash()
    {
        yield return new WaitForSeconds(0.05f);
        muzzleFlash.SetActive(false);
    }

    void OnDisable()
    {
        StopAllCoroutines();

        isReloading = false;

        if (muzzleFlash != null)
        {
            muzzleFlash.SetActive(false);
        }
    }
}
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class UzisGunEngine : MonoBehaviour
{
    public Transform[] firePoints;
    public GameObject[] muzzleFlashes;

    public float damage = 10f;
    public float reloadTime = 2.2f;
    public int maxAmmo = 30;
    private int currentAmmo;
    public float fireRate = 10f;
    private float nextTimeToFire = 0f;
    private bool isReloading = false;
    private Vector3 originalPosition;

    public Transform gunTransform;

    public Texture2D crosshairsTexture;
    public AudioClip shootSound;
    public AudioClip reloadsound;

    private GunsManager gunsManager;

    private int currentGunIndex = 0;

    private float yAxisPosition = -3.8f;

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

        transform.position = new Vector2(mousePosition.x, yAxisPosition);

        transform.rotation = Quaternion.identity;

        if (Input.GetMouseButton(0) && currentAmmo > 0 && Time.time >= nextTimeToFire)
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
        nextTimeToFire = Time.time + 1f / fireRate;
        GetComponent<AudioSource>().PlayOneShot(shootSound);

        currentAmmo--;

        muzzleFlashes[currentGunIndex].SetActive(true);
        StartCoroutine(DeactivateMuzzleFlash(currentGunIndex));

        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0;

         float uziSpread = 0.3f; 
         mousePos += (Vector3)(Random.insideUnitCircle * uziSpread);

        Debug.DrawLine(firePoints[currentGunIndex].position, mousePos, Color.yellow, 0.2f);

        Collider2D hitCollider = Physics2D.OverlapPoint(mousePos);

        if (hitCollider != null)
        {
            ZombieEngine zombie = hitCollider.GetComponentInParent<ZombieEngine>();
            if (zombie != null)
            {
                if (hitCollider.CompareTag("HeadShot"))
                    zombie.Headshot(damage, mousePos);
                else
                    zombie.TakeDamage(damage, mousePos);
            }
        }

        currentGunIndex = (currentGunIndex == 0) ? 1 : 0;

        gunsManager.UpdateAmmoUI(currentAmmo, maxAmmo);
    }

    IEnumerator Reload()
    {
        isReloading = true;
        GetComponent<AudioSource>().PlayOneShot(reloadsound);
        gunTransform.localPosition = new Vector3(gunTransform.localPosition.x, gunTransform.localPosition.y - 10, gunTransform.localPosition.z);
        yield return new WaitForSeconds(reloadTime);
        currentAmmo = maxAmmo;
        gunTransform.localPosition = originalPosition;
        isReloading = false;
        gunsManager.UpdateAmmoUI(currentAmmo, maxAmmo);
    }

    IEnumerator DeactivateMuzzleFlash(int index)
    {
        yield return new WaitForSeconds(0.05f);
        muzzleFlashes[index].SetActive(false);
    }

    void OnDisable()
    {
        StopAllCoroutines();

        isReloading = false;

        if (muzzleFlashes != null)
        {
            muzzleFlashes[currentGunIndex].SetActive(false);
        }
    }
}

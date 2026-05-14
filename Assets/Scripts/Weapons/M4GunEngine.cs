using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class M4GunEngine : MonoBehaviour
{
    public Transform firePoint;
    public GameObject muzzleFlash;

    public float damage = 15f;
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

    private float xAxisOffset = 2.33f;
    private float yAxisPosition = -4f;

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
        muzzleFlash.SetActive(true);
        StartCoroutine(DeactivateMuzzleFlash());

        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        Collider2D hitCollider = Physics2D.OverlapPoint(mousePos);

        if (hitCollider != null)
        {
            Debug.Log("Point Hit: " + hitCollider.name);
            ZombieEngine zombie = hitCollider.GetComponentInParent<ZombieEngine>();

            if (zombie != null)
            {
                if (hitCollider.CompareTag("HeadShot"))
                    zombie.Headshot(damage, mousePos);
                else
                    zombie.TakeDamage(damage, mousePos);
            }
        }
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
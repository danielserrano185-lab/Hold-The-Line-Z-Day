using UnityEngine;
using System.Collections;
using TMPro;

public class GunsManager : MonoBehaviour
{
    public GameObject[] gunPrefabs;
    public Transform weaponSpawnPoint;
    private int currentWeaponIndex = 0;

    private GameObject[] instantiatedGuns;

    public bool[] unlockedWeapons;
    public int[] scoreUnlockThresholds;
    public int[] levelUnlockThresholds;

    public TextMeshProUGUI unlockText;
    public float messageDuration = 3f;

    public TextMeshProUGUI ammoCounterText;

    void Start()
    {
        if (unlockedWeapons == null || unlockedWeapons.Length != gunPrefabs.Length)
        {
            unlockedWeapons = new bool[gunPrefabs.Length];
        }
        if (scoreUnlockThresholds == null || scoreUnlockThresholds.Length != gunPrefabs.Length)
        {
            scoreUnlockThresholds = new int[gunPrefabs.Length];
        }
        if (levelUnlockThresholds == null || levelUnlockThresholds.Length != gunPrefabs.Length)
        {
            levelUnlockThresholds = new int[gunPrefabs.Length];
        }

        InitializeArrays();

        if (unlockText != null) unlockText.gameObject.SetActive(false);

        instantiatedGuns = new GameObject[gunPrefabs.Length];

        for (int i = 0; i < gunPrefabs.Length; i++)
        {
            instantiatedGuns[i] = Instantiate(gunPrefabs[i], weaponSpawnPoint);

            instantiatedGuns[i].SetActive(false);
        }

        currentWeaponIndex = 0;
        instantiatedGuns[currentWeaponIndex].SetActive(true);
    }

    void Update()
    {
        for (int i = 0; i < gunPrefabs.Length; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i) && unlockedWeapons[i])
            {
                if (i != currentWeaponIndex)
                {
                    SwitchWeapon(i);
                }
            }
        }
    }

    void SwitchWeapon(int newWeaponIndex)
    {
        instantiatedGuns[currentWeaponIndex].SetActive(false);

        currentWeaponIndex = newWeaponIndex;

        instantiatedGuns[currentWeaponIndex].SetActive(true);
    }

    public void UpdateAmmoUI(int currentAmmo, int maxAmmo)
    {
        if (ammoCounterText != null)
        {
            ammoCounterText.text = currentAmmo + " / " + maxAmmo;
        }
    }

    void InitializeArrays()
    {
        if (unlockedWeapons == null || unlockedWeapons.Length != gunPrefabs.Length)
            unlockedWeapons = new bool[gunPrefabs.Length];

        if (scoreUnlockThresholds == null || scoreUnlockThresholds.Length != gunPrefabs.Length)
            scoreUnlockThresholds = new int[gunPrefabs.Length];

        if (levelUnlockThresholds == null || levelUnlockThresholds.Length != gunPrefabs.Length)
            levelUnlockThresholds = new int[gunPrefabs.Length];
    }

    public void CheckScoreUnlocks(int currentScore)
    {
        for (int i = 0; i < gunPrefabs.Length; i++)
        {
            if (!unlockedWeapons[i] && currentScore >= scoreUnlockThresholds[i])
            {
                unlockedWeapons[i] = true;
                Debug.Log("Weapon " + i + " unlocked via score!");
                ShowUnlockMessage(gunPrefabs[i].name);
            }
        }
    }

    public void CheckLevelUnlocks(int currentLevel)
    {
        for (int i = 0; i < gunPrefabs.Length; i++)
        {
            if (!unlockedWeapons[i] && currentLevel >= levelUnlockThresholds[i])
            {
                unlockedWeapons[i] = true;
                Debug.Log("Weapon " + i + " unlocked via level!");
                ShowUnlockMessage(gunPrefabs[i].name);
            }
        }
    }

    void ShowUnlockMessage(string weaponName)
    {
        if (unlockText != null)
        {
            unlockText.text = "Weapon Unlocked: " + weaponName;
            unlockText.gameObject.SetActive(true);
            StartCoroutine(HideUnlockMessage());
        }
    }

    IEnumerator HideUnlockMessage()
    {
        yield return new WaitForSeconds(messageDuration);
        if (unlockText != null)
        {
            unlockText.gameObject.SetActive(false);
        }
    }
}

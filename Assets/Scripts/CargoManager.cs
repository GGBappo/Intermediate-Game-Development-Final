using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CargoManager : MonoBehaviour
{
    [SerializeField] private List<DeliveryAssignment> deliveries = new List<DeliveryAssignment>();
    [SerializeField] private List<Package> activePackages = new List<Package>();
    [SerializeField] private Transform packageSpawnPoint;
    [SerializeField] private float ratingThreshhold = 100;
    [SerializeField] private GameObject endingScreen;
    [SerializeField] private TMP_Text totalDamageText;

    private float totalMaxHealth;
    private float totalRemainingHealth;
    private float totalDamageTaken;
    private int totalPackagesDestroyed;
    private int deliveredPackages;
    private bool missionFinished;
    private bool missionTimedOut;

    public List<DeliveryAssignment> Deliveries => deliveries;
    public int DeliveriesCompleted => deliveredPackages;
    public int DeliveriesFailed => totalPackagesDestroyed;
    public IReadOnlyList<Package> ActivePackages => activePackages;
    public float TotalDamageTaken => totalDamageTaken;
    public int TotalPackagesDestroyed => totalPackagesDestroyed;
    public float TotalRemainingHealth => totalRemainingHealth;
    public bool IsMissionFinished => missionFinished;
    public bool MissionTimedOut => missionTimedOut;

    public event Action OnRatingChanged;
    public event Action<Package> OnPackageDestroyed;
    public event Action OnMissionFinished;

    private void Awake()
    {
        if (endingScreen != null)
            endingScreen.SetActive(false);

        activePackages.Clear();
        totalMaxHealth = 0f;
        totalRemainingHealth = 0f;
        totalDamageTaken = 0f;
        totalPackagesDestroyed = 0;
        deliveredPackages = 0;
        missionFinished = false;
        missionTimedOut = false;

        if (packageSpawnPoint == null || deliveries == null || deliveries.Count == 0)
        {
            Debug.LogError("CargoManager requires a spawn point and at least one delivery.", this);
            return;
        }

        foreach (DeliveryAssignment delivery in deliveries)
        {
            if (delivery == null || delivery.PackageData == null ||
                delivery.PackageData.packagePrefab == null || delivery.Destination == null)
            {
                Debug.LogError("Skipping delivery with missing package data, prefab or checkpoint.", this);
                continue;
            }

            GameObject packageObject = Instantiate(
                delivery.PackageData.packagePrefab,
                packageSpawnPoint.position,
                packageSpawnPoint.rotation);

            Package package = packageObject.GetComponent<Package>();
            if (package == null)
            {
                Debug.LogError($"Prefab '{packageObject.name}' lacks a Package component.", this);
                Destroy(packageObject);
                continue;
            }

            package.SetDestination(delivery.Destination);
            activePackages.Add(package);
            totalMaxHealth += Mathf.Max(0f, delivery.PackageData.packageHealth);
            package.onPackageDamaged += HandlePackageDamaged;
            package.onPackageDestroyed += HandleDestroyedPackage;

            // Awake may already have marked a zero-health package as destroyed.
            if (package.IsDestroyed)
                HandleDestroyedPackage(package);
        }
    }

    private void OnDestroy()
    {
        foreach (Package package in activePackages)
            Unsubscribe(package);
    }

    private void Unsubscribe(Package package)
    {
        if (package == null)
            return;
        package.onPackageDamaged -= HandlePackageDamaged;
        package.onPackageDestroyed -= HandleDestroyedPackage;
    }

    public bool CompleteDelivery(Package package)
    {
        if (missionFinished || package == null || !activePackages.Contains(package))
            return false;

        // Even ruined packages are valid deliveries; they contribute zero HP.
        totalRemainingHealth += Mathf.Max(0f, package.PackageHealth);
        deliveredPackages++;
        activePackages.Remove(package);
        Unsubscribe(package);

        Debug.Log($"Delivered {package.PackageName}. {activePackages.Count} packages remaining.");
        OnRatingChanged?.Invoke();
        CheckForCompleteMission();
        Destroy(package.gameObject);
        return true;
    }

    private void HandleDestroyedPackage(Package package)
    {
        if (missionFinished || package == null || !activePackages.Contains(package))
            return;

        // Count a package once when it reaches zero HP, but leave it in
        // activePackages so the player must still deliver it.
        totalPackagesDestroyed++;
        package.onPackageDestroyed -= HandleDestroyedPackage;
        Debug.Log($"Package {package.PackageName} destroyed; delivery still required.");
        OnPackageDestroyed?.Invoke(package);
        OnRatingChanged?.Invoke();
    }

    private void HandlePackageDamaged(float damage)
    {
        if (missionFinished)
            return;
        totalDamageTaken += Mathf.Max(0f, damage);
        OnRatingChanged?.Invoke();
    }

    private void CheckForCompleteMission()
    {
        if (activePackages.Count == 0 && deliveredPackages > 0)
            FinishMission(false);
    }

    private void FinishMission(bool timedOut)
    {
        if (missionFinished)
            return;

        missionFinished = true;
        missionTimedOut = timedOut;

        if (totalDamageText != null)
            totalDamageText.text = $"Total Damage Taken: {Mathf.RoundToInt(totalDamageTaken)}";

        Debug.Log($"Mission finished. Delivered: {deliveredPackages}, destroyed: {totalPackagesDestroyed}, rating: {CalculateRating()} stars.");
        OnRatingChanged?.Invoke();
        OnMissionFinished?.Invoke();

        if (endingScreen != null)
            endingScreen.SetActive(true);
        else
            Debug.LogWarning("CargoManager endingScreen is not assigned.", this);

        Time.timeScale = 0f;
    }

    public int CalculateRating()
    {
        if (totalMaxHealth <= 0f)
            return 0;

        float combinedHealth = totalRemainingHealth;
        foreach (Package package in activePackages)
            if (package != null)
                combinedHealth += Mathf.Max(0f, package.PackageHealth);

        return Mathf.CeilToInt(Mathf.Clamp01(combinedHealth / totalMaxHealth) * 3f);
    }

    // Used by the timer on timeout, and kept for existing Unity UI references.
    public void ShowEndingScreen()
    {
        FinishMission(true);
    }
}

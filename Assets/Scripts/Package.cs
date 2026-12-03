using System;
using UnityEngine;

public class Package : MonoBehaviour
{
    [Range(0f, 10f)]
    public float packageThreshold = 3f;
    public float damageCoolDown = 1f;
    private float lastDamageTime = -99f;

    [SerializeField] private Package_SO packageData;
    [SerializeField] private Rigidbody packageRigidbody;
    [SerializeField] private CheckPoint checkPoint;

    private string packageName;
    public float packageHealth;
    public float crashModifier;
    private float floatModifier;
    private bool isDestroyed;
    private int damageTaken;

    // "Destroyed" describes the cargo's condition, not the GameObject's lifetime.
    // A ruined package stays physically present so it can still reach its checkpoint.
    public bool IsDestroyed => isDestroyed;
    public float PackageHealth => packageHealth;
    public Package_SO PackageData => packageData;
    public CheckPoint CheckPoint => checkPoint;
    public int DamageTaken => damageTaken;
    public string PackageName => !string.IsNullOrEmpty(packageName)
        ? packageName
        : (packageData != null && !string.IsNullOrEmpty(packageData.packageName)
            ? packageData.packageName : gameObject.name);

    public event Action<float> onPackageDamaged;
    public event Action<Package> onPackageDestroyed;

    private void Awake()
    {
        if (packageRigidbody == null)
            packageRigidbody = GetComponent<Rigidbody>();

        if (packageData == null)
        {
            Debug.LogError($"Package '{name}' has no Package_SO assigned.", this);
            enabled = false;
            return;
        }

        packageName = packageData.packageName;
        packageHealth = Mathf.Max(0f, packageData.packageHealth);
        crashModifier = Mathf.Max(0f, packageData.crashModifier);
        floatModifier = Mathf.Max(0.01f, packageData.floatModifier);

        if (packageRigidbody != null)
            packageRigidbody.mass *= floatModifier;
        else
            Debug.LogWarning($"Package '{name}' is missing a Rigidbody.", this);

        // Assets configured with zero health begin ruined but remain deliverable.
        if (packageHealth <= 0f)
            DestroyPackage();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (isDestroyed)
            return;

        float impact = collision.relativeVelocity.magnitude * crashModifier;
        if (impact < packageThreshold || Time.time - lastDamageTime < damageCoolDown)
            return;

        lastDamageTime = Time.time;
        TakeDamage(impact);
    }

    private void TakeDamage(float damage)
    {
        if (isDestroyed || packageHealth <= 0f || damage <= 0f)
            return;

        float appliedDamage = Mathf.Min(damage, packageHealth);
        packageHealth = Mathf.Max(0f, Mathf.Round(packageHealth - appliedDamage));
        damageTaken += Mathf.RoundToInt(appliedDamage);

        onPackageDamaged?.Invoke(appliedDamage);

        if (packageHealth <= 0f)
            DestroyPackage();
    }

    private void DestroyPackage()
    {
        if (isDestroyed)
            return;

        isDestroyed = true;
        packageHealth = 0f;
        Debug.Log($"Package {PackageName} destroyed (still deliverable).", this);
        onPackageDestroyed?.Invoke(this);

        // DO NOT Destroy(gameObject) here. The checkpoint owns delivery/removal.
    }

    public void SetDestination(CheckPoint destination)
    {
        checkPoint = destination;
    }
}

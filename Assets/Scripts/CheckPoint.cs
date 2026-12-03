using System.Collections.Generic;
using UnityEngine;

public class CheckPoint : MonoBehaviour
{
    [SerializeField] private List<GameObject> checkpointObjects;
    [SerializeField] private CargoManager cargoManager;

    private void OnTriggerEnter(Collider other)
    {
        Package package = other.GetComponentInParent<Package>();
        if (package == null || package.CheckPoint != this || cargoManager == null)
            return;

        // CargoManager validates active cargo and rejects duplicate delivery.
        // A destroyed (zero-HP) package is still allowed to be delivered.
        if (cargoManager.CompleteDelivery(package))
            Debug.Log($"Package {package.PackageName} delivered to {gameObject.name}!");
    }
}

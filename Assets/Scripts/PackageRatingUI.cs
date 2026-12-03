using UnityEngine;
using UnityEngine.UI;

public class PackageRatingUI : MonoBehaviour
{
    [SerializeField] private CargoManager cargoManager;
    [SerializeField] private Image[] stars;

    private void OnEnable()
    {
        if (cargoManager != null)
            cargoManager.OnRatingChanged += UpdateStars;
    }

    private void Start()
    {
        // The manager has completed its Awake spawn initialization by Start.
        UpdateStars();
    }

    private void OnDisable()
    {
        if (cargoManager != null)
            cargoManager.OnRatingChanged -= UpdateStars;
    }

    private void UpdateStars()
    {
        if (cargoManager == null || stars == null)
            return;

        int rating = cargoManager.CalculateRating();
        for (int i = 0; i < stars.Length; i++)
            if (stars[i] != null)
                stars[i].color = i < rating ? Color.white : Color.gray;
    }
}

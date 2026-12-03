using UnityEngine;

[CreateAssetMenu(fileName = "Package_SO", menuName = "ScriptableObjects/Package_SO", order = 1)]
public class Package_SO : ScriptableObject
{
    public GameObject packagePrefab;
    public string packageName;
    public float packageHealth = 100f;
    public float crashModifier = 0.5f;
    public float floatModifier = 0.5f;
}

using UnityEngine;

[CreateAssetMenu(fileName = "Data", menuName = "Scriptable Objects/Resource", order = 1)]
public class ResourceSO : ScriptableObject
{
    public string resouceNameKey;
    public CountType countType;
    public Texture2D texture2D;

    public enum CountType {
        Capped, // Maxes out-> displays full when complete
        Numeric
    };
}
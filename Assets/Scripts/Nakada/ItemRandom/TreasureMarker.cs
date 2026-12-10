using UnityEngine;

public enum ETreasureType
{
    chest,
    weapon,
}

public class TreasureMarker : MonoBehaviour
{
    [field: SerializeField] public ETreasureType treasureType { get; private set; }
}

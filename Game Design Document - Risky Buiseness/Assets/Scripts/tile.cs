using UnityEngine;

public class Tile : MonoBehaviour
{
    public enum TileType
    {
        Normal,
        BlueStart,
        RedStart
    }

    public TileType tileType = TileType.Normal;
}

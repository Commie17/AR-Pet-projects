using System;

[Serializable]
public struct TileData
{
    public int x;
    public int y;
    
    public int shipId;

    public TileData(int x, int y,  int shipId = -1)
    {
        this.x = x;
        this.y = y;
        this.shipId = shipId;
    }
}
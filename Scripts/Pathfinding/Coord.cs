[Serializable]
public struct Coord : IEquatable<Coord>
{
    [SerializeField] private int x;
    [SerializeField] private int y;
    public int X => x;
    public int Y => y;

    public Coord(int x, int y)
    {
        this.x = x;
        this.y = y;
    }

    public Coord(Vector2Int v)
    {
        x = v.x;
        y = v.y;
    }

    public Coord(Vector2 v)
    {
        Vector2Int vInt = Vector2Int.RoundToInt(v);
        x = vInt.x;
        y = vInt.y;
    }

    public Coord(Vector3Int v)
    {
        x = v.x;
        y = v.y;
    }

    public Coord(Vector3 v)
    {
        Vector2Int vInt = Vector2Int.RoundToInt(v);
        x = vInt.x;
        y = vInt.y;
    }

    public Vector2 GetTileCenter() => TileManager.Instance.GetCellCenterWorld(new Vector3Int(x, y, 0));

    public static Coord FromTransformPosition(Vector3 v) => new(TileManager.Instance.WorldToCell(v));
    public static implicit operator Vector2Int(Coord coord) => new(coord.X, coord.Y);
    public static implicit operator Vector2(Coord coord) => new(coord.X, coord.Y);
    public static implicit operator Vector3Int(Coord coord) => new(coord.X, coord.Y, 0);
    public static implicit operator Vector3(Coord coord) => new(coord.X, coord.Y, 0);
    public override string ToString() => $"({x}, {y})";
    public static Coord operator +(Coord a, Vector2 b) => new((Vector2)a + b);

    public bool Equals(Coord other)
    {
        return X == other.X && Y == other.Y;
    }

    public override bool Equals(object obj)
    {
        return obj is Coord other && Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(X, Y);
    }
}
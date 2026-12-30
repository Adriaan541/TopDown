public class Node
{
    public Coord Coord;
    public int GCost;
    public int HCost;
    public Coord? Parent;
    public int FCost => GCost + HCost;
    public int Weight { get; protected set; } = 10;

    public Node(Coord coord, int gCost, int hCost, Coord? parent = null)
    {
        Coord = coord;
        GCost = gCost;
        HCost = hCost;
        Parent = parent;
    }
}
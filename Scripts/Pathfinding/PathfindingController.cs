
public class PathfindingController
{
    private const int StraightCost = 10;
    private const int DiagonalCost = 14;

    // Must be equal to or lower than the cheapest walkable tile weight.
    private const int MinTileWeight = 5;

    private readonly TileManager _tileManager;

    public PathfindingController(TileManager tileManager)
    {
        _tileManager = tileManager;
    }

    public Path FindPath(Coord from, Coord to)
    {
        List<Coord> path = CalculatePath(from, to);
        if (path == null) return null;
        return new Path(this, path, to);
    }

    public List<Coord> CalculatePath(Coord from, Coord to)
    {
        if (!IsWalkable(from) || !IsWalkable(to))
            return null;

        List<Node> openSet = new();
        HashSet<Coord> closedSet = new();

        Dictionary<Coord, Node> allNodes = new();

        Node startNode = new(from, 0, GetHeuristic(from, to));

        openSet.Add(startNode);
        allNodes.Add(from, startNode);

        while (openSet.Count > 0)
        {
            Node current = GetLowestFCostNode(openSet);

            openSet.Remove(current);
            closedSet.Add(current.Coord);

            if (current.Coord.Equals(to))
                return RetracePath(allNodes, current);

            foreach (var neighbour in GetNeighbours(current.Coord)
                         .Where(neighbour => !closedSet.Contains(neighbour))
                         .Where(neighbour => CanMoveTo(current.Coord, neighbour)))
            {
                if (!_tileManager.TryGetTile(neighbour, out Tile tile) || !tile.IsWalkable)
                    continue;

                int tentativeGCost = current.GCost +
                                     GetMovementCost(current.Coord, neighbour, tile);

                if (!allNodes.TryGetValue(neighbour, out Node neighbourNode))
                {
                    neighbourNode = new Node(
                        neighbour,
                        tentativeGCost,
                        GetHeuristic(neighbour, to),
                        current.Coord
                    );

                    allNodes.Add(neighbour, neighbourNode);
                    openSet.Add(neighbourNode);
                }
                else if (tentativeGCost < neighbourNode.GCost)
                {
                    neighbourNode.GCost = tentativeGCost;
                    neighbourNode.Parent = current.Coord;
                }
            }
        }

        return null;
    }

    private List<Coord> GetNeighbours(Coord position) => new()
    {
        new Coord(position.X, position.Y + 1),
        new Coord(position.X + 1, position.Y + 1),
        new Coord(position.X + 1, position.Y),
        new Coord(position.X + 1, position.Y - 1),
        new Coord(position.X, position.Y - 1),
        new Coord(position.X - 1, position.Y - 1),
        new Coord(position.X - 1, position.Y),
        new Coord(position.X - 1, position.Y + 1)
    };

    private int GetDistance(Coord from, Coord to)
    {
        int dx = Mathf.Abs(from.X - to.X);
        int dy = Mathf.Abs(from.Y - to.Y);

        int diagonal = Mathf.Min(dx, dy);
        int straight = Mathf.Abs(dx - dy);

        return diagonal * DiagonalCost + straight * StraightCost;
    }

    private int GetHeuristic(Coord from, Coord to)
    {
        return GetDistance(from, to) * MinTileWeight / 10;
    }

    private int GetMovementCost(Coord from, Coord to, Tile tile)
    {
        return GetDistance(from, to) * tile.Weight / 10;
    }

    public bool IsWalkable(Coord position) => 
        _tileManager.TryGetTile(position, out Tile tile) && tile.IsWalkable;


    private bool CanMoveTo(Coord from, Coord to)
    {
        int dx = to.X - from.X;
        int dy = to.Y - from.Y;

        // Straight movement doesn't need corner checks.
        if (dx == 0 || dy == 0)
            return true;

        Coord horizontal = new(from.X + dx, from.Y);
        Coord vertical = new(from.X, from.Y + dy);

        // Both adjacent tiles must be walkable.
        return IsWalkable(horizontal) && IsWalkable(vertical);
    }

    private Node GetLowestFCostNode(List<Node> nodes)
    {
        Node lowest = nodes[0];

        foreach (Node node in nodes)
        {
            if (node.FCost < lowest.FCost ||
                (node.FCost == lowest.FCost &&
                 node.HCost < lowest.HCost))
            {
                lowest = node;
            }
        }

        return lowest;
    }

    private List<Coord> RetracePath(
        Dictionary<Coord, Node> allNodes,
        Node endNode)
    {
        List<Coord> path = new();

        Node current = endNode;

        while (current.Parent.HasValue)
        {
            path.Add(current.Coord);
            current = allNodes[current.Parent.Value];
        }

        path.Reverse();

        return path;
    }
}

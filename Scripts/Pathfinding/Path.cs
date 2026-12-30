public class Path
{
    private readonly PathfindingController _controller;

    private List<Coord> _coordinates;
    private int _currentIndex;
    private Coord Destination { get; }
    private bool HasNext => _currentIndex < _coordinates.Count;

    public Path(PathfindingController controller, List<Coord> coordinates, Coord destination)
    {
        _controller = controller;
        _coordinates = coordinates;
        Destination = destination;
    }

    public Coord? Step(Coord currentPosition)
    {
        if (!HasNext)
            return null;

        Coord next = _coordinates[_currentIndex];
        if (!_controller.IsWalkable(next))
        {
            _coordinates = _controller.CalculatePath(currentPosition, Destination);
            _currentIndex = 0;
            if (_coordinates == null || _coordinates.Count == 0)
                return null;

            next = _coordinates[_currentIndex];
        }

        _currentIndex++;
        return next;
    }

    public override string ToString() => string.Join(" -> ", _coordinates);
}
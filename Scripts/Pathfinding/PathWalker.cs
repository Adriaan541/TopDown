
public static class PathWalker
{
    public static IEnumerator<Vector2> Walk(Transform transform, Coord target)
    {
        var path = TileManager.Instance.Pathfinding.FindPath(
            Coord.FromTransformPosition(transform.position),
            target
        );

        return WalkPath(transform, path);
    }

    private static IEnumerator<Vector2> WalkPath(Transform transform, Path path)
    {
        Coord? next = path.Step(
            Coord.FromTransformPosition(transform.position)
        );

        while (next != null)
        {
            var walker = WalkStraightLine(transform, next.Value);

            while (walker.MoveNext())
                yield return walker.Current;

            next = path.Step(
                Coord.FromTransformPosition(transform.position)
            );
        }
    }

    private static IEnumerator<Vector2> WalkStraightLine(Transform transform, Coord to)
    {
        Vector2 target = to.GetTileCenter();

        while (Vector2.Distance(transform.position, target) > 0.05f)
        {
            yield return (target - (Vector2)transform.position).normalized;
        }
    }
}

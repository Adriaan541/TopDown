public class Dog : DogEntityController
{
    private HumanEntityController _owner;
    private Vector2 _initialPosition;

    protected override void Initialize(DogAppearanceController appearanceController)
    {
        base.Initialize(appearanceController);
        _initialPosition = transform.position;
        StartCoroutine(WalkBackAndForth());
    }

    private IEnumerator WalkBackAndForth()
    {
        var walker = PathWalker.Walk(transform, new Coord(20, 25));
        while (walker.MoveNext())
        {
            Entity.MovementController.SetInput(walker.Current);
            yield return null;
        }

        Entity.MovementController.SetInput(Vector2.zero);
        yield return new WaitForSeconds(2.0f);
        walker = PathWalker.Walk(transform, new Coord(0, 0));
        while (walker.MoveNext())
        {
            Entity.MovementController.SetInput(walker.Current);
            yield return null;
        }

        Entity.MovementController.SetInput(Vector2.zero);

        StartCoroutine(WalkBackAndForth());
    }

    protected override void OnActionTrigger(IActionTriggerEvent trigger)
    {
        if (trigger is ActionFinishedTrigger)
        {
            Entity.OnNextAction();
        }
    }
}
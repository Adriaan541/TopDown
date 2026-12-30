public abstract class EntityController<TEntity, TAppearanceController, TAppearance, TDefaultAction, TPart>
    : MonoBehaviour
    where TEntity : CharacterEntity<TPart, TAppearance, TAppearanceController, TDefaultAction>
    where TAppearanceController : EntityAppearanceController<TAppearance, TPart>
    where TAppearance : EntityAppearanceData<TPart>
    where TDefaultAction : CharacterAction, new()
    where TPart : Enum
{
    [SerializeField] protected float runModifier = 1.6f;
    [SerializeField] protected TAppearance appearanceData;
    [SerializeField] protected float movementSpeed = 5.0f;
    protected TEntity Entity;

    public void Start()
    {
        var appearanceController = gameObject.AddComponent<TAppearanceController>();
        Entity = gameObject.AddComponent<TEntity>();

        Initialize(appearanceController);
    }

    protected virtual void Initialize(TAppearanceController appearanceController)
    {
        LoadData(appearanceController);
        Entity.Initialize(appearanceController, OnActionTrigger, movementSpeed);
    }

    protected abstract void OnActionTrigger(IActionTriggerEvent trigger);

    protected void MoveInput(Vector2 input) => Entity.MovementController.SetInput(input);

    protected void SprintInput(float sprintSpeed) => Entity.MovementController.SetSprintSpeed(sprintSpeed);

    protected virtual void LoadData(TAppearanceController appearanceController) =>
        appearanceController.SetAppearance(appearanceData);
}
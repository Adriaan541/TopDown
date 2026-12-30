public class GenericQuestNPC : HumanEntityController, IActionExecutor, ISaveLoadReceiver
{
    [SerializeField] private DialogueGraph dialogueGraph;
    public const string ID = "QuestNPC";
    private NpcHelper _npcHelper;

    protected override void Initialize(HumanAppearanceController appearanceController)
    {
        base.Initialize(appearanceController);
        _npcHelper = new NpcHelper(Entity, ID);
        Entity.SetRbConstraints(RigidbodyConstraints2D.FreezeAll);
        QuestNpc questNpc = gameObject.AddComponent<QuestNpc>();
        questNpc.Init(this, appearanceController, dialogueGraph);
    }

    protected override void OnActionTrigger(IActionTriggerEvent trigger) => _npcHelper.OnActionTrigger(trigger);

    public IEnumerator ExecuteAction(AExecuteAction action) => _npcHelper.ExecuteAction(action);
        
    public SaveData SaveData(SaveData saveData)
    {
        var index = saveData.npcPositions.FindIndex(savedNpc => savedNpc.id == ID);
        if (index != -1)
        {
            saveData.npcPositions[index].position = transform.position;
        }
        else
        {
            saveData.npcPositions.Add(new NpcPositionSaveFormat(ID, transform.position));
        }

        return saveData;
    }

    protected override void LoadData(HumanAppearanceController appearanceController)
    {
        base.LoadData(appearanceController);
        SaveData saveData = GameManager.Instance.GetSaveData();
        var index = saveData.npcPositions.FindIndex(p => p.id == ID);

        if (index != -1)
        {
            transform.position = saveData.npcPositions[index].position;
        }
    }
}
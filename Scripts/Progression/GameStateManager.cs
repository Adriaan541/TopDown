
public class GameStateManager : MonoBehaviour
{
    public static GameStateManager Instance;

    [SerializeField] public ACondition[] conditions;

    private Dictionary<string, ACondition> _conditionDatabase = new();


    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            IndexConditions();
            return;
        }

        Debug.LogError("More than one instance of GameStateManager found!");
        Destroy(gameObject);
    }

    private void IndexConditions()
    {
        foreach (var condition in conditions)
        {
            if (_conditionDatabase.ContainsKey(condition.conditionId))
            {
                Debug.LogError($"More than one condition with ID {condition.conditionId} found!");
            }

            _conditionDatabase[condition.conditionId] = condition;
        }
    }

    public ALineNode GetDialogue(ADialogueGraphNode initNode)
    {
        if (!initNode) return null;
        
        ADialogueGraphNode node = initNode;
        while (node is not ALineNode)
        {
            if (!node.NextNode()) return null;
            node = node.NextNode();
        }
        
        return node as ALineNode;
    }

    public bool HasReachedNode(HasReachedNodeCondition nodeCondition)
    {
        ADialogueGraphNode node = nodeCondition.fromGraph.rootNode;

        while (node)
        {
            if (node == nodeCondition.node) return true;
            if (!node.StepOnHasReachedNodeCondition() || !node.NextNode()) break;
            node = node.NextNode();
        }
        
        return false;
    }

    public bool GetBool(string conditionId)
    {
        _conditionDatabase.TryGetValue(conditionId, out ACondition condition);
        if (!condition)
        {
            throw new Exception($"Condition with ID {conditionId} not found!");
        }

        return condition.IsTrue();
    }
}
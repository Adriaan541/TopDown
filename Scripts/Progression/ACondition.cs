public abstract class ACondition : ScriptableObject
{
    public string conditionId;
    public abstract bool IsTrue();
}
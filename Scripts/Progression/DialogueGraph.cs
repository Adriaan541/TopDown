using XNode;

[CreateAssetMenu(menuName = "Dialogue/xNodeGraph")]
public class DialogueGraph : NodeGraph
{
    private void Reset() => name = "InteractablenameGraph";

    public ADialogueGraphNode rootNode;
}
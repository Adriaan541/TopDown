public abstract class ALineNode : ADialogueGraphNode
{
    [Output] public ADialogueGraphNode nextNode;
    public abstract Dialogue GetDialogue();
    public override ADialogueGraphNode NextNode() => GetOutputNodeFromName("nextNode");
}
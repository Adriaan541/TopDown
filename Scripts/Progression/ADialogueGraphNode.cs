using XNode;

[NodeWidth(304)]
public abstract class ADialogueGraphNode : Node
{
    [Input] public ADialogueGraphNode previousNode;
    public ADialogueGraphNode GetOutputNodeFromName(string portName, int portNumber = 0)
    {
        NodePort port = GetOutputPort(portName);
        if (port.ConnectionCount > portNumber) return port.GetConnection(portNumber).node as ADialogueGraphNode;
        return null;
    }

    public int GetPortCount(string portName)
    {
        return GetOutputPort(portName)?.ConnectionCount ?? 0;
    }
    
    public abstract ADialogueGraphNode NextNode();
    public virtual bool StepOnHasReachedNodeCondition() => true;
}

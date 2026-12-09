using UnityEngine;

public class TestListener : MonoBehaviour
{
    private void Start()
    {
        RelationshipButtonListener.Instance
            .OnRelationshipButtonPressed
            .AddListener(OnChoiceMade);
    }

    private void OnChoiceMade(
        int relationshipChange,
        int round,
        int npcIndex)
    {
        Debug.Log("Another script received the event!");
    }
}
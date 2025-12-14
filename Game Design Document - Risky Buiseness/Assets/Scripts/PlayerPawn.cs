using UnityEngine;

public class PlayerPawn : MonoBehaviour
{
    public Transform[] pathNodes;
    public int currentNode = 0;

    private void OnMouseDown()
    {
        PlaceAtStart();
    }

    public void PlaceAtStart()
    {
        currentNode = 0;
        transform.position = pathNodes[currentNode].position;
    }
}

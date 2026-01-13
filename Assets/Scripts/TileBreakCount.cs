using UnityEngine;

public class TileBreakCount : MonoBehaviour
{
    public int tileValue = 1;
    private bool hasTriggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (!hasTriggered && other.CompareTag("Ball"))
        {
            hasTriggered = true;

            //UIManager.instance.UpdateTileBreakCount(tileValue);
            //UIManager.instance.UpdateTileBreakCount(GameManager.instance.totaltile);
            UIManager.instance.UpdateTileBreakCount(tileValue);//1

            StackController stackController = GetComponent<StackController>();
            if (stackController != null)
            {
                stackController.ShatterAllPart();
            }

            Debug.Log("Tile shattered and UI updated!");
        }
    }
}

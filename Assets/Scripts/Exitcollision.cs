using UnityEngine;

public class ExitCollision : MonoBehaviour
{
    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.gameObject.CompareTag("Exit"))
        {
            if (GameManager.instance.collectedCoins >= GameManager.instance.totalCoins)
            {
                GameManager.instance.WinGame();
            }
            else
            {
                Debug.Log("Collect all 5 coins first!");
            }
        }
    }
}

using UnityEngine;

public class ExitDoor : MonoBehaviour
{
    public Renderer doorRenderer;
    public BoxCollider doorCollider;

    public Color lockedColor = Color.red;
    public Color unlockedColor = Color.green;

    private bool unlocked = false;

    void Start()
    {
        doorRenderer.material.color = lockedColor;
        doorCollider.isTrigger = false;
    }

    void Update()
    {
        if (!unlocked &&
            GameManager.instance.collectedCoins >= GameManager.instance.totalCoins)
        {
            unlocked = true;

            doorRenderer.material.color = unlockedColor;

            // Allow the player to pass through the door
            doorCollider.isTrigger = true;

            Debug.Log("EXIT UNLOCKED!");
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && unlocked)
        {
            GameManager.instance.WinGame();
        }
    }
}

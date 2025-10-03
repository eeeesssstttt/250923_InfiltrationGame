using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] GameManager gameManager;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Target"))
        {
            Debug.Log("PLAYER HAS WON");
            gameManager.PlayerHasWon();
        }
    }
}

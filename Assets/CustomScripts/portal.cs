using UnityEngine;
using UnityEngine.SceneManagement;

public class Portal : MonoBehaviour
{
    [SerializeField] string destinationScene;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Each level has its own keycard, so drop the old one before leaving.
            // (Was "Keycard1", which never matched the real item name "KeyCard1".)
            if (GameManager.Instance != null)
                GameManager.Instance.removeFromInventory("KeyCard1");

            SceneManager.LoadScene(destinationScene);

        }
    }   
}
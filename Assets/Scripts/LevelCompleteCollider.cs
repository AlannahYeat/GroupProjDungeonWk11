using UnityEngine;

public class LevelCompleteCollider : MonoBehaviour
{
    public GameObject winScreen;

    private void Start()
    {
        winScreen.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            winScreen.SetActive(true);
        }
    }
}

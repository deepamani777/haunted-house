using UnityEngine;

public class DoorComplete : MonoBehaviour
{
    public VoiceCommandPlayer voiceCommand; // drag VoiceSystem here
    public GameObject gameCompleteUI; // drag a UI panel or text here

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (voiceCommand.itemsCollected >= 3)
            {
                Debug.Log("GAME COMPLETED!");
                gameCompleteUI.SetActive(true);
            }
            else
            {
                Debug.Log("Collect all items first!");
            }
        }
    }
}

using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    public GameObject itemObject;   // The visible item model
    private bool playerNear = false;

    void Update()
    {
        // E to pick up (you can replace with VR button)
        if (playerNear && Input.GetKeyDown(KeyCode.E))
        {
            PickupItem();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNear = true;
            Debug.Log("Player is near item");
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNear = false;
        }
    }

    void PickupItem()
    {
        // Hide the item
        if (itemObject != null)
            itemObject.SetActive(false);

        Debug.Log("Item picked up!");

        // Tell the voice system that 1 item has been collected
        VoiceCommandPlayer vcp = FindObjectOfType<VoiceCommandPlayer>();
        if (vcp != null)
            vcp.AddItem();
        else
            Debug.LogWarning("VoiceCommandPlayer not found in scene!");
    }
}


using UnityEngine;

public class GhostTrigger : MonoBehaviour
{
    public GameObject ghostModel;  
    public AudioSource scarySound;
    private bool triggered = false;

    void OnTriggerEnter(Collider other)
    {
        if (triggered) return;

        if (other.CompareTag("Player"))
        {
            triggered = true;

            ghostModel.SetActive(true);

            if (scarySound != null)
                scarySound.Play();

            Debug.Log("GHOST APPEARED!");

            // Start countdown to hide ghost
            StartCoroutine(HideGhost());
        }
    }

    private System.Collections.IEnumerator HideGhost()
    {
        yield return new WaitForSeconds(3f); // WAIT 3 SECONDS

        ghostModel.SetActive(false);

        Debug.Log("GHOST DISAPPEARED!");
    }
}

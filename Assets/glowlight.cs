using UnityEngine;

public class GlowTrigger : MonoBehaviour
{
    public Light glowLight;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            glowLight.enabled = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            glowLight.enabled = false;
        }
    }
}
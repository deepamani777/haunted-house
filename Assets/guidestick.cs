using UnityEngine;
using TMPro;

public class GuideStickHint : MonoBehaviour
{
    public TextMeshPro hintText;
    public Light glowLight;

    public float defaultGlow = 1f;
    public float intenseGlow = 5f;

    private void Start()
    {
        hintText.gameObject.SetActive(false);
        glowLight.intensity = defaultGlow;
    }

    public void ShowHint(string message, float duration = 4f)
    {
        hintText.text = message;
        hintText.gameObject.SetActive(true);
        glowLight.intensity = intenseGlow;
        Invoke(nameof(HideHint), duration);
    }

    private void HideHint()
    {
        hintText.gameObject.SetActive(false);
        glowLight.intensity = defaultGlow;
    }
}
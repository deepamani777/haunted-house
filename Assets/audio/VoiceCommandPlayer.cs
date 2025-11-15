using UnityEngine;
using UnityEngine.Windows.Speech;
using System.Collections.Generic;

public class VoiceCommandPlayer : MonoBehaviour
{
    public AudioClip whereClip;
    public AudioClip nextClip;
    public AudioClip lastClip;
    public AudioClip completeClip;

    private AudioSource audioSource;
    private KeywordRecognizer recognizer;
    private Dictionary<string, System.Action> commands;

    public int itemsCollected = 0;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            Debug.LogWarning("No AudioSource found — creating one.");
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    void Start()
    {
        Debug.Log("VoiceCommandPlayer STARTED");

        commands = new Dictionary<string, System.Action>()
        {
            {"where", () => PlaySafe(whereClip)},
            {"next", ()   => PlaySafe(nextClip)},
            {"last", ()   => PlaySafe(lastClip)},
            {"complete", () => PlaySafe(completeClip)}
        };

        recognizer = new KeywordRecognizer(new List<string>(commands.Keys).ToArray());
        recognizer.OnPhraseRecognized += OnVoiceCommand;
        recognizer.Start();

        Debug.Log("Recognizer Started");
    }

    private void OnVoiceCommand(PhraseRecognizedEventArgs args)
    {
        Debug.Log("Recognized: " + args.text);

        if (commands.ContainsKey(args.text))
        {
            commands[args.text].Invoke();
        }
    }

    private void PlaySafe(AudioClip clip)
    {
        if (clip == null)
        {
            Debug.LogError("AudioClip is NULL! Assign it in the inspector.");
            return;
        }

        if (audioSource == null)
        {
            Debug.LogError("AudioSource is NULL! Something went wrong.");
            return;
        }

        audioSource.PlayOneShot(clip);
    }

    // 👉 The function your item script calls
    public void AddItem()
    {
        itemsCollected++;
        Debug.Log("Item collected! Total now = " + itemsCollected);
    }
}


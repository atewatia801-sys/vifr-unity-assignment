using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip successClip;
    [SerializeField] private AudioClip wrongClip;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }

    public void PlaySuccess()
    {
        audioSource.PlayOneShot(successClip);
    }

    public void PlayWrong()
    {
        audioSource.PlayOneShot(wrongClip);
    }
}
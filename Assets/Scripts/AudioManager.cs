using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    public AudioSource audioSource;
    public AudioClip matchSound;
    public AudioClip failSound;

    void Awake()
    {
        if (instance == null)
            instance = this;
    }

    public void PlayMatch()
    {
        audioSource.PlayOneShot(matchSound);
    }

    public void PlayFail()
    {
        audioSource.PlayOneShot(failSound);
    }
}
using UnityEngine;
[RequireComponent(typeof(AudioSource))]
public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { private set; get; }
    private AudioSource _source;
    private void Awake()
    {
        if (Instance == null) Instance = this;
        _source = GetComponent<AudioSource>();
    }
    public void PlaySound(AudioClip clip)
    {
        _source.PlayOneShot(clip);
    }
}
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Header("-----Audio Source---------")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource SPXSource;

    [Header("-----Audio Clip---------")]
    public AudioClip background;
    public AudioClip clickButton;

    private void Start()
    {
        musicSource.clip = background;
        musicSource.Play();
    }

    public void PlayClickSound()
    {
        
        SPXSource.PlayOneShot(clickButton); // Phát âm thanh clickButton
    }

}

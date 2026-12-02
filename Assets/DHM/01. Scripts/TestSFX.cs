using UnityEngine;

public class TestSFX : MonoBehaviour
{
    [SerializeField] private AudioClip sfxClip;
    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        audioSource.loop = false;
        audioSource.spatialBlend = 0f;
    }

    public void OnClickPlaySFX()
    {
        if (sfxClip != null)
        {
            audioSource.PlayOneShot(sfxClip);
        }
    }
}

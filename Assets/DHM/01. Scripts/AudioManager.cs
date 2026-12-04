using UnityEngine;
using UnityEngine.Audio;

public enum EAudioMixerType { Master, BGM, SFX }
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    [SerializeField] private AudioMixer audioMixer;

    private bool[] isMute = new bool[3];
    private float[] unmutedDecibels = new float[3];

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void SetAudioVolume(EAudioMixerType audioMixerType, float volume)
    {
        float decibels = 20f * Mathf.Log10(Mathf.Max(volume, 0.0001f));
        int type = (int)audioMixerType;
        if (isMute[type])
            unmutedDecibels[type] = decibels;
        else
            audioMixer.SetFloat(audioMixerType.ToString(), decibels);
    }

    public void SetAudioMute(EAudioMixerType audioMixerType)
    {
        int type = (int)audioMixerType;

        string parameter = audioMixerType.ToString();
        if (!isMute[type])
        {
            audioMixer.GetFloat(parameter, out unmutedDecibels[type]);
            audioMixer.SetFloat(parameter, -80f);
        }
        else
        {
            audioMixer.SetFloat(parameter, unmutedDecibels[type]);
        }

        isMute[type] = !isMute[type];
    }

    public void MuteMaster()
    {
        AudioManager.Instance.SetAudioMute(EAudioMixerType.Master);
    }

    public void ChangeVolumeMaster(float volume)
    {
        AudioManager.Instance.SetAudioVolume(EAudioMixerType.Master, volume);
    }

    public void MuteBGM()
    {
        AudioManager.Instance.SetAudioMute(EAudioMixerType.BGM);
    }

    public void ChangeVolumeBGM(float volume)
    {
        AudioManager.Instance.SetAudioVolume(EAudioMixerType.BGM, volume);
    }

    public void MuteSFX()
    {
        AudioManager.Instance.SetAudioMute(EAudioMixerType.SFX);
    }

    public void ChangeVolumeSFX(float volume)
    {
        AudioManager.Instance.SetAudioVolume(EAudioMixerType.SFX, volume);
    }
}

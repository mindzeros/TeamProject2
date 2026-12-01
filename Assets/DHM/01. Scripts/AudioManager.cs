using UnityEngine;
using UnityEngine.Audio;

public enum EAudioMixerType { Master, BGM, SFX }
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    [SerializeField] private AudioMixer audioMixer;

    private bool[] isMute = new bool[3];
    private float[] audioVolumes = new float[3];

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
        audioMixer.SetFloat(audioMixerType.ToString(), Mathf.Log10(volume) * 20);
    }

    public void SetAudioMute(EAudioMixerType audioMixerType)
    {
        int type = (int)audioMixerType;

        if(!isMute[type])
        {
            isMute[type] = true;
            audioMixer.GetFloat(audioMixerType.ToString(), out float curVolume);
            audioVolumes[type] = curVolume;
            SetAudioVolume(audioMixerType, 0.001f);
        }
        else
        {
            isMute[type] = false;
            SetAudioVolume(audioMixerType, audioVolumes[type]);
        }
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
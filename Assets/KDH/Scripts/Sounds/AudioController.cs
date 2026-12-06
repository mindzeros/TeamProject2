using System.Collections.Generic;
using UnityEngine;

namespace KDH.Scripts.Sounds
{
    public class AudioController : MonoBehaviour
    {
        [SerializeField] private AudioSource sfx;
        [SerializeField] private AudioSource bgm;
        [SerializeField] private SoundListSO sounds;

        private Dictionary<AudioClip, SoundSO> _soundDict = new();
        public IReadOnlyDictionary<AudioClip, SoundSO> SoundDict => _soundDict;

        private void Awake()
        {
            foreach (var sound in sounds.list)
            {
                _soundDict.TryAdd(sound.clip, sound);
            }
        }

        public void PlaySFX(SoundSO type)
        {
            if (SoundDict.TryGetValue(type.clip, out SoundSO sound))
            {
                if (sound.audioType == SoundType.BGM)
                {
                    return;
                }

                sfx.clip = sound.clip;

                sfx.time = sound.startTime;

                sfx.loop = sound.loop;

                sfx.volume = sound.volume;

                if (sound.randomizePitch)
                {
                    sfx.pitch = sound.randomizePitchRange; 
                }
                else 
                {
                    sfx.pitch = sound.basePitch; 
                }

                sfx.Play();
            }
        }

        public void PlayBGM(SoundSO type)
        {
            if (SoundDict.TryGetValue(type.clip, out SoundSO sound))
            {
                if (sound.audioType == SoundType.SFX)
                {
                    return;
                }

                bgm.clip = sound.clip;

                bgm.time = sound.startTime;

                bgm.loop = sound.loop;

                bgm.volume = sound.volume;

                if (sound.randomizePitch)
                {
                    bgm.pitch = sound.randomizePitchRange;
                }
                else
                {
                    bgm.pitch = sound.basePitch;
                }

                bgm.Play();
            }
        }
    }
}

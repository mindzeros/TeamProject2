using System;
using System.Collections.Generic;
using UnityEngine;

namespace KDH.Scripts.Sounds
{
    [Serializable]
    public struct SoundMapping
    {
        public Sound sound;
        public SoundSO soundSO;
    }

    public class AudioController : MonoBehaviour
    {
        [SerializeField] private AudioSource sfx;
        [SerializeField] private AudioSource bgm;
        [SerializeField] private List<SoundMapping> sounds;

        private Dictionary<Sound, SoundSO> _soundDict = new();
        public IReadOnlyDictionary<Sound, SoundSO> SoundDict => _soundDict;

        private void Awake()
        {
            foreach (var mapping in sounds)
            {
                // null 체크 추가 및 enum을 키로 등록
                if (mapping.soundSO != null)
                {
                    _soundDict.TryAdd(mapping.sound, mapping.soundSO);
                }
            }
        }

        public void PlaySFX(Sound type)
        {
            if (SoundDict.TryGetValue(type, out SoundSO sound))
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

        public void PlayBGM(Sound type)
        {
            if (SoundDict.TryGetValue(type, out SoundSO sound))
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

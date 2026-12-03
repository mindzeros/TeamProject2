using System.Collections.Generic;
using UnityEngine;

namespace KDH.Scripts.Sounds
{
    public class AudioController : MonoBehaviour
    {
        [SerializeField] private AudioSource sfx;
        [SerializeField] private AudioSource bgm;
        [SerializeField] private SoundListSO sounds;

        private Dictionary<SoundType, SoundSO> _soundDict = new();
        public IReadOnlyDictionary<SoundType, SoundSO> SoundDict => _soundDict;

        private void Awake()
        {
            foreach (var sound in sounds.list)
            {
                _soundDict.TryAdd(sound.audioType, sound);
            }
        }

        public void PlaySFX(SoundType type)
        {
            if (SoundDict.TryGetValue(type, out SoundSO sound))
            {
                if (sound.audioType == SoundType.BGM)
                {
                    return;
                }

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
            }
        }

        public void PlayBGM(SoundType type)
        {
            if (SoundDict.TryGetValue(type, out SoundSO sound))
            {
                if (sound.audioType == SoundType.SFX)
                {
                    return;
                }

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
            }
        }
    }
}

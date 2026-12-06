using System.Collections.Generic;
using UnityEngine;

namespace KDH.Scripts.Sounds
{
    public class BGMPlayer : MonoBehaviour
    {
        [SerializeField] private AudioSource bgmSource;
        [SerializeField] private List<SoundSO> bgms = new List<SoundSO>();

        [Header("재생 간격 (초)")]
        [SerializeField, Min(0f)] private float minWaitTime = 180f;
        [SerializeField, Range(180, 360)] private float playRangeTime = 360f;

        [SerializeField] private bool playOnStart = false;

        private float _timer;
        private int _lastIndex = -1;

        private void Start()
        {
            _timer = playOnStart ? 0f : GetRandomWaitTime();
        }

        private void Update()
        {
            if (bgms.Count == 0 || bgmSource == null) return;

            if (bgmSource.isPlaying) return;

            _timer -= Time.deltaTime;
            if (_timer > 0f) return;

            PlayRandomBGM();
            _timer = GetRandomWaitTime();
        }

        private float GetRandomWaitTime()
        {
            float max = Mathf.Max(minWaitTime, playRangeTime);
            return Random.Range(minWaitTime, max);
        }

        private void PlayRandomBGM()
        {
            int index = GetRandomIndex();
            SoundSO sound = bgms[index];
            if (sound == null || sound.clip == null || sound.audioType != SoundType.BGM) return;

            _lastIndex = index;

            bgmSource.clip = sound.clip;
            bgmSource.volume = sound.volume;
            bgmSource.pitch = sound.basePitch;
            bgmSource.loop = false;
            bgmSource.timeSamples = Mathf.Clamp(
                (int)(sound.startTime * sound.clip.frequency),
                0, sound.clip.samples - 1);
            bgmSource.Play();
        }
        private int GetRandomIndex()
        {
            if (bgms.Count == 1) return 0;

            int index;
            do
            {
                index = Random.Range(0, bgms.Count);
            } while (index == _lastIndex);

            return index;
        }
    }
}
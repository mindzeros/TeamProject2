using UnityEngine;

public enum Sound
{
    AppleEat,
    Blanket,
    Curtain,
    DarkSFX,
    Drink,
    Eat,
    ErrorSound,
    Flash,
    JumpScare,
    Laughter,
    Laughter1,
    ManScream,
    MouseClick,
    Nature,
    SadSFX,
    Scream,
    Siren,
    TestSFX,
    Void,
    WaterSplash,
    Drop,
    GirlCrySound,
    WowGoodSound,
    Box,
    sound_I,
    sound_II
}

public enum SoundType
{
    SFX, BGM
}

namespace KDH.Scripts.Sounds
{
    [CreateAssetMenu(fileName = "SoundData", menuName = "SO/KDH/SoundData")]
    public class SoundSO : ScriptableObject
    {
        public SoundType audioType;
        public AudioClip clip;
        public bool loop;
        public bool randomizePitch;

        public float startTime;
        [Range(0, 1f)] public float randomizePitchRange = 0.1f;
        [Range(0, 1f)] public float volume = 1f;
        [Range(0, 3f)] public float basePitch = 1f;
    }
}

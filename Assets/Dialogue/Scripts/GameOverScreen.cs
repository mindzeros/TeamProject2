using TMPro;
using UnityEngine;

public sealed class GameOverScreen : MonoBehaviour
{
    [SerializeField] private TMP_Text deathCauseText;

    private void Start()
    {
        string cause = DeathSequence.ConsumeDeathCause();
        deathCauseText.text = string.IsNullOrWhiteSpace(cause) ? "" : $"사망 원인: {cause}";
    }
}

using UnityEngine;
using UnityEngine.InputSystem;

public sealed class DeathDialogueTestInput : MonoBehaviour
{
    [SerializeField] private DeathSequence deathSequence;

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
            return;

        if (keyboard.digit1Key.wasPressedThisFrame || keyboard.numpad1Key.wasPressedThisFrame)
            deathSequence.PlayNightVision();
    }
}

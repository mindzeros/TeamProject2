using UnityEngine;
using UnityEngine.InputSystem;
using Yarn.Unity;

public sealed class DialogueBackgroundTestInput : MonoBehaviour
{
    [SerializeField] private DialogueRunner dialogueRunner;

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null || dialogueRunner.IsDialogueRunning)
            return;

        if (keyboard.digit1Key.wasPressedThisFrame || keyboard.numpad1Key.wasPressedThisFrame)
            dialogueRunner.StartDialogue("Death_Flash").Forget();
        else if (keyboard.digit2Key.wasPressedThisFrame || keyboard.numpad2Key.wasPressedThisFrame)
            dialogueRunner.StartDialogue("Death_NightVision").Forget();
    }
}

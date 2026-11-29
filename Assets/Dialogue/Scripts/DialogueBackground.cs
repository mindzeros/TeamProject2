using System;
using UnityEngine;
using UnityEngine.UI;
using Yarn.Unity;

public sealed class DialogueBackground : MonoBehaviour
{
    [Serializable]
    private struct NodeBackground
    {
        public string nodeName;
        public Sprite sprite;
    }

    [SerializeField] private DialogueRunner dialogueRunner;
    [SerializeField] private Canvas dialogueCanvas;
    [SerializeField] private NodeBackground[] backgrounds = Array.Empty<NodeBackground>();

    private Image backgroundImage;
    private AspectRatioFitter aspectRatioFitter;

    private void Awake()
    {
        var background = new GameObject("Cutscene Background", typeof(RectTransform),
            typeof(Image), typeof(AspectRatioFitter));
        backgroundImage = background.GetComponent<Image>();
        backgroundImage.raycastTarget = false;
        backgroundImage.enabled = false;
        aspectRatioFitter = background.GetComponent<AspectRatioFitter>();

        var rect = backgroundImage.rectTransform;
        rect.SetParent(dialogueCanvas.transform, false);
        rect.SetAsFirstSibling();
    }

    private void OnEnable()
    {
        dialogueRunner.onNodeStart?.AddListener(ShowForNode);
        dialogueRunner.onDialogueComplete?.AddListener(Hide);
    }

    private void OnDisable()
    {
        dialogueRunner.onNodeStart?.RemoveListener(ShowForNode);
        dialogueRunner.onDialogueComplete?.RemoveListener(Hide);
        Hide();
    }

    private void ShowForNode(string nodeName)
    {
        foreach (NodeBackground background in backgrounds)
        {
            if (background.nodeName != nodeName || background.sprite == null)
                continue;

            backgroundImage.sprite = background.sprite;
            Rect spriteRect = background.sprite.rect;
            aspectRatioFitter.aspectRatio = spriteRect.width / spriteRect.height;
            aspectRatioFitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            backgroundImage.enabled = true;
            return;
        }

        Hide();
    }

    private void Hide()
    {
        if (backgroundImage != null)
            backgroundImage.enabled = false;
    }
}

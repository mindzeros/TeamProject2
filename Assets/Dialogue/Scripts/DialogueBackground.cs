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
    [SerializeField] private DialogueFramePresenter framePresenter;
    [SerializeField] private string[] cutsceneSubtitleNodes = Array.Empty<string>();
    [SerializeField] private bool useBlackBackdrop;
    [SerializeField, Min(1f)] private float backgroundZoom = 1f;
    [SerializeField, Range(0f, 1f)] private float backgroundVerticalPivot = 0.5f;
    [SerializeField] private NodeBackground[] backgrounds = Array.Empty<NodeBackground>();

    private Image backgroundImage;
    private Image backdropImage;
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
        rect.pivot = new Vector2(0.5f, backgroundVerticalPivot);
        rect.localScale = Vector3.one * backgroundZoom;

        if (useBlackBackdrop)
        {
            var backdrop = new GameObject("Cutscene Backdrop", typeof(RectTransform), typeof(Image));
            backdropImage = backdrop.GetComponent<Image>();
            backdropImage.color = Color.black;
            backdropImage.enabled = false;

            var backdropRect = backdropImage.rectTransform;
            backdropRect.SetParent(dialogueCanvas.transform, false);
            backdropRect.SetAsFirstSibling();
            backdropRect.anchorMin = Vector2.zero;
            backdropRect.anchorMax = Vector2.one;
            backdropRect.offsetMin = Vector2.zero;
            backdropRect.offsetMax = Vector2.zero;
        }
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
            framePresenter?.SetCutsceneStyle(true);
            if (backdropImage != null)
                backdropImage.enabled = true;
            return;
        }

        HideBackground();
        framePresenter?.SetCutsceneStyle(Array.IndexOf(cutsceneSubtitleNodes, nodeName) >= 0);
    }

    private void Hide()
    {
        framePresenter?.SetCutsceneStyle(false);
        HideBackground();
    }

    private void HideBackground()
    {
        if (backdropImage != null)
            backdropImage.enabled = false;
        if (backgroundImage != null)
            backgroundImage.enabled = false;
    }
}

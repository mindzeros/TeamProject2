using System;
using UnityEngine;
using UnityEngine.UI;
using Yarn.Unity;

public sealed class DialogueBackground : MonoBehaviour
{
    private const string BackgroundCommand = "cutscene_background";

    [Serializable]
    private struct NodeBackground
    {
        public string nodeName;
        public Sprite sprite;
    }

    [Serializable]
    private struct CueBackground
    {
        public string cue;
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
    [SerializeField] private CueBackground[] cueBackgrounds = Array.Empty<CueBackground>();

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
        if (framePresenter != null)
            framePresenter.CutsceneArt = backgroundImage;
        aspectRatioFitter = background.GetComponent<AspectRatioFitter>();

        var rect = backgroundImage.rectTransform;
        rect.SetParent(dialogueCanvas.transform, false);
        rect.SetAsFirstSibling();
        rect.pivot = new Vector2(0.5f, backgroundVerticalPivot);
        rect.localScale = Vector3.one * backgroundZoom;

        var backdrop = new GameObject("Cutscene Backdrop", typeof(RectTransform), typeof(Image));
        backdropImage = backdrop.GetComponent<Image>();
        backdropImage.color = Color.black;
        backdropImage.raycastTarget = false;
        backdropImage.enabled = false;

        var backdropRect = backdropImage.rectTransform;
        backdropRect.SetParent(dialogueCanvas.transform, false);
        backdropRect.SetAsFirstSibling();
        backdropRect.anchorMin = Vector2.zero;
        backdropRect.anchorMax = Vector2.one;
        backdropRect.offsetMin = Vector2.zero;
        backdropRect.offsetMax = Vector2.zero;
    }

    private void OnEnable()
    {
        dialogueRunner.onNodeStart?.AddListener(ShowForNode);
        dialogueRunner.onDialogueComplete?.AddListener(Hide);
        dialogueRunner.AddCommandHandler<string>(BackgroundCommand, ShowForCue);
    }

    private void OnDisable()
    {
        dialogueRunner.onNodeStart?.RemoveListener(ShowForNode);
        dialogueRunner.onDialogueComplete?.RemoveListener(Hide);
        dialogueRunner.RemoveCommandHandler(BackgroundCommand);
        Hide();
    }

    private void ShowForNode(string nodeName)
    {
        foreach (NodeBackground background in backgrounds)
        {
            if (background.nodeName != nodeName || background.sprite == null)
                continue;

            ShowBackground(background.sprite);
            return;
        }

        HideBackground();
        framePresenter?.SetCutsceneStyle(Array.IndexOf(cutsceneSubtitleNodes, nodeName) >= 0);
    }

    private void ShowForCue(string cue)
    {
        if (cue == "black")
        {
            backgroundImage.enabled = false;
            backdropImage.enabled = true;
            framePresenter?.SetCutsceneStyle(true);
            return;
        }

        foreach (CueBackground background in cueBackgrounds)
        {
            if (background.cue != cue || background.sprite == null)
                continue;

            ShowBackground(background.sprite);
            return;
        }

        Debug.LogWarning($"Cutscene background '{cue}' is not registered.", this);
    }

    private void ShowBackground(Sprite sprite)
    {
        backgroundImage.sprite = sprite;
        Rect spriteRect = sprite.rect;
        aspectRatioFitter.aspectRatio = spriteRect.width / spriteRect.height;
        aspectRatioFitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        backgroundImage.enabled = true;
        backdropImage.enabled = useBlackBackdrop;
        framePresenter?.SetCutsceneStyle(true);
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

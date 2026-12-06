using DG.Tweening;
using TMPro;
using UnityEngine;
using Yarn.Unity;

[AddComponentMenu("Dialogue/Dialogue Frame Presenter")]
public sealed class DialogueFramePresenter : DialoguePresenterBase
{
    [SerializeField] private GameObject frame;
    [SerializeField] private GameObject continueArea;
    [SerializeField] private RectTransform continueArrow;
    [SerializeField] private CanvasGroup lastLineText;
    [SerializeField, Min(0f)] private float lastLineFadeDuration = 0.25f;

    [SerializeField] private LinePresenter linePresenter;
    [SerializeField] private TMP_Text cutsceneTextTemplate;
    [SerializeField] private OptionsPresenter regularOptionsPresenter;
    [SerializeField] private OptionsPresenter cutsceneOptionsPresenter;

    private TMP_Text regularText;
    private TMP_Text regularCharacterNameText;
    private bool regularShowCharacterNameInLine;
    private Transform regularContinueParent;
    private Vector2 regularArrowPosition;
    private CanvasGroup regularTextGroup;
    private TMP_Text cutsceneText;
    private CanvasGroup cutsceneTextGroup;
    private RectTransform cutscenePanel;
    private Vector2 cutscenePanelPosition;
    private RectTransform shakingArt;
    private Vector2 shakingArtPosition;
    private Tween cutsceneShake;
    private bool dialogueActive;
    private bool usingCutsceneStyle;

    internal UnityEngine.UI.Image CutsceneArt { private get; set; }

    private void Awake()
    {
        HideFrame();

        if (linePresenter == null || cutsceneTextTemplate == null)
            return;

        regularText = linePresenter.lineText;
        regularCharacterNameText = linePresenter.characterNameText;
        regularShowCharacterNameInLine = linePresenter.showCharacterNameInLine;
        regularContinueParent = continueArea.transform.parent;
        regularArrowPosition = continueArrow.anchoredPosition;
        regularTextGroup = linePresenter.canvasGroup;
        var panel = new GameObject("Cutscene Dialogue Panel", typeof(RectTransform),
            typeof(UnityEngine.UI.Image), typeof(CanvasGroup));
        var panelImage = panel.GetComponent<UnityEngine.UI.Image>();
        panelImage.color = new Color(0f, 0f, 0f, 0.7f);
        panelImage.raycastTarget = false;

        var templateRect = cutsceneTextTemplate.rectTransform;
        cutscenePanel = panelImage.rectTransform;
        var padding = new Vector2(24f, 12f);
        cutscenePanel.SetParent(frame.transform.parent, false);
        cutscenePanel.anchorMin = templateRect.anchorMin;
        cutscenePanel.anchorMax = templateRect.anchorMax;
        cutscenePanel.offsetMin = templateRect.offsetMin - padding;
        cutscenePanel.offsetMax = templateRect.offsetMax + padding;
        cutscenePanelPosition = cutscenePanel.anchoredPosition;

        cutsceneText = Instantiate(cutsceneTextTemplate, cutscenePanel, false);
        cutsceneText.name = "Cutscene Dialogue Text";
        var textRect = cutsceneText.rectTransform;
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = padding;
        textRect.offsetMax = -padding;
        cutsceneText.GetComponent<CanvasGroup>().alpha = 1f;

        cutsceneTextGroup = panel.GetComponent<CanvasGroup>();
        cutsceneTextGroup.alpha = 0f;
        panel.SetActive(false);
    }

    internal void SetCutsceneStyle(bool useCutsceneStyle)
    {
        if (cutsceneText == null || usingCutsceneStyle == useCutsceneStyle)
            return;

        usingCutsceneStyle = useCutsceneStyle;
        continueArea.transform.SetParent(useCutsceneStyle ? cutsceneTextGroup.transform : regularContinueParent, false);
        continueArrow.anchoredPosition = useCutsceneStyle ? new Vector2(-24f, 12f) : regularArrowPosition;
        cutsceneTextGroup.gameObject.SetActive(useCutsceneStyle);
        linePresenter.lineText = useCutsceneStyle ? cutsceneText : regularText;
        linePresenter.canvasGroup = useCutsceneStyle ? cutsceneTextGroup : regularTextGroup;
        linePresenter.characterNameText = useCutsceneStyle ? null : regularCharacterNameText;
        linePresenter.showCharacterNameInLine = useCutsceneStyle || regularShowCharacterNameInLine;

        if (linePresenter.Typewriter != null)
            linePresenter.Typewriter.TextElement = linePresenter.lineText;

        frame.SetActive(dialogueActive && !useCutsceneStyle);
    }

    public override async YarnTask OnDialogueStartedAsync()
    {
        dialogueActive = true;
        frame.SetActive(!usingCutsceneStyle);
        if (regularOptionsPresenter != null)
            await regularOptionsPresenter.OnDialogueStartedAsync();
        if (cutsceneOptionsPresenter != null)
            await cutsceneOptionsPresenter.OnDialogueStartedAsync();
    }

    public override YarnTask RunLineAsync(LocalizedLine line, LineCancellationToken token)
    {
        lastLineText.alpha = 0f;
        continueArea.SetActive(true);
        if (usingCutsceneStyle && System.Array.IndexOf(line.Metadata, "ending_shake") >= 0)
        {
            StopCutsceneShake();
            var strength = new Vector2(18f, 9f);
            var shake = DOTween.Sequence()
                .SetUpdate(true)
                .SetLink(cutscenePanel.gameObject)
                .Join(cutscenePanel.DOShakeAnchorPos(0.45f, strength, 16));
            if (CutsceneArt != null && CutsceneArt.enabled)
            {
                shakingArt = CutsceneArt.rectTransform;
                shakingArtPosition = shakingArt.anchoredPosition;
                shake.Join(shakingArt.DOShakeAnchorPos(0.45f, strength, 16));
            }
            cutsceneShake = shake;
        }
        return regularOptionsPresenter != null ? regularOptionsPresenter.RunLineAsync(line, token) : YarnTask.CompletedTask;
    }

    public override async YarnTask<DialogueOption> RunOptionsAsync(
        DialogueOption[] dialogueOptions, LineCancellationToken token)
    {
        continueArea.SetActive(false);
        if (usingCutsceneStyle)
        {
            // The typewriter hides the line's characters when the player advances to the choices.
            cutsceneText.maxVisibleCharacters = int.MaxValue;
            cutsceneTextGroup.alpha = 1f;
            return cutsceneOptionsPresenter != null
                ? await cutsceneOptionsPresenter.RunOptionsAsync(dialogueOptions, token)
                : null;
        }

        if (regularOptionsPresenter == null)
        {
            await Effects.FadeAlphaAsync(lastLineText, 0f, 1f, lastLineFadeDuration, token.HurryUpToken);
            return null;
        }

        var selection = regularOptionsPresenter.RunOptionsAsync(dialogueOptions, token);
        await Effects.FadeAlphaAsync(lastLineText, 0f, 1f, lastLineFadeDuration, token.HurryUpToken);
        return await selection;
    }

    public override async YarnTask OnDialogueCompleteAsync()
    {
        HideFrame();
        if (regularOptionsPresenter != null)
            await regularOptionsPresenter.OnDialogueCompleteAsync();
        if (cutsceneOptionsPresenter != null)
            await cutsceneOptionsPresenter.OnDialogueCompleteAsync();
    }

    private void StopCutsceneShake()
    {
        if (cutsceneShake == null)
            return;

        cutsceneShake.Kill();
        cutsceneShake = null;
        cutscenePanel.anchoredPosition = cutscenePanelPosition;
        if (shakingArt != null)
        {
            shakingArt.anchoredPosition = shakingArtPosition;
            shakingArt = null;
        }
    }

    private void HideFrame()
    {
        StopCutsceneShake();
        dialogueActive = false;
        frame.SetActive(false);
        continueArea.SetActive(false);
        lastLineText.alpha = 0f;
        if (cutsceneTextGroup != null)
            cutsceneTextGroup.alpha = 0f;
    }
}

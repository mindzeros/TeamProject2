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
    private Tween cutsceneShake;
    private bool dialogueActive;
    private bool usingCutsceneStyle;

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

    public override YarnTask OnDialogueStartedAsync()
    {
        dialogueActive = true;
        frame.SetActive(!usingCutsceneStyle);
        return YarnTask.CompletedTask;
    }

    public override YarnTask RunLineAsync(LocalizedLine line, LineCancellationToken token)
    {
        lastLineText.alpha = 0f;
        continueArea.SetActive(true);
        if (usingCutsceneStyle && System.Array.IndexOf(line.Metadata, "ending_shake") >= 0)
        {
            StopCutsceneShake();
            cutsceneShake = cutscenePanel.DOShakeAnchorPos(0.45f, new Vector2(18f, 9f), 16)
                .SetUpdate(true)
                .SetLink(cutscenePanel.gameObject);
        }
        return YarnTask.CompletedTask;
    }

    public override async YarnTask<DialogueOption> RunOptionsAsync(
        DialogueOption[] dialogueOptions, LineCancellationToken token)
    {
        continueArea.SetActive(false);
        await Effects.FadeAlphaAsync(lastLineText, 0f, 1f, lastLineFadeDuration, token.HurryUpToken);
        return null;
    }

    public override YarnTask OnDialogueCompleteAsync()
    {
        HideFrame();
        return YarnTask.CompletedTask;
    }

    private void StopCutsceneShake()
    {
        if (cutsceneShake == null)
            return;

        cutsceneShake.Kill();
        cutsceneShake = null;
        cutscenePanel.anchoredPosition = cutscenePanelPosition;
    }

    private void HideFrame()
    {
        StopCutsceneShake();
        dialogueActive = false;
        frame.SetActive(false);
        continueArea.SetActive(false);
        lastLineText.alpha = 0f;
    }
}

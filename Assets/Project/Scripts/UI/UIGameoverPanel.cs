using System.Collections;
using System.Collections.Generic;
using Coffee.UIEffects;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIGameoverPanel : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private TextMeshProUGUI levelReachedTxt;
    [SerializeField] private TextMeshProUGUI questionsAnsweredTxt;
    [SerializeField] private TextMeshProUGUI prizeAmountTxt;
    [Space(10)]
    [SerializeField] private Button restartBtn;
    [SerializeField] private Button menuBtn;
    [Space(10)]
    [SerializeField] private UIEffect ribbonEffect;
    [SerializeField] private TextMeshProUGUI ribbonTxt;
    [Space(10)]
    [SerializeField] private Image backgroundPanelImage;
    [SerializeField] private RectTransform panelRT;
    private RectTransform prizeAmountRT;
    private RectTransform levelReachedRT;
    private RectTransform questionsAnsweredRT;
    private RectTransform ribbonRT;

    private Color winningRibbonColor = new Color(-0.051f, 1, -0.094f, 1);
    private Color loosingRibbonColor = new Color(-0.279f, 1, -0.094f, 1);
    private Sequence animationSequence;
    void Awake()
    {
        prizeAmountRT = prizeAmountTxt.GetComponent<RectTransform>();
        levelReachedRT = levelReachedTxt.GetComponent<RectTransform>();
        questionsAnsweredRT = questionsAnsweredTxt.GetComponent<RectTransform>();
        ribbonRT = ribbonEffect.GetComponent<RectTransform>();

        restartBtn.onClick.AddListener(OnRestartPressed);
        menuBtn.onClick.AddListener(OnMenuPressed);

        DisableButtons();

        EventBus.Subscribe<Gameover_event>(OnGameover);

        gameObject.SetActive(false);
    }
    private void OnRestartPressed()
    {
        EventBus.Publish(new PlaySFX_event { sfxType = SFXType.DefaultBtnClick });

        DisableButtons();

        SceneManager.LoadScene(SceneType.LoadingScene.ToString());
    }
    private void OnMenuPressed()
    {
        EventBus.Publish(new PlaySFX_event { sfxType = SFXType.DefaultBtnClick });

        SceneManager.LoadScene(SceneType.Menu.ToString());
    }
    private void OnGameover(Gameover_event e)
    {
        SetParameters(e);

        // Animation
        animationSequence = DOTween.Sequence();

        ResettingColors();

        panelRT.localScale = Vector3.zero;


        // Animation if player won
        if (e.isWin)
        {
            EventBus.Publish(new PlaySFX_event { sfxType = SFXType.Win });

            ribbonRT.localScale = new Vector3(0, 0, 1);
            prizeAmountRT.localScale = Vector3.zero;
            prizeAmountTxt.alpha = 1;

            gameObject.SetActive(true);

            animationSequence.Append(panelRT.DOScale(Vector3.one, 0.6f).SetEase(Ease.OutCubic));
            animationSequence.Join(backgroundPanelImage.DOFade(0.9f, 0.6f).SetEase(Ease.OutCubic));

            animationSequence.Append(ribbonRT.DOScaleX(1, 1f).SetEase(Ease.OutBack));
            animationSequence.Join(ribbonRT.DOScaleY(1, 0.6f).SetEase(Ease.OutBack));

            animationSequence.Append(levelReachedTxt.DOFade(1f, 0.2f));
            animationSequence.Join(levelReachedRT.DOPunchScale(Vector3.one * 0.2f, 0.8f));
            animationSequence.Join(levelReachedRT.DOPunchRotation(Vector3.forward * 30f, 0.8f));

            animationSequence.Append(questionsAnsweredTxt.DOFade(1f, 0.8f));
            animationSequence.Join(questionsAnsweredRT.DOPunchScale(Vector3.one * 0.2f, 0.8f));
            animationSequence.Join(questionsAnsweredRT.DOPunchRotation(Vector3.forward * 30f, 0.8f));

            animationSequence.Append(prizeAmountRT.DOScale(Vector3.one, 1.2f).SetEase(Ease.OutBack));
        }
        // Animation if player lost
        else
        {
            EventBus.Publish(new PlaySFX_event { sfxType = SFXType.Loose });

            ribbonRT.localScale = new Vector3(1, 0, 1);

            gameObject.SetActive(true);

            animationSequence.Append(panelRT.DOScale(Vector3.one, 0.6f).SetEase(Ease.OutCubic));
            animationSequence.Join(backgroundPanelImage.DOFade(0.9f, 0.6f).SetEase(Ease.OutCubic));

            animationSequence.Append(ribbonRT.DOScaleY(1, 1.4f).SetEase(Ease.OutCubic));

            animationSequence.Append(levelReachedTxt.DOFade(1f, 0.8f));

            animationSequence.Append(questionsAnsweredTxt.DOFade(1f, 0.8f));

            animationSequence.Append(prizeAmountTxt.DOFade(1f, 1.2f));
        }
        animationSequence.OnComplete(EnableButtons);

        animationSequence.Play();
    }
    private void SetParameters(Gameover_event e)
    {
        levelReachedTxt.SetText(e.levelReached.ToString());
        questionsAnsweredTxt.SetText(e.questionAnswered.ToString());
        prizeAmountTxt.SetText(e.prizeAmount.ToString());

        ribbonTxt.SetText(e.isWin ? "YOU WON" : "YOU LOST");
        ribbonEffect.color = e.isWin ? winningRibbonColor : loosingRibbonColor;
    }
    private void ResettingColors()
    {
        prizeAmountTxt.alpha = 0;

        levelReachedTxt.alpha = 0;

        questionsAnsweredTxt.alpha = 0;

        Color color = backgroundPanelImage.color;
        color.a = 0;
        backgroundPanelImage.color = color;
    }
    private void DisableButtons()
    {
        restartBtn.interactable = false;
        menuBtn.interactable = false;
    }
    private void EnableButtons()
    {
        restartBtn.interactable = true;
        menuBtn.interactable = true;
    }
    void OnDestroy()
    {
        EventBus.Unsubscribe<Gameover_event>(OnGameover);
    }
}

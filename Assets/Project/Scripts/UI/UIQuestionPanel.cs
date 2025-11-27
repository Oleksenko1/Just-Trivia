using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using DG.Tweening;

public class UIQuestionPanel : MonoBehaviour
{
    [SerializeField] private RectTransform panelRT;
    [SerializeField] private TextMeshProUGUI questionTxt;
    private Color defaultTxtColor;
    private Color clearTxtColor;
    void Awake()
    {
        defaultTxtColor = questionTxt.color;
        clearTxtColor = defaultTxtColor;
        clearTxtColor.a = 0;

        questionTxt.SetText(string.Empty);

        EventBus.Subscribe<NextQuestion_event>(OnNextQuestion);
    }
    public void OnNextQuestion(NextQuestion_event e)
    {
        if (e.question == null) return;


        // Resetting
        DOTween.Kill(panelRT);
        DOTween.Kill(questionTxt);

        panelRT.localScale = Vector3.one;
        questionTxt.color = defaultTxtColor;

        // Animation with change of a text
        panelRT.DOPunchScale(Vector3.one * 0.1f, 1f, 0, 0.2f);
        questionTxt.DOColor(clearTxtColor, 0.5f).OnComplete(() =>
        {
            EventBus.Publish(new PlaySFX_event { sfxType = SFXType.QuestionAsked });
            
            questionTxt.SetText(e.question.questionContent);
            questionTxt.DOColor(defaultTxtColor, 0.5f);
        });
    }
    void OnDestroy()
    {
        EventBus.Unsubscribe<NextQuestion_event>(OnNextQuestion);
    }
}

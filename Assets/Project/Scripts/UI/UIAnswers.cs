using System.Collections;
using System.Collections.Generic;
using Coffee.UIEffects;
using Coffee.UIEffects.Timeline;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using System.Linq;

public class UIAnswers : MonoBehaviour
{
    [SerializeField] private List<Button> buttons = new List<Button>();
    private Dictionary<int, AnswerButton> answerButtons = new Dictionary<int, AnswerButton>();
    private Color defaultBtnColor;
    private Color selectedBtnColor;
    private Color correctBtnColor;
    private Color wrongBtnColor;
    private Color disabledBtnColor;

    private Color defaultTxtColor;
    private Color clearTxtColor;
    void Awake()
    {
        InitializeButtons();

        InitializeColors();

        EventBus.Subscribe<NextQuestion_event>(OnNextQuestion);
    }
    private void InitializeButtons()
    {
        int id = 0;
        foreach (Button button in buttons)
        {
            var text = button.GetComponentInChildren<TextMeshProUGUI>();
            var effect = button.GetComponent<UIEffect>();

            answerButtons.Add(id, new AnswerButton() { id = id, button = button, UiEffect = effect, text = text });

            text.SetText(string.Empty);

            id++;
        }
    }
    private void OnNextQuestion(NextQuestion_event e)
    {
        List<string> answersList = e.question.wrongAnswers;
        answersList.Add(e.question.correctAnswer);

        answersList = ShuffleAnswers(answersList);

        // Resetting every question and giving them answer variant 
        for (int i = 0; i < answerButtons.Count; i++)
        {
            var answerButton = answerButtons[i];

            answerButton.UiEffect.color = defaultBtnColor;
            answerButton.button.interactable = false;
            answerButton.text.color = clearTxtColor;
            answerButton.text.SetText(answersList[i]);
            answerButton.text.DOColor(defaultTxtColor, 1f).OnComplete(() => answerButton.button.interactable = true);
        }
    }
    private void InitializeColors()
    {
        defaultBtnColor = answerButtons[0].UiEffect.color;
        selectedBtnColor = new Color(-0.184f, 0, 0, 1); // Light orange
        correctBtnColor = new Color(0, 0, 0, 1); // Green
        wrongBtnColor = new Color(-0.273f, 0, 0, 1); // Red
        disabledBtnColor = new Color(defaultBtnColor.r, -1, -0.238f, 1); // Grey

        defaultTxtColor = answerButtons[0].text.color;
        clearTxtColor = defaultTxtColor;
        clearTxtColor.a = 0;

        ResetAllButtons();
    }
    private void ResetAllButtons()
    {
        foreach (AnswerButton answerButton in answerButtons.Values)
        {
            answerButton.UiEffect.color = disabledBtnColor;
            answerButton.button.interactable = false;

            answerButton.text.SetText(string.Empty);
        }
    }
    private List<string> ShuffleAnswers(List<string> answers)
    {
        System.Random rnd = new System.Random();
        var list = answers;

        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = rnd.Next(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
        return list;
    }
}

public class AnswerButton
{
    public int id;
    public Button button;
    public UIEffect UiEffect;
    public TextMeshProUGUI text;
}

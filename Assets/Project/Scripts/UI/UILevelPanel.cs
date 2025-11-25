using System.Collections;
using System.Collections.Generic;
using Coffee.UIEffects;
using TMPro;
using UnityEngine;

public class UILevelPanel : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private Transform stageUnitPf;
    [SerializeField] private Transform stageUnitsParent;
    [Space(10)]
    [SerializeField] private TextMeshProUGUI currentLevelTxt;
    [SerializeField] private TextMeshProUGUI nextLevelTxt;
    [Space(10)]
    [SerializeField] private TextMeshProUGUI currentPrizeTxt;
    [SerializeField] private TextMeshProUGUI nextPrizeTxt;
    private List<UIEffect> stageUnits = new List<UIEffect>();
    private Color currentStageColor;
    private Color passedStageColor;
    private Color nextStageColor;
    void Awake()
    {
        EventBus.Subscribe<StagePassed_event>(OnStagePassed);
        EventBus.Subscribe<LevelPassed_event>(OnLevelPassed);

        InitializeColors();
    }
    private void OnStagePassed(StagePassed_event e)
    {
        if (stageUnits.Count == 0)
            InitializeStageUnits(e.stagesAmount);

        var currentIndex = e.currentStage - 1;
        for (int i = 0; i < stageUnits.Count; i++)
        {
            if (i < currentIndex)
                stageUnits[i].color = passedStageColor;
            else if (i == currentIndex)
                stageUnits[i].color = currentStageColor;
            else
                stageUnits[i].color = nextStageColor;
        }
    }
    private void OnLevelPassed(LevelPassed_event e)
    {
        if (stageUnits.Count == 0)
            InitializeStageUnits(e.stagesAmount);

        // Setting color of stage units
        for (int i = 0; i < stageUnits.Count; i++)
        {
            if (i == 0)
            {
                stageUnits[i].color = currentStageColor;
                continue;
            }
            stageUnits[i].color = nextStageColor;
        }

        // Settings current and next levels
        currentLevelTxt.SetText((e.currentLevel).ToString());
        nextLevelTxt.SetText(e.nextLevel.ToString());

        // Setting prizes
        currentPrizeTxt.SetText(e.currentPrize.ToString());
        nextPrizeTxt.SetText(e.nextPrize.ToString());
    }
    private void InitializeColors()
    {
        passedStageColor = new Color(0, 0, 0, 1);
        currentStageColor = new Color(-0.132f, 1, 0, 1);
        nextStageColor = new Color(0, -1, -0.435f, 1);
    }
    private void InitializeStageUnits(int stagesAmount)
    {
        for (int i = 0; i < stagesAmount; i++)
        {
            var stageUnit = Instantiate(stageUnitPf, stageUnitsParent).GetComponent<UIEffect>();
            stageUnits.Add(stageUnit);
        }
    }
    void OnDestroy()
    {
        EventBus.Unsubscribe<StagePassed_event>(OnStagePassed);
        EventBus.Unsubscribe<LevelPassed_event>(OnLevelPassed);
    }
}

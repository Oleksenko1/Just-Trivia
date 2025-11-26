using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class LevelManager
{
    private const int DEFAULT_STAGES_REQUIRED = 3;
    private int stagesRequired;
    private int currentStage = 0;
    private int maxLevel = 6;
    private int currentLevel = 0;
    private StagePassed_event stagePassed_Event = new();
    private LevelPassed_event levelPassed_Event = new();
    private List<int> prizes;

    private int questionAnswered = 0;
    public LevelManager()
    {
        EventBus.Subscribe<NextQuestion_event>(OnNextQuestion);

        int[] prizesArray = { 0, 1000, 3000, 7000, 16000, 40000, 100000, 130000, 160000, 190000, 210000 };
        prizes = prizesArray.ToList();
    }
    public void Initialize(int stagesRequired)
    {
        this.stagesRequired = stagesRequired != 0 ? stagesRequired : DEFAULT_STAGES_REQUIRED;
    }

    private void OnNextQuestion(NextQuestion_event e)
    {
        questionAnswered++;

        // Iterates stage and level - postfactum. When a new question forms - it iterates to match this question
        if (currentStage == stagesRequired || currentStage <= 0)
        {
            currentStage = 1;
            currentLevel++;

            levelPassed_Event.currentPrize = prizes[currentLevel - 1];
            levelPassed_Event.nextPrize = prizes[currentLevel];
            levelPassed_Event.currentLevel = currentLevel;
            levelPassed_Event.nextLevel = currentLevel > maxLevel ? currentLevel : currentLevel + 1;
            levelPassed_Event.stagesAmount = stagesRequired;
            EventBus.Publish(levelPassed_Event);
        }
        else
        {
            currentStage++;

            stagePassed_Event.currentStage = currentStage;
            stagePassed_Event.stagesAmount = stagesRequired;
            EventBus.Publish(stagePassed_Event);
        }
    }
    public int GetQuestionsAsked() => questionAnswered;
    public int GetLevelReached() => currentLevel > maxLevel ? maxLevel : currentLevel;
    public int GetCurrentPrize() => prizes[currentLevel - 1];
    public int GetNextStageDifficulty()
    {
        return currentStage == stagesRequired || currentLevel == 0 ? currentLevel + 1 : currentLevel;
    }
    public bool IsMoreLevelsLeft()
    {
        return GetNextStageDifficulty() <= maxLevel;
    }
}

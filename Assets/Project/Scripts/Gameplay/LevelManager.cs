using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class LevelManager
{
    private int stagesRequired = 3;
    private int currentStage = 0;
    private int maxLevel = 6;
    private int currentLevel = 0;
    private StagePassed_event stagePassed_Event = new();
    private LevelPassed_event levelPassed_Event = new();
    private List<int> prizes;
    public LevelManager()
    {
        EventBus.Subscribe<NextQuestion_event>(OnNextQuestion);

        int[] prizesArray = { 0, 1000, 3000, 7000, 16000, 40000, 100000 };
        prizes = prizesArray.ToList();
    }
    private void OnNextQuestion(NextQuestion_event e)
    {
        if (currentStage == stagesRequired || currentStage <= 0)
        {
            currentStage = 1;
            currentLevel++;

            if (currentLevel > maxLevel)
            {
                Debug.Log($"<color=green>YOU WON!</color>");
                return;
            }

            levelPassed_Event.currentPrize = prizes[currentLevel - 1];
            levelPassed_Event.nextPrize = prizes[currentLevel];
            levelPassed_Event.nextLevel = currentLevel + 1;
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
}

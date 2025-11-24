using UnityEngine;

public class GameplayLoop
{
    private QuestionLoader questionLoader;
    private NextQuestion_event nextQuestion_Event = new();
    private int currentDifficulty = 1;
    public GameplayLoop(QuestionLoader questionLoader)
    {
        this.questionLoader = questionLoader;
    }
    public void Start()
    {
        Debug.Log("Gameplay loop started");

        nextQuestion_Event.question = questionLoader.GetNextQuestion(currentDifficulty);
        EventBus.Publish(nextQuestion_Event);
    }
}
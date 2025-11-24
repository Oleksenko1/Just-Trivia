using Cysharp.Threading.Tasks;
using UnityEngine;

public class GameplayLoop
{
    [Header("Stats")]
    private float revealDelay = 3f;
    private float delayForNextQuestion = 2f;

    private QuestionLoader questionLoader;
    private AnswersManager answersManager;
    private NextQuestion_event nextQuestion_Event = new();
    private int currentDifficulty = 1;
    private GameState currentState;
    public GameplayLoop(QuestionLoader questionLoader, AnswersManager answersManager)
    {
        this.questionLoader = questionLoader;
        this.answersManager = answersManager;

        EventBus.Subscribe<AnswerPressed_event>(OnAnswerPressed);
        EventBus.Subscribe<StagePassed_event>(OnStagePassed);
    }
    public void StartLoop()
    {
        Debug.Log("Gameplay loop started");

        currentState = GameState.WaitingForAnswer;
        nextQuestion_Event.question = questionLoader.GetNextQuestion(currentDifficulty);

        EventBus.Publish(nextQuestion_Event);
    }
    private void OnAnswerPressed(AnswerPressed_event e)
    {
        OnAnswerPressedAsync(e).Forget();
    }
    public async UniTask OnAnswerPressedAsync(AnswerPressed_event e)
    {
        if (currentState != GameState.WaitingForAnswer) return;

        currentState = GameState.RevealingAnswer;

        answersManager.OnAnswerPressed(e.answerButton);

        // Delay before revealing correct answer
        await UniTask.WaitForSeconds(revealDelay);

        answersManager.RevealAnswer(e.answerButton);

        // Delay to reveal next question;
        await UniTask.WaitForSeconds(delayForNextQuestion);

        StartLoop();
    }
    public void OnStagePassed(StagePassed_event e)
    {
        if (e.currentStage == e.stagesAmount)
            currentDifficulty++;
    }
}
public enum GameState
{
    WaitingForAnswer,
    RevealingAnswer,
    GameOver
}
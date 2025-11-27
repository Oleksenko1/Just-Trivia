using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

public class GameplayLoop
{
    [Header("Stats")]
    private float revealDelay = 4.5f;
    private float delayForNextQuestion = 2f;

    private QuestionLoader questionLoader;
    private AnswersManager answersManager;
    private LevelManager levelManager;
    private NextQuestion_event nextQuestion_Event = new();
    private int currentDifficulty = 1;
    private GameState currentState;
    public GameplayLoop(QuestionLoader questionLoader, AnswersManager answersManager, LevelManager levelManager)
    {
        this.questionLoader = questionLoader;
        this.answersManager = answersManager;
        this.levelManager = levelManager;

        EventBus.Subscribe<AnswerPressed_event>(OnAnswerPressed);
        EventBus.Subscribe<LevelPassed_event>(OnLevelPassed);
        EventBus.Subscribe<Gameover_event>(OnGameover);
    }
    public void StartLoop()
    {
        if (currentState == GameState.GameOver) return;

        Debug.Log("Gameplay loop started");

        currentDifficulty = levelManager.GetNextStageDifficulty();

        currentState = GameState.WaitingForAnswer;

        if (levelManager.IsMoreLevelsLeft())
            nextQuestion_Event.question = questionLoader.GetNextQuestion(currentDifficulty);
        else
            nextQuestion_Event.question = null;

        Debug.Log("Current difficulty: " + currentDifficulty);

        EventBus.Publish(nextQuestion_Event);
    }
    private void OnAnswerPressed(AnswerPressed_event e)
    {
        OnAnswerPressedAsync(e).Forget();

        DOVirtual.DelayedCall(0.4f, () =>
            EventBus.Publish(new PlaySFX_event { sfxType = SFXType.DramaticReveal }));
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
    public void OnLevelPassed(LevelPassed_event e)
    {
        currentDifficulty++;
    }
    private void OnGameover(Gameover_event e)
    {
        currentState = GameState.GameOver;
    }
    public float GetRoundDelay() => delayForNextQuestion;
}
public enum GameState
{
    WaitingForAnswer,
    RevealingAnswer,
    GameOver
}
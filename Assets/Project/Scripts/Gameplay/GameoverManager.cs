using UnityEngine;
using Cysharp.Threading.Tasks;

public class GameoverManager
{
    private LevelManager levelManager;
    private GameplayLoop gameplayLoop;
    public GameoverManager(LevelManager levelManager, GameplayLoop gameplayLoop)
    {
        this.levelManager = levelManager;
        this.gameplayLoop = gameplayLoop;

        EventBus.Subscribe<WrongAnswer_event>(OnWrongAnswer);
        EventBus.Subscribe<LevelPassed_event>(OnLevelPassed);
    }

    private void OnWrongAnswer(WrongAnswer_event e)
    {
        EndTheGame(false);
    }
    private void OnLevelPassed(LevelPassed_event e)
    {
        if (e.currentLevel != e.nextLevel) return;

        EndTheGame(true).Forget();
    }
    private async UniTask EndTheGame(bool isWin)
    {
        Gameover_event _event = new();

        _event.levelReached = levelManager.GetLevelReached();
        _event.questionAnswered = levelManager.GetQuestionsAsked();
        _event.prizeAmount = levelManager.GetCurrentPrize();
        _event.isWin = isWin;

        Debug.Log($"<color=red>GAME OVER. WIN: {isWin}</color>");

        if (!isWin) await UniTask.WaitForSeconds(gameplayLoop.GetRoundDelay());

        EventBus.Publish(_event);
    }
}
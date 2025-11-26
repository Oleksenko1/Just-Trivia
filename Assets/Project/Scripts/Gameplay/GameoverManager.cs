using UnityEngine;
using Cysharp.Threading.Tasks;

public class GameoverManager
{
    private LevelManager levelManager;
    private GameplayLoop gameplayLoop;
    private SaveService saveService;
    public GameoverManager(LevelManager levelManager, GameplayLoop gameplayLoop, SaveService saveService)
    {
        this.levelManager = levelManager;
        this.gameplayLoop = gameplayLoop;
        this.saveService = saveService;

        EventBus.Subscribe<WrongAnswer_event>(OnWrongAnswer);
        EventBus.Subscribe<LevelPassed_event>(OnLevelPassed);
    }

    private void OnWrongAnswer(WrongAnswer_event e)
    {
        EndTheGame(levelManager.GetCurrentPrize(), false).Forget();
    }
    private void OnLevelPassed(LevelPassed_event e)
    {
        if (e.currentLevel != e.nextLevel) return;

        EndTheGame(e.nextPrize, true).Forget();
    }
    private async UniTask EndTheGame(int prizeAmount, bool isWin)
    {
        Gameover_event _event = new();

        _event.levelReached = levelManager.GetLevelReached();
        _event.questionAnswered = levelManager.GetQuestionsAsked();
        _event.prizeAmount = levelManager.GetCurrentPrize();
        _event.isWin = isWin;

        Debug.Log($"<color=red>GAME OVER. WIN: {isWin}</color>");

        saveService.AddMoneyAsync(prizeAmount).Forget();

        if (!isWin) await UniTask.WaitForSeconds(gameplayLoop.GetRoundDelay());

        EventBus.Publish(_event);
    }
}
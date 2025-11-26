using Cysharp.Threading.Tasks;
using UnityEngine;

public class GameInitializer
{
    private QuestionLoader questionLoader;
    private GameplayLoop gameplayLoop;
    private SaveService saveService;
    private LevelManager levelManager;
    public GameInitializer(QuestionLoader questionLoader, GameplayLoop gameplayLoop, SaveService saveService, LevelManager levelManager)
    {
        this.questionLoader = questionLoader;
        this.gameplayLoop = gameplayLoop;
        this.saveService = saveService;
        this.levelManager = levelManager;

        Start().Forget();
    }
    private async UniTask Start()
    {
        PerformanceUnlocker.Execute();

        await questionLoader.LoadQuestionsAsync();
        await saveService.InitAsync();

        levelManager.Initialize(saveService.GetAnswersCount());

        #region DEBUG

        Debug.Log("Current balance: " + saveService.GetMoneyBalance());

        #endregion

        gameplayLoop.StartLoop();
    }
}
using Cysharp.Threading.Tasks;
using UnityEngine;

public class GameInitializer
{
    private QuestionLoader questionLoader;
    private GameplayLoop gameplayLoop;
    private SaveService saveService;
    private LevelManager levelManager;
    private SFXManager sfxManager;
    public GameInitializer(QuestionLoader questionLoader, GameplayLoop gameplayLoop, SaveService saveService, LevelManager levelManager, SFXManager sfxManager)
    {
        this.questionLoader = questionLoader;
        this.gameplayLoop = gameplayLoop;
        this.saveService = saveService;
        this.levelManager = levelManager;
        this.sfxManager = sfxManager;

        Start().Forget();
    }
    private async UniTask Start()
    {
        PerformanceUnlocker.Execute();

        await questionLoader.LoadQuestionsAsync();
        await saveService.InitAsync();
        await sfxManager.Initialize();

        levelManager.Initialize(saveService.GetAnswersCount());

        #region DEBUG

        Debug.Log("Current balance: " + saveService.GetMoneyBalance());

        #endregion

        gameplayLoop.StartLoop();
    }
}
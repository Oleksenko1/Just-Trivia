using Cysharp.Threading.Tasks;
using UnityEngine;

public class GameInitializer
{
    private QuestionLoader questionLoader;
    private GameplayLoop gameplayLoop;
    private SaveService saveService;
    public GameInitializer(QuestionLoader questionLoader, GameplayLoop gameplayLoop, SaveService saveService)
    {
        this.questionLoader = questionLoader;
        this.gameplayLoop = gameplayLoop;
        this.saveService = saveService;

        Start().Forget();
    }
    private async UniTask Start()
    {
        PerformanceUnlocker.Execute();

        await questionLoader.LoadQuestionsAsync();
        await UniTask.WaitForSeconds(1f);
        await saveService.InitAsync();

        #region DEBUG

        Debug.Log("Current balance: " + saveService.GetMoneyBalance());

        #endregion

        gameplayLoop.StartLoop();
    }
}
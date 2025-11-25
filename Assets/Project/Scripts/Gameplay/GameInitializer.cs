using Cysharp.Threading.Tasks;

public class GameInitializer
{
    private QuestionLoader questionLoader;
    private GameplayLoop gameplayLoop;
    public GameInitializer(QuestionLoader questionLoader, GameplayLoop gameplayLoop)
    {
        this.questionLoader = questionLoader;
        this.gameplayLoop = gameplayLoop;

        Start().Forget();
    }
    private async UniTask Start()
    {
        PerformanceUnlocker.Execute();

        await questionLoader.LoadQuestionsAsync();
        await UniTask.WaitForSeconds(1f);

        gameplayLoop.StartLoop();
    
    
    }
}
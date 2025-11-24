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
        await questionLoader.LoadQuestionsAsync();

        gameplayLoop.StartLoop();
    }
}
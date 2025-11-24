using Cysharp.Threading.Tasks;

public class GameInitializer
{
    private QuestionLoader questionLoader;
    public GameInitializer(QuestionLoader questionLoader)
    {
        this.questionLoader = questionLoader;

        Start().Forget();
    }
    private async UniTask Start()
    {
        await questionLoader.LoadQuestionsAsync();
    }
}
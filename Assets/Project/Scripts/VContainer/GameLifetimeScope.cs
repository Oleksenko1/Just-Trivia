using VContainer;
using VContainer.Unity;

public class GameLifetimeScope : LifetimeScope
{
    protected override void Configure(IContainerBuilder builder)
    {
        builder.Register<GameplayLoop>(Lifetime.Singleton);
        builder.Register<AnswersManager>(Lifetime.Singleton);
        builder.Register<QuestionLoader>(Lifetime.Singleton);
        builder.Register<GameInitializer>(Lifetime.Singleton);
    }
    void Start()
    {
        Container.Resolve<GameplayLoop>();
        Container.Resolve<AnswersManager>();
        Container.Resolve<QuestionLoader>();
        Container.Resolve<GameInitializer>();
    }
}

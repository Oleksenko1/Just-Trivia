using UnityEngine;
using VContainer;
using VContainer.Unity;

public class GameLifetimeScope : LifetimeScope
{
    [Header("UI")]
    [SerializeField] private UIAnswers uIAnswers;
    protected override void Configure(IContainerBuilder builder)
    {
        builder.RegisterComponent(uIAnswers).AsSelf();

        builder.Register<GameplayLoop>(Lifetime.Singleton);
        builder.Register<AnswersManager>(Lifetime.Singleton);
        builder.Register<QuestionLoader>(Lifetime.Singleton);
        builder.Register<GameInitializer>(Lifetime.Singleton);
        builder.Register<LevelManager>(Lifetime.Singleton);
    }
    void Start()
    {
        Container.Resolve<GameplayLoop>();
        Container.Resolve<AnswersManager>();
        Container.Resolve<QuestionLoader>();
        Container.Resolve<GameInitializer>();
        Container.Resolve<LevelManager>();
    }
}

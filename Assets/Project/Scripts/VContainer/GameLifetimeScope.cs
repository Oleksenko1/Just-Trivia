using UnityEngine;
using VContainer;
using VContainer.Unity;

public class GameLifetimeScope : LifetimeScope
{
    [SerializeField] private SoundPlayer soundPlayer;
    [Header("UI")]
    [SerializeField] private UIAnswers uIAnswers;
    protected override void Configure(IContainerBuilder builder)
    {
        builder.RegisterComponent(uIAnswers);

        builder.Register<GameplayLoop>(Lifetime.Scoped);
        builder.Register<AnswersManager>(Lifetime.Scoped);
        builder.Register<QuestionLoader>(Lifetime.Scoped);
        builder.Register<GameInitializer>(Lifetime.Scoped);
        builder.Register<LevelManager>(Lifetime.Scoped);
        builder.Register<GameoverManager>(Lifetime.Scoped);
        builder.Register<SaveService>(Lifetime.Scoped);
        builder.Register<SFXManager>(Lifetime.Scoped);
    }
    void Start()
    {
        Container.Inject(soundPlayer);

        Container.Resolve<GameplayLoop>();
        Container.Resolve<AnswersManager>();
        Container.Resolve<QuestionLoader>();
        Container.Resolve<GameInitializer>();
        Container.Resolve<LevelManager>();
        Container.Resolve<GameoverManager>();
        Container.Resolve<SaveService>();
    }
    protected override void OnDestroy()
    {
        DisposeCore();
        EventBus.ClearAll();
    }
}

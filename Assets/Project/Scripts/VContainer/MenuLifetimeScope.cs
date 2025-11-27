using UnityEngine;
using VContainer;
using VContainer.Unity;

public class MenuLifetimeScope : LifetimeScope
{
    [SerializeField] private SoundPlayer soundPlayer;
    [Header("UI")]
    [SerializeField] private FortuneWheel fortuneWheel;
    [SerializeField] private UIMoneyBalance uIMoneyBalance;
    protected override void Configure(IContainerBuilder builder)
    {
        builder.RegisterComponent(uIMoneyBalance);
        builder.RegisterComponent(fortuneWheel);

        builder.Register<MenuInitializer>(Lifetime.Scoped);
        builder.Register<SaveService>(Lifetime.Scoped);
        builder.Register<SFXManager>(Lifetime.Scoped);
    }
    void Start()
    {
        Container.Inject(soundPlayer);

        Container.Inject(fortuneWheel);

        Container.Resolve<MenuInitializer>();
        Container.Resolve<SaveService>();
    }
    protected override void OnDestroy()
    {
        DisposeCore();
        EventBus.ClearAll();
    }
}

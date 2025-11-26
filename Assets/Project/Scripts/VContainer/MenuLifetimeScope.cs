using UnityEngine;
using VContainer;
using VContainer.Unity;

public class MenuLifetimeScope : LifetimeScope
{
    [Header("UI")]
    [SerializeField] private FortuneWheel fortuneWheel;
    protected override void Configure(IContainerBuilder builder)
    {
        builder.Register<MenuInitializer>(Lifetime.Scoped);
        builder.Register<SaveService>(Lifetime.Scoped);
    }
    void Start()
    {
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

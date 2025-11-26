using System;
using Cysharp.Threading.Tasks;
using VContainer;

public class MenuInitializer
{
    private SaveService saveService;
    private UIMoneyBalance uiMoneyBalance;
    [Inject]
    public MenuInitializer(SaveService saveService, UIMoneyBalance uiMoneyBalance)
    {
        this.saveService = saveService;
        this.uiMoneyBalance = uiMoneyBalance;

        Start();
    }
    private async void Start()
    {
        await saveService.InitAsync();

        uiMoneyBalance.Initialize(saveService.GetMoneyBalance());
    }
}
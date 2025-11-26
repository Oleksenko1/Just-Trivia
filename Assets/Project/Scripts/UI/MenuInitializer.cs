using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using VContainer;

public class MenuInitializer
{
    private SaveService saveService;
    private UIMoneyBalance uiMoneyBalance;
    private FortuneWheel fortuneWheel;
    [Inject]
    public MenuInitializer(SaveService saveService, UIMoneyBalance uiMoneyBalance, FortuneWheel fortuneWheel)
    {
        this.saveService = saveService;
        this.uiMoneyBalance = uiMoneyBalance;
        this.fortuneWheel = fortuneWheel;

        Start();
    }
    private async void Start()
    {
        await saveService.InitAsync();

        uiMoneyBalance.Initialize(saveService.GetMoneyBalance());

        fortuneWheel.Initialize();
    }

}
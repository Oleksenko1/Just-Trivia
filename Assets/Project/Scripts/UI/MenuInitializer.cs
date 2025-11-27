using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using VContainer;

public class MenuInitializer
{
    private SaveService saveService;
    private UIMoneyBalance uiMoneyBalance;
    private FortuneWheel fortuneWheel;
    private SFXManager sfxManager;
    [Inject]
    public MenuInitializer(SaveService saveService, UIMoneyBalance uiMoneyBalance, FortuneWheel fortuneWheel, SFXManager sfxManager)
    {
        this.saveService = saveService;
        this.uiMoneyBalance = uiMoneyBalance;
        this.fortuneWheel = fortuneWheel;
        this.sfxManager = sfxManager;

        Start();
    }
    private async void Start()
    {
        await saveService.InitAsync();
        await sfxManager.Initialize();

        uiMoneyBalance.Initialize(saveService.GetMoneyBalance());

        fortuneWheel.Initialize();
    }

}
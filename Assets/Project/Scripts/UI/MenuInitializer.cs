using System;
using Cysharp.Threading.Tasks;
using VContainer;

public class MenuInitializer
{
    private SaveService saveService;
    [Inject]
    private MenuInitializer(SaveService saveService)
    {
        this.saveService = saveService;

        Start();
    }
    private async void Start()
    {
        await saveService.InitAsync();
    }
}
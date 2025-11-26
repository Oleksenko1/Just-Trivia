using System.IO;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class SaveService
{
    private const string SaveFileName = "savefile.json";
    private SaveFile runtimeData = new();
    private bool isLoaded = false;
    private MoneyAdded_event moneyAdded_Event = new();
    private readonly SemaphoreSlim saveSemaphore = new(1);
    private string GetSavePath() => Path.Combine(Application.persistentDataPath, SaveFileName);
    public async UniTask InitAsync(CancellationToken ct = default)
    {
        if (isLoaded) return;

        string path = GetSavePath();
        if (File.Exists(path))
        {
            string json = await UniTask.RunOnThreadPool(() => File.ReadAllText(path), cancellationToken: ct);
            if (!string.IsNullOrEmpty(json))
                runtimeData = JsonUtility.FromJson<SaveFile>(json) ?? new SaveFile();
        }

        isLoaded = true;
    }
    public async UniTask SaveToDiskAsync(CancellationToken ct = default)
    {
        await saveSemaphore.WaitAsync();
        try
        {
            string path = GetSavePath();
            string json = JsonUtility.ToJson(runtimeData, true);

            await UniTask.RunOnThreadPool(() =>
            {
                if (!ct.IsCancellationRequested)
                    File.WriteAllText(path, json);
            }, cancellationToken: ct);
        }
        finally
        {
            saveSemaphore.Release();
        }
    }
    public int GetMoneyBalance() => runtimeData.moneyBalance;
    public async UniTask SetMoneyBalanceAsync(int newValue, CancellationToken ct = default)
    {
        runtimeData.moneyBalance = newValue;
        await SaveToDiskAsync(ct);
    }
    public async UniTask SetAnswersCountAsync(int newValue, CancellationToken ct = default)
    {
        runtimeData.answersCountLast = newValue;
        await SaveToDiskAsync(ct);
    }
    public async UniTask AddMoneyAsync(int money, CancellationToken ct = default)
    {
        runtimeData.moneyBalance += money;
        await SaveToDiskAsync(ct);

        moneyAdded_Event.addedAmount = money;
        moneyAdded_Event.currentBalance = GetMoneyBalance();

        EventBus.Publish(moneyAdded_Event);
    }
    public string GetLastSpinTime() => runtimeData.lastSpinTime;
    public int GetAnswersCount() => runtimeData.answersCountLast;
    public async UniTask SetLastSpinTimeAsync(string time, CancellationToken ct = default)
    {
        runtimeData.lastSpinTime = time;
        await SaveToDiskAsync(ct);
    }
    public async UniTask DeleteSaveAsync(CancellationToken ct = default)
    {
        await saveSemaphore.WaitAsync();
        try
        {
            string path = GetSavePath();

            PlayerPrefs.DeleteAll();

            await UniTask.RunOnThreadPool(() =>
            {
                if (File.Exists(path))
                    File.Delete(path);
            }, cancellationToken: ct);

            runtimeData = new SaveFile();
            isLoaded = false;
        }
        finally
        {
            saveSemaphore.Release();
        }
    }
}

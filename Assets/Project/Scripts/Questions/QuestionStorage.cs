using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public static class QuestionStorage
{
    private const string AddressableKey = "questions.json";

    public static async UniTask<List<Question>> LoadAsync()
    {
        AsyncOperationHandle<TextAsset> handle = default;

        try
        {
            handle = Addressables.LoadAssetAsync<TextAsset>(AddressableKey);
            await handle.ToUniTask();

            if (handle.Status != AsyncOperationStatus.Succeeded)
            {
                Debug.LogWarning($"Failed to load addressable: {AddressableKey}");
                return new List<Question>();
            }

            TextAsset jsonFile = handle.Result;

            if (jsonFile == null)
            {
                Debug.LogWarning($"Addressable asset is null: {AddressableKey}");
                return new List<Question>();
            }

            string json = jsonFile.text;

            await UniTask.SwitchToThreadPool();

            var wrapper = JsonUtility.FromJson<QuestionListWrapper>(json);

            await UniTask.SwitchToMainThread();

            return wrapper?.questions ?? new List<Question>();
        }
        catch (Exception ex)
        {
            Debug.LogError($"Error loading questions: {ex.Message}");
            return new List<Question>();
        }
        finally
        {
            if (handle.IsValid())
            {
                Addressables.Release(handle);
            }
        }
    }
}
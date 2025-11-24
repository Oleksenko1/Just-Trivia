using System;
using System.Collections.Generic;
using System.IO;
using Cysharp.Threading.Tasks;
using UnityEngine;

public static class QuestionStorage
{
    private static readonly string FilePath = Path.Combine(
        Application.persistentDataPath,
        "questions.json"
    );

    public static async UniTask<List<Question>> LoadAsync()
    {
        if (!File.Exists(FilePath))
        {
            Debug.LogWarning($"File not found: {FilePath}");
            return new List<Question>();
        }

        try
        {
            await UniTask.SwitchToThreadPool();

            string json = await File.ReadAllTextAsync(FilePath);
            var wrapper = JsonUtility.FromJson<QuestionListWrapper>(json);

            await UniTask.SwitchToMainThread();

            return wrapper?.questions ?? new List<Question>();
        }
        catch (Exception ex)
        {
            Debug.LogError($"Error loading questions: {ex.Message}");
            return new List<Question>();
        }
    }
}
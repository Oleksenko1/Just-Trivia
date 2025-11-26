using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro;
using Firebase.Database;
using Firebase;
using Cysharp.Threading.Tasks;
using System;

public class FirebaseManager
{
    public int AnswersCount { get; private set; }
    public bool IsReady { get; private set; } = false;

    DatabaseReference dbRef;

    public async void InitializeFirebase()
    {
        var dependencyStatus = await FirebaseApp.CheckAndFixDependenciesAsync();
        if (dependencyStatus == DependencyStatus.Available)
        {
            FirebaseApp app = Firebase.FirebaseApp.DefaultInstance;
            dbRef = FirebaseDatabase.DefaultInstance.RootReference;
            IsReady = true;

            await ReadAnswersCountOnce();

            // Saving the value
            if (AnswersCount != 0)
            {
                SaveService saveService = new();

                await saveService.InitAsync();
                await saveService.SetAnswersCountAsync(AnswersCount);
            }

            FirebaseDatabase.DefaultInstance
                .GetReference("AnswersCount")
                .ValueChanged += OnAnswersCountChanged;


        }
        else
        {
            Debug.LogError($"Could not resolve Firebase dependencies: {dependencyStatus}");
            IsReady = true;
        }
    }

    async UniTask ReadAnswersCountOnce()
    {
        AnswersCount = 0;
        if (!IsReady) return;
        try
        {
            var snapshot = await FirebaseDatabase.DefaultInstance
                .GetReference("AnswersCount")
                .GetValueAsync();
            if (snapshot.Exists && int.TryParse(snapshot.Value.ToString(), out int val))
            {
                AnswersCount = val;
                Debug.Log("AnswersCount loaded: " + AnswersCount);
            }
            else Debug.LogWarning("AnswersCount not found, using default.");
        }
        catch (Exception e)
        {
            Debug.LogError("Failed to read AnswersCount: " + e);
        }
    }

    private void OnAnswersCountChanged(object sender, ValueChangedEventArgs e)
    {
        if (e.Snapshot.Exists && int.TryParse(e.Snapshot.Value.ToString(), out int val))
        {
            AnswersCount = val;
            Debug.Log("AnswersCount changed: " + AnswersCount);
        }
    }

}
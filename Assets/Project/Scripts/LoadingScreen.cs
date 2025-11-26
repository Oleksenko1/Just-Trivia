using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro;

public class LoadingScreen : MonoBehaviour
{
    [SerializeField] private RectTransform progressBar;
    [SerializeField] private TextMeshProUGUI progressText;
    private FirebaseManager firebaseManager;
    private SaveService saveService;
    private float minAnchorX;
    private float maxAnchorX;

    private void Start()
    {
        minAnchorX = progressBar.anchorMin.x;
        maxAnchorX = progressBar.anchorMax.x;
        progressBar.anchorMax = new Vector2(minAnchorX, progressBar.anchorMax.y);

        firebaseManager = new();
        saveService = new();

        StartCoroutine(LoadGameScene());
    }

    private IEnumerator LoadGameScene()
    {
        if (firebaseManager != null)
        {
            firebaseManager.InitializeFirebase();
        }

        while (!firebaseManager.IsReady)
        {
            UpdateProgress(0.25f);

            if (progressText != null)
            {
                progressText.SetText("Initializing Firebase...");
            }

            yield return null;
        }

        if (progressText != null)
        {
            progressText.SetText("Loading game...");
        }

        yield return new WaitForSeconds(0.3f);

        AsyncOperation operation = SceneManager.LoadSceneAsync("MiniGame");
        operation.allowSceneActivation = false;

        while (!operation.isDone)
        {
            float sceneProgress = Mathf.Clamp01(operation.progress / 0.9f);
            float totalProgress = 0.5f + (sceneProgress * 0.5f);

            UpdateProgress(totalProgress);

            if (progressText != null)
            {
                progressText.SetText($"Loading: {totalProgress * 100:F0}%");
            }

            if (operation.progress >= 0.9f)
            {
                yield return new WaitForSeconds(0.5f);
                operation.allowSceneActivation = true;
            }

            yield return null;
        }
    }

    private void UpdateProgress(float progress)
    {
        if (progressBar != null)
        {
            float newMaxX = Mathf.Lerp(minAnchorX, maxAnchorX, progress);
            progressBar.anchorMax = new Vector2(newMaxX, progressBar.anchorMax.y);
        }
    }
}
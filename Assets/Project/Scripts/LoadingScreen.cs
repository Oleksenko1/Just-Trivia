using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.UIElements;
using TMPro;

public class LoadingScreen : MonoBehaviour
{
    [SerializeField] private RectTransform progressBar;
    [SerializeField] private TextMeshProUGUI progressText;

    private float minAnchorX;
    private float maxAnchorX;

    private void Start()
    {
        minAnchorX = progressBar.anchorMin.x;
        maxAnchorX = progressBar.anchorMax.x;

        progressBar.anchorMax = new Vector2(minAnchorX, progressBar.anchorMax.y);

        StartCoroutine(LoadGameScene());
    }

    private IEnumerator LoadGameScene()
    {
        yield return new WaitForSeconds(0.5f);

        AsyncOperation operation = SceneManager.LoadSceneAsync(SceneType.Minigame.ToString());
        operation.allowSceneActivation = false;

        while (!operation.isDone)
        {
            float progress = Mathf.Clamp01(operation.progress / 0.9f);

            if (progressBar != null)
            {
                float newMaxX = Mathf.Lerp(minAnchorX, maxAnchorX, progress);
                progressBar.anchorMax = new Vector2(newMaxX, progressBar.anchorMax.y);
            }

            if (progressText != null)
            {
                progressText.SetText($"Loading: {progress * 100:F0}%");
            }

            if (operation.progress >= 0.9f)
            {
                yield return new WaitForSeconds(0.5f);
                operation.allowSceneActivation = true;
            }

            yield return null;
        }
    }
}

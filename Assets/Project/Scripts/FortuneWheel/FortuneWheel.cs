using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;
using VContainer;
using Cysharp.Threading.Tasks;

public class FortuneWheel : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private RectTransform wheelRT;
    [SerializeField] private Image wheelImg;
    [SerializeField] private Image arrowImg;
    [Space(10)]
    [SerializeField] private Button spinBtn;
    [SerializeField] private Button closeBtn;
    [SerializeField] private Button openBtn;
    [Space(10)]
    [SerializeField] private Transform readyIndicator;
    [SerializeField] private TextMeshProUGUI winAmountTxt;
    [SerializeField] private TextMeshProUGUI unlockTimer;

    [Header("Prizes")]
    [SerializeField] private List<int> prizeLots = new();

    [Header("Spin Settings")]
    [SerializeField] private float spinDuration = 4f;
    [SerializeField] private float alignDuration = 0.5f;
    [SerializeField] private int minRotations = 3;
    [SerializeField] private int maxRotations = 6;
    [Space(10)]
    [Tooltip("Delay for the next free spin in seconds")]
    [SerializeField] private float unlockDelay = 10;

    [Inject] private SaveService saveService;

    private bool isSpinning = false;

    void Awake()
    {
        spinBtn.onClick.AddListener(Spin);
        closeBtn.onClick.AddListener(ClosePanel);
        openBtn.onClick.AddListener(OpenPanel);

        winAmountTxt.SetText(string.Empty);
        ClosePanel();
    }
    void OnEnable()
    {
        UpdateTimerAndButton();
        StartTimerUpdate().Forget();
    }

    public void Initialize()
    {
        UpdateTimerAndButton();
    }

    private void OpenPanel()
    {
        gameObject.SetActive(true);
        UpdateTimerAndButton();
    }

    private void ClosePanel() => gameObject.SetActive(false);

    private async UniTaskVoid StartTimerUpdate()
    {
        while (true)
        {
            UpdateTimerAndButton();
            await UniTask.Delay(TimeSpan.FromSeconds(1), cancellationToken: this.GetCancellationTokenOnDestroy());
        }
    }

    private void UpdateTimerAndButton()
    {
        string lastSpinTimeStr = saveService.GetLastSpinTime();

        if (string.IsNullOrEmpty(lastSpinTimeStr))
        {
            SetWheelReady(true);
            return;
        }

        if (DateTime.TryParse(lastSpinTimeStr, out DateTime lastSpinTime))
        {
            DateTime nextAvailableTime = lastSpinTime.AddSeconds(unlockDelay);
            TimeSpan remainingTime = nextAvailableTime - DateTime.Now;

            if (remainingTime.TotalSeconds <= 0)
            {
                SetWheelReady(true);
            }
            else
            {
                SetWheelReady(false);
                unlockTimer.SetText(FormatTime(remainingTime));
            }
        }
        else
        {
            SetWheelReady(true);
        }
    }

    private void SetWheelReady(bool ready)
    {
        spinBtn.interactable = ready && !isSpinning;
        wheelImg.color = ready ? Color.white : new Color(0.25f, 0.25f, 0.25f, 1);
        readyIndicator.gameObject.SetActive(ready);
        unlockTimer.gameObject.SetActive(!ready);

        if (ready)
        {
            unlockTimer.SetText(string.Empty);
        }
    }

    private string FormatTime(TimeSpan time)
    {
        if (time.TotalHours >= 1)
        {
            return $"{(int)time.TotalHours:D2}:{time.Minutes:D2}:{time.Seconds:D2}";
        }
        else
        {
            return $"{time.Minutes:D2}:{time.Seconds:D2}";
        }
    }

    private void Spin()
    {
        string lastSpinTimeStr = saveService.GetLastSpinTime();
        if (!string.IsNullOrEmpty(lastSpinTimeStr))
        {
            if (DateTime.TryParse(lastSpinTimeStr, out DateTime lastSpinTime))
            {
                DateTime nextAvailableTime = lastSpinTime.AddSeconds(unlockDelay);
                if (DateTime.Now < nextAvailableTime)
                {
                    return;
                }
            }
        }

        isSpinning = true;
        spinBtn.interactable = false;
        closeBtn.interactable = false;

        wheelRT.rotation = Quaternion.Euler(Vector3.zero);

        int sectorIndex = UnityEngine.Random.Range(0, prizeLots.Count);

        float sectorAngle = 360f / prizeLots.Count;
        float targetAngle = sectorAngle * sectorIndex + UnityEngine.Random.Range(minRotations, maxRotations + 1) * 360f;

        float offsetAngle = targetAngle + UnityEngine.Random.Range(-sectorAngle, sectorAngle) / 2f;

        // Animation sequence
        Sequence sequence = DOTween.Sequence();

        sequence.Append(wheelRT.DORotate(Vector3.forward * offsetAngle, spinDuration, RotateMode.FastBeyond360).SetEase(Ease.OutCirc));
        sequence.Append(wheelRT.DORotate(Vector3.forward * targetAngle, alignDuration, RotateMode.Fast));
        sequence.AppendCallback(() => OnSpinFinished(sectorIndex));

        sequence.Play();
    }

    private void OnSpinFinished(int sectorIndex)
    {
        int winAmount = prizeLots[sectorIndex];

        saveService.AddMoneyAsync(winAmount).Forget();

        saveService.SetLastSpinTimeAsync(DateTime.Now.ToString("O")).Forget();

        isSpinning = false;
        closeBtn.interactable = true;

        UpdateTimerAndButton();

        // Animate win amount text
        winAmountTxt.alpha = 0;
        winAmountTxt.transform.localScale = Vector3.zero;
        winAmountTxt.SetText($"+{winAmount}");

        winAmountTxt.DOFade(1f, 0.1f).SetEase(Ease.OutCubic);
        winAmountTxt.transform.DOScale(Vector3.one, 0.3f).SetEase(Ease.OutBack);
        DOVirtual.DelayedCall(3, () => winAmountTxt.DOFade(0f, 0.4f));
    }
}
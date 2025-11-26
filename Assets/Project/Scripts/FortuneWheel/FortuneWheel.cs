using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;
using System;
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

    [Header("Prizes")]
    [SerializeField] private List<int> prizeLots = new();

    [Header("Spin Settings")]
    [SerializeField] private float spinDuration = 4f;
    [SerializeField] private float alignDuration = 0.5f;
    [SerializeField] private int minRotations = 3;
    [SerializeField] private int maxRotations = 6;
    [Inject] private SaveService saveService;

    void Awake()
    {
        spinBtn.onClick.AddListener(Spin);
        closeBtn.onClick.AddListener(ClosePanel);
        openBtn.onClick.AddListener(OpenPanel);

        winAmountTxt.SetText(string.Empty);

        ClosePanel();
    }

    private void OpenPanel() => gameObject.SetActive(true);
    private void ClosePanel() => gameObject.SetActive(false);

    private void Spin()
    {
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

        spinBtn.interactable = true;
        closeBtn.interactable = true;

        // Animate win amount text
        winAmountTxt.alpha = 0;
        winAmountTxt.transform.localScale = Vector3.zero;
        winAmountTxt.SetText($"+{winAmount}");

        winAmountTxt.DOFade(1f, 0.1f).SetEase(Ease.OutCubic);
        winAmountTxt.transform.DOScale(Vector3.one, 0.3f).SetEase(Ease.OutBack);
        DOVirtual.DelayedCall(3, () => winAmountTxt.DOFade(0f, 0.4f));
    }
}
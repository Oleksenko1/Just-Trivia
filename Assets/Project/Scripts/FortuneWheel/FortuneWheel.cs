using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;
using System;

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
    [SerializeField] private float minRotations = 4;
    [SerializeField] private float maxRotations = 6;

    void Awake()
    {
        spinBtn.onClick.AddListener(Spin);
        closeBtn.onClick.AddListener(ClosePanel);
        openBtn.onClick.AddListener(OpenPanel);

        winAmountTxt.SetText(string.Empty);
    }

    private void OpenPanel() => gameObject.SetActive(true);
    private void ClosePanel() => gameObject.SetActive(false);

    private void Spin()
    {
        spinBtn.interactable = false;
        closeBtn.interactable = false;

        float randomRotation = UnityEngine.Random.Range(minRotations, maxRotations + 1) * 360f;

        wheelRT.DORotate(new Vector3(0, 0, wheelRT.eulerAngles.z + randomRotation), spinDuration, RotateMode.FastBeyond360)
            .SetEase(Ease.OutCubic)
            .OnComplete(() =>
            {
                // Find which sector we landed on
                float currentAngle = wheelRT.eulerAngles.z % 360f;
                float sectorAngle = 360f / prizeLots.Count;
                int winningSector = Mathf.RoundToInt(currentAngle / sectorAngle);

                winningSector = Math.Clamp(winningSector, 0, prizeLots.Count - 1);

                // Calculate center of winning sector
                float sectorCenter = winningSector * sectorAngle /*- (sectorAngle / 2f)*/;
                float angleDifference = sectorCenter - currentAngle;

                // Align to sector center
                wheelRT.DORotate(new Vector3(0, 0, wheelRT.eulerAngles.z + angleDifference), alignDuration, RotateMode.Fast)
                    .SetEase(Ease.OutBack)
                    .OnComplete(() =>
                    {
                        OnSpinFinished(winningSector);
                    });
            });
    }

    private void OnSpinFinished(int sectorIndex)
    {
        int winAmount = prizeLots[sectorIndex];

        Debug.Log($"Win: {winAmount}, Sector: {sectorIndex}");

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
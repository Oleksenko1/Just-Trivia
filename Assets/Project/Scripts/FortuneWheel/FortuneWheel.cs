using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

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

    [Header("Prizes")]
    [SerializeField] private List<int> prizeLots = new();

    [Header("Spin Settings")]
    [SerializeField] private float spinDuration = 3f;

    void Awake()
    {
        spinBtn.onClick.AddListener(Spin);
        closeBtn.onClick.AddListener(ClosePanel);
        openBtn.onClick.AddListener(OpenPanel);
    }

    private void OpenPanel() => gameObject.SetActive(true);
    private void ClosePanel() => gameObject.SetActive(false);

    private void Spin()
    {
        spinBtn.interactable = false;
        closeBtn.interactable = false;

        int randomSector = Random.Range(0, prizeLots.Count);
        float sectorAngle = 360f / prizeLots.Count;

        float targetAngle = randomSector * sectorAngle + Random.Range(-sectorAngle * 0.3f, sectorAngle * 0.3f);

        float totalRotation = 360f * 5 + targetAngle;

        // Spinning the wheel
        wheelRT.DORotate(new Vector3(0, 0, -totalRotation), spinDuration, RotateMode.FastBeyond360)
            .SetEase(Ease.OutCubic)
            // Correcting the spin (intentional mechanic so the spin will feel more real)
            .OnComplete(() =>
            {
                float centerAngle = randomSector * sectorAngle;
                wheelRT.DORotate(new Vector3(0, 0, -centerAngle - 360f * 5), 0.5f, RotateMode.Fast)
                    .SetEase(Ease.OutBack)
                    .OnComplete(() =>
                    {
                        Debug.Log($"Win: {prizeLots[randomSector]}");
                        spinBtn.interactable = true;
                        closeBtn.interactable = true;
                    });
            });
    }
}